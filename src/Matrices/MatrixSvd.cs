using System;

namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        private static InvalidOperationException InvalidSvd()
            => new InvalidOperationException("Expected finite data, a relative cutoff in [0, 1) and a representable result.");

        // One-sided Jacobi on at most four columns. Avoid forming A^T A, which
        // squares the condition number. Padding stays private and allocation-free.
        private static bool FactorSvd<T>(T a, out double4x4 u, out double4 s, out double4x4 v, out int power)
            where T : unmanaged, IMatrix<double>
        {
            u = default;
            s = default;
            v = double4x4.identity;
            power = 0;
            bool wide = a.Rows < a.Columns;
            int height = Math.Max(a.Rows, a.Columns);
            int k = Math.Min(a.Rows, a.Columns);
            double largest = 0;
            bool hasSubnormal = false;
            for (int i = 0; i < height; i++)
            for (int j = 0; j < k; j++)
            {
                double value = wide ? a[j, i] : a[i, j];
                if (!IsFinite(value)) return false;
                u[i, j] = value;
                largest = Math.Max(largest, Math.Abs(value));
                hasSubnormal |= value != 0 && Math.Abs(value) < DoubleMinNormal;
            }

            // Leave headroom for rotations at the upper limit, and lift very
            // small inputs out of the subnormal range before normalizing them.
            int exponent = MatrixExponent(largest);
            power = exponent > 1019 ? exponent - 1019 : exponent < -500 ? exponent : 0;
            // A mixed input can contain a genuine subnormal column. Lift up to
            // 52 bits when space permits so it participates in the rotations.
            if (hasSubnormal && power == 0) power = Math.Max(-52, exponent - 1019);
            if (power != 0)
                for (int j = 0; j < k; j++) u[j] *= ScaleMatrixValue(1d, -power);

            const int maxSweeps = 32;
            for (int sweep = 0; sweep < maxSweeps; sweep++)
            {
                bool changed = false;
                for (int i = 0; i < k - 1; i++)
                for (int j = i + 1; j < k; j++)
                    changed |= JacobiPair(ref u, ref v, i, j);
                if (!changed) break;
                if (sweep == maxSweeps - 1) return false;
            }

            for (int j = 0; j < k; j++) s[j] = SvdLength(u[j]);
            for (int i = 0; i < k; i++)
            {
                int best = i;
                for (int j = i + 1; j < k; j++) if (s[j] > s[best]) best = j;
                if (best != i)
                {
                    (s[i], s[best]) = (s[best], s[i]);
                    (u[i], u[best]) = (u[best], u[i]);
                    (v[i], v[best]) = (v[best], v[i]);
                }

                // Complete the left basis for zero singular values. Pick the
                // coordinate axis with the largest projection onto the complement.
                if (s[i] == 0) u[i] = CompleteSvdColumn(in u, height, i);
                else u[i] = SvdDirection(u[i], s[i]);
            }
            if (wide) (u, v) = (v, u);
            return true;
        }

        private static double SvdLength(double4 x)
        {
            double max = CMax(Abs(x));
            return max == 0 ? 0 : max * Length(x / max);
        }

        private static double4 SvdDirection(double4 x, double length)
            => length >= DoubleMinNormal ? x / length : Normalize(x / CMax(Abs(x)));

        private static bool JacobiPair(ref double4x4 u, ref double4x4 v, int i, int j)
        {
            double4 x = u[i], y = u[j];
            double a = SvdLength(x), b = SvdLength(y);
            if (a == 0 || b == 0) return false;
            double correlation = Dot(SvdDirection(x, a), SvdDirection(y, b));
            if (Math.Abs(correlation) <= 2e-15) return false;

            // In a rank-deficient problem a dependent column can shrink down
            // to the last representable bit. Further rotations then round back
            // to that same residual. Independent tiny columns passed the dot test.
            if (Math.Min(a, b) < DoubleMinNormal)
            {
                u[a < b ? i : j] = default;
                return true;
            }

            // Solve tan(2 theta) = 2 dot(x,y) / (b^2 - a^2) for the smaller
            // rotation. Scale by the larger norm before squaring or multiplying.
            double ratio = Math.Min(a, b) / Math.Max(a, b);
            double delta = (1 - ratio) * (1 + ratio);
            double cross = 2 * ratio * correlation;
            double t = cross / (delta + Math.Sqrt(delta * delta + cross * cross));
            if (a > b) t = -t;
            double cosine = 1 / Math.Sqrt(1 + t * t);
            double sine = t * cosine;
            if (ratio < 1e-150)
            {
                // The sine may underflow even though the projection is finite.
                // Its effect on the larger column is below machine precision.
                if (a < b) u[i] = x - (y / b) * (correlation * a);
                else u[j] = y - (x / a) * (correlation * b);
            }
            else
            {
                u[i] = cosine * x - sine * y;
                u[j] = sine * x + cosine * y;
            }
            double4 p = v[i], q = v[j];
            v[i] = cosine * p - sine * q;
            v[j] = sine * p + cosine * q;
            return true;
        }

        private static double4 CompleteSvdColumn(in double4x4 basis, int height, int count)
        {
            double4 best = default;
            double largest = 0;
            for (int i = 0; i < height; i++)
            {
                double4 x = default;
                x[i] = 1;
                for (int pass = 0; pass < 2; pass++)
                for (int j = 0; j < count; j++)
                    x -= Dot(x, basis[j]) * basis[j];
                double norm = LengthSq(x);
                if (norm > largest)
                {
                    largest = norm;
                    best = x;
                }
            }
            return best / Math.Sqrt(largest);
        }

        private static bool TrySvdCore<T, TU, TV>(T a, out TU u, out double4 s, out TV v, double limit)
            where T : unmanaged, IMatrix<double>
            where TU : unmanaged, IMatrix<double>
            where TV : unmanaged, IMatrix<double>
        {
            u = default;
            s = default;
            v = default;
            if (!FactorSvd(a, out var left, out var values, out var right, out int power)) return false;
            if (!(ScaleMatrixValue(values.x, power) <= limit)) return false;
            for (int j = 0; j < u.Columns; j++)
            {
                s[j] = ScaleMatrixValue(values[j], power);
                for (int i = 0; i < u.Rows; i++) u[i, j] = left[i, j];
                for (int i = 0; i < v.Rows; i++) v[i, j] = right[i, j];
            }
            return true;
        }

        private static bool TryPseudoInverseCore<T, TResult>(T a, out TResult result, double tolerance, double limit)
            where T : unmanaged, IMatrix<double>
            where TResult : unmanaged, IMatrix<double>
        {
            result = default;
            if (!(tolerance >= 0 && tolerance < 1) ||
                !FactorSvd(a, out var u, out var s, out var v, out int power)) return false;
            int rank = 0;
            double cutoff = s.x * tolerance;
            while (rank < Math.Min(a.Rows, a.Columns) && s[rank] > cutoff) rank++;

            // A+ = V diag(1/s) U^T. Divide each product directly so that a
            // finite entry need not go through an overflowing reciprocal.
            double factor = ScaleMatrixValue(1, -power);
            for (int i = 0; i < result.Rows; i++)
            for (int j = 0; j < result.Columns; j++)
            {
                double sum = 0;
                for (int k = 0; k < rank; k++)
                    sum += (factor * v[i, k]) * u[j, k] / s[k];
                if (!(Math.Abs(sum) <= limit))
                {
                    result = default;
                    return false;
                }
                result[i, j] = sum;
            }
            return true;
        }
    }
}

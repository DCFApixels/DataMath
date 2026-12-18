using System;

namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        // Evaluate integer minors modulo 2^32. Even if intermediate products overflow,
        // the signed result is exact whenever the determinant fits in an int.
        public static int Determinant(int2x2 m) => unchecked(m.m00 * m.m11 - m.m01 * m.m10);

        public static int Determinant(int3x3 m) => unchecked(
            m.m00 * (m.m11 * m.m22 - m.m12 * m.m21) -
            m.m01 * (m.m10 * m.m22 - m.m12 * m.m20) +
            m.m02 * (m.m10 * m.m21 - m.m11 * m.m20));

        public static int Determinant(int4x4 m) => unchecked(
            (m.m00 * m.m11 - m.m01 * m.m10) * (m.m22 * m.m33 - m.m23 * m.m32) -
            (m.m00 * m.m12 - m.m02 * m.m10) * (m.m21 * m.m33 - m.m23 * m.m31) +
            (m.m00 * m.m13 - m.m03 * m.m10) * (m.m21 * m.m32 - m.m22 * m.m31) +
            (m.m01 * m.m12 - m.m02 * m.m11) * (m.m20 * m.m33 - m.m23 * m.m30) -
            (m.m01 * m.m13 - m.m03 * m.m11) * (m.m20 * m.m32 - m.m22 * m.m30) +
            (m.m02 * m.m13 - m.m03 * m.m12) * (m.m20 * m.m31 - m.m21 * m.m30));

        // Widen before taking products. The determinant may overflow or round to zero
        // even when every element of the inverse is representable.
        public static float Determinant(float2x2 m) => (float)Determinant((double2x2)m);
        public static float Determinant(float3x3 m) => (float)Determinant((double3x3)m);
        public static float Determinant(float4x4 m) => (float)Determinant((double4x4)m);

        public static double Determinant(double2x2 m)
        {
            Span<double> a = stackalloc double[4];
            m.CopyTo(a);
            return SquareDeterminant(a, 2);
        }

        public static double Determinant(double3x3 m)
        {
            Span<double> a = stackalloc double[9];
            m.CopyTo(a);
            return SquareDeterminant(a, 3);
        }

        public static double Determinant(double4x4 m)
        {
            Span<double> a = stackalloc double[16];
            m.CopyTo(a);
            return SquareDeterminant(a, 4);
        }

        public static float2x2 Inverse(float2x2 m) => TryInverse(m, out var result) ? result : throw NoMatrixInverse();
        public static float3x3 Inverse(float3x3 m) => TryInverse(m, out var result) ? result : throw NoMatrixInverse();
        public static float4x4 Inverse(float4x4 m) => TryInverse(m, out var result) ? result : throw NoMatrixInverse();
        public static double2x2 Inverse(double2x2 m) => TryInverse(m, out var result) ? result : throw NoMatrixInverse();
        public static double3x3 Inverse(double3x3 m) => TryInverse(m, out var result) ? result : throw NoMatrixInverse();
        public static double4x4 Inverse(double4x4 m) => TryInverse(m, out var result) ? result : throw NoMatrixInverse();

        private static InvalidOperationException NoMatrixInverse()
            => new InvalidOperationException("The matrix is numerically singular or has no finite representable inverse.");

        /// <summary>Returns false and a zero matrix on a non-finite input, a numerically singular pivot or overflow.</summary>
        public static bool TryInverse(float2x2 m, out float2x2 inverse)
        {
            Span<double> a = stackalloc double[4];
            ((double2x2)m).CopyTo(a);
            bool success = InvertSquare(a, 2, float.MaxValue);
            inverse = success ? (float2x2)new double2x2(a) : default;
            return success;
        }

        /// <inheritdoc cref="TryInverse(float2x2, out float2x2)"/>
        public static bool TryInverse(float3x3 m, out float3x3 inverse)
        {
            Span<double> a = stackalloc double[9];
            ((double3x3)m).CopyTo(a);
            bool success = InvertSquare(a, 3, float.MaxValue);
            inverse = success ? (float3x3)new double3x3(a) : default;
            return success;
        }

        /// <inheritdoc cref="TryInverse(float2x2, out float2x2)"/>
        public static bool TryInverse(float4x4 m, out float4x4 inverse)
        {
            Span<double> a = stackalloc double[16];
            ((double4x4)m).CopyTo(a);
            bool success = InvertSquare(a, 4, float.MaxValue);
            inverse = success ? (float4x4)new double4x4(a) : default;
            return success;
        }

        /// <inheritdoc cref="TryInverse(float2x2, out float2x2)"/>
        public static bool TryInverse(double2x2 m, out double2x2 inverse)
        {
            Span<double> a = stackalloc double[4];
            m.CopyTo(a);
            bool success = InvertSquare(a, 2, double.MaxValue);
            inverse = success ? new double2x2(a) : default;
            return success;
        }

        /// <inheritdoc cref="TryInverse(float2x2, out float2x2)"/>
        public static bool TryInverse(double3x3 m, out double3x3 inverse)
        {
            Span<double> a = stackalloc double[9];
            m.CopyTo(a);
            bool success = InvertSquare(a, 3, double.MaxValue);
            inverse = success ? new double3x3(a) : default;
            return success;
        }

        /// <inheritdoc cref="TryInverse(float2x2, out float2x2)"/>
        public static bool TryInverse(double4x4 m, out double4x4 inverse)
        {
            Span<double> a = stackalloc double[16];
            m.CopyTo(a);
            bool success = InvertSquare(a, 4, double.MaxValue);
            inverse = success ? new double4x4(a) : default;
            return success;
        }

        private static double SquareDeterminant(Span<double> a, int n)
        {
            Span<int> powers = stackalloc int[8];
            if (!BalanceSquare(a, n, powers)) return double.NaN;
            int power = 0;
            for (int i = 0; i < 2 * n; i++) power += powers[i];

            if (n == 2) return ScaleMatrixValue(a[0] * a[3] - a[1] * a[2], power);
            if (n == 3)
            {
                var b = new double3x3(a);
                return ScaleMatrixValue(Dot(b.c0, Cross(b.c1, b.c2)), power);
            }

            // Expand by the first two rows. Each 2x2 minor is paired with its complement.
            double det =
                (a[0] * a[5] - a[1] * a[4]) * (a[10] * a[15] - a[11] * a[14]) -
                (a[0] * a[6] - a[2] * a[4]) * (a[9] * a[15] - a[11] * a[13]) +
                (a[0] * a[7] - a[3] * a[4]) * (a[9] * a[14] - a[10] * a[13]) +
                (a[1] * a[6] - a[2] * a[5]) * (a[8] * a[15] - a[11] * a[12]) -
                (a[1] * a[7] - a[3] * a[5]) * (a[8] * a[14] - a[10] * a[12]) +
                (a[2] * a[7] - a[3] * a[6]) * (a[8] * a[13] - a[9] * a[12]);
            return ScaleMatrixValue(det, power);
        }

        private static bool InvertSquare(Span<double> a, int n, double limit)
        {
            Span<int> powers = stackalloc int[8];
            if (!BalanceSquare(a, n, powers)) return false;
            Span<double> b = stackalloc double[16];
            b.Clear();
            for (int i = 0; i < n; i++) b[i * n + i] = 1.0;
            if (!EliminateSquare(a, n, b, n)) return false;

            // If A = R * balanced * C then A^-1 = C^-1 * b * R^-1.
            for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                double value = ScaleMatrixValue(b[i * n + j], -powers[n + i] - powers[j]);
                if (!(Abs(value) <= limit)) return false;
                a[i * n + j] = value;
            }
            return true;
        }

        // Gauss-Jordan with partial pivoting for either one RHS or the identity.
        // The pivot tolerance is relative to the balanced matrix.
        private static bool EliminateSquare(Span<double> a, int n, Span<double> b, int width)
        {
            for (int column = 0; column < n; column++)
            {
                int row = column * n;
                int rhs = column * width;
                int pivot = column;
                for (int i = column + 1; i < n; i++)
                    if (Abs(a[i * n + column]) > Abs(a[pivot * n + column])) pivot = i;

                double divisor = a[pivot * n + column];
                const double pivotTolerance = 8 * 2.2204460492503131e-16;
                if (Abs(divisor) <= pivotTolerance) return false;
                if (pivot != column)
                {
                    for (int j = column; j < n; j++)
                        (a[row + j], a[pivot * n + j]) = (a[pivot * n + j], a[row + j]);
                    for (int j = 0; j < width; j++)
                        (b[rhs + j], b[pivot * width + j]) = (b[pivot * width + j], b[rhs + j]);
                }
                for (int j = column + 1; j < n; j++) a[row + j] /= divisor;
                for (int j = 0; j < width; j++) b[rhs + j] /= divisor;

                // Columns up to the current pivot are never read again.
                for (int i = 0; i < n; i++)
                {
                    int r = i * n;
                    double factor = a[r + column];
                    if (r == row || factor == 0) continue;
                    for (int j = column + 1; j < n; j++) a[r + j] -= factor * a[row + j];
                    for (int j = 0; j < width; j++) b[i * width + j] -= factor * b[rhs + j];
                }
            }
            return true;
        }

        // Choose both exponents before scaling. Dividing a row by its largest
        // element too early can erase a whole column of much smaller values.
        private static bool BalanceSquare(Span<double> a, int n, Span<int> powers)
        {
            for (int i = 0; i < n; i++)
            {
                double max = 0;
                for (int j = 0; j < n; j++)
                {
                    double value = a[i * n + j];
                    if (!IsFinite(value)) return false;
                    max = Max(max, Abs(value));
                }
                powers[i] = max == 0 ? 0 : MatrixExponent(max);
            }
            for (int j = 0; j < n; j++)
            {
                int power = int.MinValue;
                for (int i = 0; i < n; i++)
                {
                    double value = a[i * n + j];
                    if (value != 0) power = Math.Max(power, MatrixExponent(value) - powers[i]);
                }
                powers[n + j] = power == int.MinValue ? 0 : power;
                for (int i = 0; i < n; i++)
                    a[i * n + j] = ScaleMatrixValue(a[i * n + j], -powers[i] - powers[n + j]);
            }
            return true;
        }

        private static int MatrixExponent(double value)
            => Math.Max(1, (int)(AsULong(value) >> 52) & 0x7ff) - 1023;

        // Apply combined powers without forming an overflowing intermediate 2^power.
        private static double ScaleMatrixValue(double value, int power)
        {
            while (power > 1023) { value *= AsDouble(2046L << 52); power -= 1023; }
            while (power < -1022) { value *= DoubleMinNormal; power += 1022; }
            return value * AsDouble((long)(power + 1023) << 52);
        }
    }
}

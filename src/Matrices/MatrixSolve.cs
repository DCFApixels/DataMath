using System;

namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        /// <summary>Classical adjugate (transposed cofactor matrix), defined even for singular matrices.</summary>
        public static float2x2 Adjugate(float2x2 m) => new float2x2(m.m11, -m.m01, -m.m10, m.m00);
        public static float3x3 Adjugate(float3x3 m) => (float3x3)Adjugate((double3x3)m);
        public static float4x4 Adjugate(float4x4 m) => (float4x4)Adjugate((double4x4)m);
        public static double2x2 Adjugate(double2x2 m) => new double2x2(m.m11, -m.m01, -m.m10, m.m00);
        public static double3x3 Adjugate(double3x3 m) => AdjugateSquare(m);
        public static double4x4 Adjugate(double4x4 m) => AdjugateSquare(m);

        // Each minor is balanced independently so the determinant of the full
        // matrix never has to be representable or nonzero.
        private static TMatrix AdjugateSquare<TMatrix>(TMatrix m) where TMatrix : unmanaged, IMatrix<double>
        {
            int n = m.Rows;
            Span<double> a = stackalloc double[16];
            Span<double> minor = stackalloc double[9];
            m.CopyTo(a);
            TMatrix result = default;
            for (int row = 0; row < n; row++)
            for (int column = 0; column < n; column++)
            {
                int k = 0;
                for (int i = 0; i < n; i++)
                {
                    if (i == row) continue;
                    for (int j = 0; j < n; j++)
                        if (j != column) minor[k++] = a[i * n + j];
                }
                double det = SquareDeterminant(minor.Slice(0, k), n - 1);
                result[column, row] = ((row + column) & 1) == 0 ? det : -det;
            }
            return result;
        }

        /// <summary>Solves m * x = rhs. Returns false and zero for a numerically singular
        /// matrix, non-finite input or solution overflow.</summary>
        public static bool TrySolve(float2x2 m, float2 rhs, out float2 solution)
        {
            Span<double> b = stackalloc double[] { rhs.x, rhs.y };
            bool ok = SolveSquare((double2x2)m, b, float.MaxValue);
            solution = ok ? (float2)new double2(b) : default;
            return ok;
        }

        /// <inheritdoc cref="TrySolve(float2x2, float2, out float2)"/>
        public static bool TrySolve(float3x3 m, float3 rhs, out float3 solution)
        {
            Span<double> b = stackalloc double[] { rhs.x, rhs.y, rhs.z };
            bool ok = SolveSquare((double3x3)m, b, float.MaxValue);
            solution = ok ? (float3)new double3(b) : default;
            return ok;
        }

        /// <inheritdoc cref="TrySolve(float2x2, float2, out float2)"/>
        public static bool TrySolve(float4x4 m, float4 rhs, out float4 solution)
        {
            Span<double> b = stackalloc double[] { rhs.x, rhs.y, rhs.z, rhs.w };
            bool ok = SolveSquare((double4x4)m, b, float.MaxValue);
            solution = ok ? (float4)new double4(b) : default;
            return ok;
        }

        /// <inheritdoc cref="TrySolve(float2x2, float2, out float2)"/>
        public static bool TrySolve(double2x2 m, double2 rhs, out double2 solution)
        {
            Span<double> b = stackalloc double[] { rhs.x, rhs.y };
            bool ok = SolveSquare(m, b, double.MaxValue);
            solution = ok ? new double2(b) : default;
            return ok;
        }

        /// <inheritdoc cref="TrySolve(float2x2, float2, out float2)"/>
        public static bool TrySolve(double3x3 m, double3 rhs, out double3 solution)
        {
            Span<double> b = stackalloc double[] { rhs.x, rhs.y, rhs.z };
            bool ok = SolveSquare(m, b, double.MaxValue);
            solution = ok ? new double3(b) : default;
            return ok;
        }

        /// <inheritdoc cref="TrySolve(float2x2, float2, out float2)"/>
        public static bool TrySolve(double4x4 m, double4 rhs, out double4 solution)
        {
            Span<double> b = stackalloc double[] { rhs.x, rhs.y, rhs.z, rhs.w };
            bool ok = SolveSquare(m, b, double.MaxValue);
            solution = ok ? new double4(b) : default;
            return ok;
        }

        private static bool SolveSquare<TMatrix>(TMatrix m, Span<double> b, double limit)
            where TMatrix : unmanaged, IMatrix<double>
        {
            int n = m.Rows;
            Span<double> a = stackalloc double[16];
            Span<int> powers = stackalloc int[8];
            m.CopyTo(a);
            if (!BalanceSquare(a, n, powers)) return false;

            // For A = R * balanced * C solve balanced * (C * x) = R^-1 * b.
            // A common binary shift leaves headroom for pivot division while
            // preserving tiny components when the RHS spans many exponents.
            int low = int.MaxValue, high = int.MinValue;
            for (int i = 0; i < n; i++)
            {
                if (!IsFinite(b[i])) return false;
                if (b[i] == 0) continue;
                int exponent = MatrixExponent(b[i]) - powers[i];
                low = Math.Min(low, exponent);
                high = Math.Max(high, exponent);
            }
            int shift = 0;
            if (high != int.MinValue)
            {
                shift = Math.Max(high - 960, Math.Min(0, low + 1022));
                if (low - shift < -1022) shift = high - 1023;
            }
            for (int i = 0; i < n; i++)
                b[i] = ScaleMatrixValue(b[i], -powers[i] - shift);
            if (!EliminateSquare(a, n, b, 1)) return false;
            for (int i = 0; i < n; i++)
            {
                b[i] = ScaleMatrixValue(b[i], shift - powers[n + i]);
                if (!(Abs(b[i]) <= limit)) return false;
            }
            return true;
        }
    }
}

using System;

namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        private static InvalidOperationException InvalidBasis() =>
            new InvalidOperationException("The columns must be finite and linearly independent.");

        // Modified Gram-Schmidt with reorthogonalization. Operate on a local copy in
        // double precision. Constrained calls keep the matrix unboxed on C# 9.
        private static bool OrthonormalizeColumns<T>(ref T a, double tolerance)
            where T : unmanaged, IMatrix<double>
        {
            for (int j = 0; j < a.Columns; j++)
            {
                // Scale each column first so the rank test is independent of its units.
                double scale = 0;
                for (int i = 0; i < a.Rows; i++)
                {
                    double v = a[i, j];
                    if (!IsFinite(v)) return false;
                    scale = Max(scale, Abs(v));
                }
                if (scale == 0) return false;
                for (int i = 0; i < a.Rows; i++) a[i, j] /= scale;

                for (int pass = 0; pass < 2; pass++)
                for (int k = 0; k < j; k++)
                {
                    double projection = 0;
                    for (int i = 0; i < a.Rows; i++) projection += a[i, j] * a[i, k];
                    for (int i = 0; i < a.Rows; i++) a[i, j] -= projection * a[i, k];
                }

                double normSq = 0;
                for (int i = 0; i < a.Rows; i++) normSq += a[i, j] * a[i, j];
                if (normSq <= tolerance * tolerance) return false;
                double inverseLength = 1.0 / Math.Sqrt(normSq);
                for (int i = 0; i < a.Rows; i++) a[i, j] *= inverseLength;
            }
            return true;
        }
    }
}

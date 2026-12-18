using System;
using DCFApixels.DataMath;

public static class MatrixInverseTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix inverse " + name);
            count++;
        }
        void Identity(IMatrix<double> m, double tolerance, string name)
        {
            for (int i = 0; i < m.Rows; i++)
            for (int j = 0; j < m.Columns; j++)
                Check(Math.Abs(m[i, j] - (i == j ? 1d : 0d)) <= tolerance, $"{name}[{i},{j}]");
        }

        // Each input needs pivoting. Check the order of both factors on non-symmetric examples.
        var a = new double2x2(0, 2, 3, 4);
        var b = new double3x3(0, 2, 1, 3, 5, 6, 4, -1, 2);
        var c = new double4x4(0, -2, 3, 4, 1, 1, 1, -1, 2, 3, 5, 7, 5, 7, 2, 2);
        Check(DM.Determinant(a) == -6 && DM.Determinant(b) == 13 && DM.Determinant(c) == 99, "determinants");
        int exact = DM.Determinant(new int2x2(16777217, 16777216, 1, 1));
        Check(exact == 1, "integer determinant beyond float precision");
        Check(DM.Determinant((int2x2)a) == -6 && DM.Determinant((int3x3)b) == 13 &&
            DM.Determinant((int4x4)c) == 99, "signed integer determinants");
        const int n = int.MaxValue;
        Check(DM.Determinant(new int3x3(n, n - 1, 0, n - 1, n - 2, 0, 0, 0, 1)) == -1,
            "integer cancellation after intermediate overflow");
        Check(DM.Determinant(DM.Diagonal(new int4(n, 2, 1, 1))) == -2, "integer wrap");
        Check(DM.Determinant((float2x2)a) == -6 && DM.Determinant((float3x3)b) == 13 &&
              DM.Determinant((float4x4)c) == 99, "float determinants");
        Identity(DM.Mul(a, DM.Inverse(a)), 1e-13, "double2x2");
        Identity(DM.Mul(b, DM.Inverse(b)), 1e-13, "double3x3");
        Identity(DM.Mul(c, DM.Inverse(c)), 1e-13, "double4x4");
        Identity((double2x2)DM.Mul(DM.Inverse((float2x2)a), (float2x2)a), 1e-5, "float2x2");
        Identity((double3x3)DM.Mul(DM.Inverse((float3x3)b), (float3x3)b), 1e-5, "float3x3");
        Identity((double4x4)DM.Mul(DM.Inverse((float4x4)c), (float4x4)c), 1e-5, "float4x4");

        var dependent = new double3x3(1, 2, 3, 4, 5, 6, 7, 8, 9);
        Check(DM.Determinant(dependent) == 0, "dependent rows");
        Check(!DM.TryInverse(dependent, out var failed) && failed.Equals(double3x3.zero), "singular");
        Check(!DM.TryInverse(float4x4.zero, out var zero) && zero.Equals(float4x4.zero), "zero");
        try { DM.Inverse(dependent); throw new Exception("Expected singular inverse rejection"); }
        catch (InvalidOperationException) { count++; }
        Check(!DM.TryInverse(new double2x2(1, 1, 1, 1.0000000000000002), out _), "unreliable pivot");
        Check(!DM.TryInverse(new float2x2(float.Epsilon, 0, 0, 1), out _), "float inverse overflow");
        Check(!DM.TryInverse(new double2x2(double.Epsilon, 0, 0, 1), out _), "double inverse overflow");
        foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            var bad = c;
            bad.m23 = invalid;
            Check(double.IsNaN(DM.Determinant(bad)), "nonfinite determinant");
            Check(!DM.TryInverse(bad, out var inv) && inv.Equals(double4x4.zero), "nonfinite inverse");
        }

        var tiny = float3x3.identity * 1e-25f;
        Check(DM.Determinant(tiny) == 0, "underflowed determinant");
        Identity((double3x3)DM.Mul(tiny, DM.Inverse(tiny)), 1e-6, "tiny");
        var huge = new double2x2(1e300, 1e300, 1e300, -1e300);
        Check(double.IsNegativeInfinity(DM.Determinant(huge)), "overflowed determinant");
        Identity(DM.Mul(huge, DM.Inverse(huge)), 1e-13, "huge");
        var mixed = new double4x4(1e200, 0, 0, 0, 0, 1e200, 0, 0, 0, 0, 1e-200, 0, 0, 0, 0, 1e-200);
        Check(Math.Abs(DM.Determinant(mixed) - 1) < 1e-13, "mixed determinant");
        Identity(DM.Mul(mixed, DM.Inverse(mixed)), 1e-13, "mixed");
        var columns = new double2x2(1e-300, 1e300, 1e-300, -1e300);
        Check(Math.Abs(DM.Determinant(columns) + 2) < 1e-13, "mixed column scales");
        Identity(DM.Mul(columns, DM.Inverse(columns)), 1e-13, "mixed columns");
        var translation = double4x4.identity;
        translation.m03 = 1e280;
        Check(DM.Determinant(translation) == 1 && DM.Inverse(translation).m03 == -1e280, "large translation");
        return count;
    }
}

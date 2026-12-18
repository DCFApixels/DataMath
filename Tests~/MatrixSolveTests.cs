using System;
using DCFApixels.DataMath;

public static class MatrixSolveTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix solve " + name);
            count++;
        }

        // Non-symmetric matrices requiring row exchanges at different pivots.
        var a = new double2x2(0, 2, 3, 4);
        var b = new double3x3(0, 2, 1, 3, 5, 6, 4, -1, 2);
        var c = new double4x4(0, -2, 3, 4, 1, 1, 1, -1, 2, 3, 5, 7, 5, 7, 2, 2);
        var x = new double4(5, -2, 1, 4);
        Check(DM.TrySolve(a, DM.Mul(a, x.xy), out var x2) && DM.Distance(x2, x.xy) < 1e-12, "double2");
        Check(DM.TrySolve(b, DM.Mul(b, x.xyz), out var x3) && DM.Distance(x3, x.xyz) < 1e-12, "double3");
        Check(DM.TrySolve(c, DM.Mul(c, x), out var x4) && DM.Distance(x4, x) < 1e-12, "double4");
        Check(DM.TrySolve((float2x2)a, (float2)DM.Mul(a, x.xy), out var f2)
            && DM.Distance(f2, (float2)x.xy) < 1e-5f, "float2");
        Check(DM.TrySolve((float3x3)b, (float3)DM.Mul(b, x.xyz), out var f3)
            && DM.Distance(f3, (float3)x.xyz) < 1e-5f, "float3");
        Check(DM.TrySolve((float4x4)c, (float4)DM.Mul(c, x), out var f4)
            && DM.Distance(f4, (float4)x) < 1e-5f, "float4");
        Check(DM.TrySolve(c, double4.zero, out x4) && x4.Equals(double4.zero), "zero RHS");

        Check(DM.Mul(a, DM.Adjugate(a)).Equals(double2x2.identity * -6d), "adjugate double2");
        Check(DM.Mul(b, DM.Adjugate(b)).Equals(double3x3.identity * 13d), "adjugate double3");
        Check(DM.Mul(DM.Adjugate(c), c).Equals(double4x4.identity * 99d), "adjugate double4");
        Check(DM.Adjugate((float2x2)a).Equals((float2x2)DM.Adjugate(a)), "adjugate float2");
        Check(DM.Adjugate((float3x3)b).Equals((float3x3)DM.Adjugate(b)), "adjugate float3");
        Check(DM.Adjugate((float4x4)c).Equals((float4x4)DM.Adjugate(c)), "adjugate float4");

        var dependent = new double3x3(1, 2, 3, 4, 5, 6, 7, 8, 9);
        Check(!DM.TrySolve(dependent, double3.zero, out x3) && x3.Equals(double3.zero), "non-unique solution");
        Check(!DM.TrySolve(float4x4.zero, float4.one, out f4) && f4.Equals(float4.zero), "inconsistent system");
        Check(DM.Adjugate(dependent).Equals(new double3x3(-3, 6, -3, 6, -12, 6, -3, 6, -3)), "rank two");
        var singular = new double4x4(2, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5);
        var expected = double4x4.zero;
        expected.m22 = 30;
        Check(DM.Adjugate(singular).Equals(expected), "rank three");
        Check(DM.Adjugate(float3x3.zero).Equals(float3x3.zero), "zero adjugate");

        foreach (double bad in new[] { double.NaN, double.NegativeInfinity, double.PositiveInfinity })
        {
            var invalid = b;
            invalid.m10 = bad;
            Check(!DM.TrySolve(invalid, double3.one, out x3) && x3.Equals(double3.zero), "invalid coefficient");
            Check(!DM.TrySolve(b, new double3(1, bad, 2), out x3) && x3.Equals(double3.zero), "invalid RHS");
        }

        // The inverse overflows a float, but this particular system has a finite solution.
        var illScaled = new float2x2(1e-30f, 1f, 0f, 1e-30f);
        Check(!DM.TryInverse(illScaled, out _) && DM.TrySolve(illScaled, illScaled.c0, out f2)
            && f2.Equals(new float2(1, 0)), "no explicit inverse");
        Check(!DM.TrySolve(float2x2.identity * 1e-20f, new float2(1e30f), out f2)
            && f2.Equals(float2.zero), "float overflow");
        Check(!DM.TrySolve(double2x2.identity * 1e-200, new double2(1e200), out x2)
            && x2.Equals(double2.zero), "double overflow");
        var columns = new double2x2(1e-300, 1e300, 1e-300, -1e300);
        Check(DM.TrySolve(columns, columns.c0, out x2) && x2.Equals(new double2(1, 0)), "tiny RHS");
        var large = new double2x2(1, 1, 1, -1);
        Check(DM.TrySolve(large, new double2(1e308), out x2) && x2.Equals(new double2(1e308, 0)), "huge RHS");
        return count;
    }
}

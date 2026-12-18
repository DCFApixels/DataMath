using System;
using DCFApixels.DataMath;

public static class MatrixBasisTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool valid, string name)
        {
            if (!valid) throw new Exception("Matrix basis " + name);
            count++;
        }

        var m = new float4x4(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16);
        Check(m.r2.Equals(m.GetRow(2)) && m.r0.y == m.c1.x, "row view");
        m.r1 = m.r3;
        Check(m.m10 == 13 && m.m13 == 16 && m.r1.Equals(m.r3), "set row");
        m.translation = new float3(-2, -3, -5);
        m.upper3x3 = float3x3.identity;
        Check(m.upper3x3.Equals(float3x3.identity) && m.translation.Equals(new float3(-2, -3, -5)), "blocks");
        Check(m.r3.Equals(new float4(13, 14, 15, 16)) && m.m33 == 16, "preserve homogeneous row");
        var a = new int3x2(1, 2, 3, 4, 5, 6);
        a.diagonal = new int2(8, 9);
        Check(a.Equals(new int3x2(8, 2, 3, 9, 5, 6)) && DM.Diagonal(a).Equals(a.diagonal), "rectangular diagonal");
        Check(DM.Diagonal(a.diagonal).Equals(new int2x2(8, 0, 0, 9)), "build diagonal");
        var mask = bool2x4.zero;
        mask.diagonal = new bool2(true, true);
        Check(mask.r1.Equals(new bool4(false, true, false, false)), "boolean diagonal");
        Check(DM.IsIdentity(bool3x3.identity) && DM.IsIdentity(uint4x4.identity), "discrete identities");
        Check(DM.Trace(new uint2x2(9, 30, 40, 5)) == 14u && DM.Trace(double4x4.identity) == 4, "trace");
        Check(DM.OuterProduct(new int2(1, -2), new int3(2, 3, -4)).Equals(
            new int2x3(2, 3, -4, -4, -6, 8)), "rectangular outer product");
        var left = new double4(4, 1, 2, 5);
        var right = new double3(-1, 2, -3);
        Check(DM.Mul(DM.OuterProduct(left, right), right).Equals(left * DM.Dot(right, right)), "outer orientation");
        var rows = new int3(-2, 0, 3);
        var cols = new int2(5, -1);
        Check(DM.ScaleRows(a, rows).Equals(DM.Mul(DM.Diagonal(rows), a)), "integer row scaling");
        Check(DM.ScaleColumns(a, cols).Equals(DM.Mul(a, DM.Diagonal(cols))), "integer column scaling");
        var wide = DM.Transpose((float3x2)a);
        Check(DM.ScaleRows(wide, (float2)cols).Equals(DM.Transpose((float3x2)DM.ScaleColumns(a, cols))),
            "wide float row scaling");
        Check(DM.ScaleColumns((double4x4)m, right.xyzz).c3.Equals((double4)m.c3 * right.z), "double scaling");
        Check(DM.ScaleRows(uint2x2.identity, new uint2(4, 7)).Equals(DM.Diagonal(new uint2(4, 7))),
            "unsigned scaling");

        var approx = float3x3.identity;
        approx.m12 = 1e-6f;
        Check(DM.IsIdentity(approx) && !DM.IsIdentity(approx, 0), "identity tolerance");
        Check(DM.Approximately(approx, approx, 0) && DM.Approximately(approx, float3x3.identity, 1e-6f), "inclusive tolerance");
        Check(!DM.Approximately(approx, approx, -1) && !DM.Approximately(approx, approx, float.PositiveInfinity), "bad tolerance");
        approx.m01 = float.NaN;
        Check(!DM.IsFinite(approx) && !DM.Approximately(approx, approx) && !DM.IsOrthogonal(approx), "nonfinite");
        Check(!DM.IsOrthogonal(float2x2.Scale(2)) && DM.IsOrthogonal(float3x3.Scale(new float3(-1, 1, 1))), "reflection");

        var skinny = new double4x3(new double4(1, 1, 0, 0), new double4(2, 1, 0, 1), new double4(1, 0, 1, 0));
        var q = DM.Orthonormalize(skinny);
        Check(DM.IsIdentity(DM.Mul(DM.Transpose(q), q)), "orthonormal tall basis");
        Check(DM.Dot(q.c0, skinny.c0) > 0 && Math.Abs(DM.Dot(q.c2, skinny.c1)) < 1e-12, "ordered orthogonalization");
        var large = new double2x2(1e300, 2e-300, -1e300, 1e-300);
        Check(DM.TryOrthonormalize(large, out var unit) && DM.IsOrthogonal(unit), "wide dynamic range");
        var skew = new float3x3(2, 1, -1, 0, 2, 0, 0, 0, -1);
        var basis = DM.Orthonormalize(skew);
        Check(DM.IsOrthogonal(basis) && DM.Determinant(basis) < 0, "orientation preserved");
        var invalid = double4x4.identity;
        invalid.c3 = invalid.c0 + invalid.c2;
        Check(!DM.TryOrthonormalize(invalid, out var rejected) && rejected.Equals(double4x4.zero), "dependent columns");
        Check(!DM.TryOrthonormalize(approx, out _) && !DM.TryOrthonormalize(float2x2.zero, out _), "nonfinite and zero");
        try { DM.Orthonormalize(invalid); throw new Exception("Expected singular basis error"); }
        catch (InvalidOperationException) { count++; }
        return count;
    }
}

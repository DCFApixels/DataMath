using System;
using DCFApixels.DataMath;

public static class MatrixAffineTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix affine " + name);
            count++;
        }

        var point = new float3(-1, 2, 3);
        var offset = new float3(5, 3, -7);
        var q = DM.FromEulerDegrees(17, 61, -42);
        void RoundTrip(float3x4 source, bool reflected)
        {
            Check(DM.TryDecomposeTRS(source, out var t, out var r, out var s), "decompose");
            Check(t.Equals(source.c3) && DM.IsNormalized(r), "position and unit rotation");
            Check((s.x < 0) == reflected && s.y > 0 && s.z > 0, "canonical reflection");
            var rebuilt = float3x4.TRS(t, r, s);
            for (int j = 0; j < 3; j++)
            {
                double3 column = source[j];
                Check(DM.Length(column - (double3)rebuilt[j]) <= 3e-6 * DM.Length(column), "relative column error");
            }
            Check(DM.TryDecomposeTRS(new float4x4(source), out var t4, out var r4, out var s4)
                && t4.Equals(t) && r4.Equals(r) && s4.Equals(s), "compact and homogeneous agree");
        }
        for (int mask = 0; mask < 8; mask++)
        {
            var scale = new float3((mask & 1) == 0 ? 2 : -2, (mask & 2) == 0 ? 3 : -3, (mask & 4) == 0 ? 4 : -4);
            bool reflected = scale.x * scale.y * scale.z < 0;
            RoundTrip(float3x4.TRS(offset, q, scale), reflected);
            RoundTrip(float3x4.TRS(offset, quat.Identity, scale), reflected);
        }
        RoundTrip(float3x4.TRS(offset, q, new float3(1e-30f, 1e30f, -1)), true);

        void Reject(float4x4 m, string name)
        {
            Check(!DM.TryDecomposeTRS(m, out var t, out var r, out var s)
                && t.Equals(float3.zero) && r.Equals(default(quat)) && s.Equals(float3.zero), name);
        }
        Reject(float4x4.TRS(offset, q, new float3(1, 0, 2)), "zero column");
        var shear = float4x4.identity;
        shear.m01 = 0.001f;
        Reject(shear, "shear");
        Check(DM.TryDecomposeTRS(shear, out _, out _, out _, 0.002f), "explicit tolerance");
        foreach (float tolerance in new[] { -1f, 1f, float.NaN, float.PositiveInfinity })
            Check(!DM.TryDecomposeTRS(float4x4.identity, out _, out _, out _, tolerance), "invalid tolerance");
        var bad = float4x4.identity;
        bad.m12 = float.NaN;
        Reject(bad, "nonfinite basis");
        bad = float4x4.identity;
        bad.m03 = float.PositiveInfinity;
        Reject(bad, "nonfinite translation");
        bad = float4x4.identity;
        bad.m30 = 1e-8f;
        Reject(bad, "projective");
        Check(!DM.TryTransformNormal(bad, point, out var invalid) && invalid.Equals(float3.zero), "projective normal");
        bad = float4x4.identity;
        bad.m33 = 0;
        Reject(bad, "homogeneous w");

        var planar = float2x3.TRS(offset.xy, 0.77f, new float2(-1, 1));
        var moved = DM.TransformPoint(planar, point.xy);
        Check(DM.Distance(DM.TransformPoint(DM.FastInverse(planar), moved), point.xy) < 1e-5f, "2D inverse");
        var rigid = new float3x4(q, offset);
        var world = DM.TransformPoint(rigid, point);
        Check(DM.Distance(DM.TransformPoint(DM.FastInverse(rigid), world), point) < 1e-5f, "3x4 inverse");
        var full = new float4x4(rigid);
        Check(DM.Distance(DM.TransformPoint(DM.FastInverse(full), world), point) < 1e-5f, "4x4 inverse");
        Check(DM.Distance(DM.TransformPoint(full, DM.TransformPoint(DM.FastInverse(full), point)), point) < 1e-5f,
            "4x4 inverse opposite order");

        // A^T * (1, 1) = (2, 4). Translation must have no effect, and the result must keep its length.
        var a = new float2x2(2, 1, 0, 3);
        var n2 = new float2(2, 4);
        Check(DM.TransformNormal(a, n2).Equals(float2.one), "2x2 normal");
        Check(DM.TransformNormal(new float2x3(a, offset.xy), n2).Equals(float2.one), "2x3 normal");
        var b = new float3x3(2, 1, 0, 0, -4, 1, 0, 0, 0.5f);
        var n3 = new float3(2, -7, 3.5f);
        var expected = new float3(1, 2, 3);
        Check(DM.Distance(DM.TransformNormal(b, n3), expected) < 1e-6f, "3x3 normal");
        Check(DM.Distance(DM.TransformNormal(new float3x4(b, offset), n3), expected) < 1e-6f, "3x4 normal");
        Check(DM.Distance(DM.TransformNormal(new float4x4(b, offset), n3), expected) < 1e-6f, "4x4 normal");
        Check(!DM.TryTransformNormal(float2x2.zero, n2, out var zero) && zero.Equals(float2.zero), "singular 2D");
        Check(!DM.TryTransformNormal(float3x4.zero, n3, out invalid) && invalid.Equals(float3.zero), "singular 3D");
        Check(!DM.TryTransformNormal(full, new float3(float.NaN), out invalid), "invalid normal");
        try { DM.TransformNormal(float3x3.zero, n3); throw new Exception("Singular matrix accepted"); }
        catch (InvalidOperationException) { count++; }

        Check(DM.TryDecomposeTRS(planar, out var pos2, out var angle, out var size2)
              && size2.x < 0 && DM.Approximately(planar, float2x3.TRS(pos2, angle, size2)), "2D reflection");
        var affine2 = double2x3.TRS(offset.xy, -1.9, new double2(2, -3));
        Check(DM.TryDecomposeTRS(affine2, out var offset2, out var rad, out var sizes2)
              && DM.Approximately(affine2, double2x3.TRS(offset2, rad, sizes2)), "double2D reflection");
        affine2.c0 = affine2.c1;
        Check(!DM.TryDecomposeTRS(affine2, out _, out _, out _), "2D collinear");
        var largeRotation = double3x3.Euler(-0.123, 0.71, 2.72);
        var affine3 = double4x4.TRS(offset, largeRotation, new double3(1e-250, 1e270, -3));
        Check(DM.TryDecomposeTRS(affine3, out var pos3, out var rot3, out var scale3)
              && DM.IsOrthogonal(rot3) && DM.Determinant(rot3) > 0 && scale3.x < 0, "double reflection");
        var restored = double4x4.TRS(pos3, rot3, scale3);
        for (int column = 0; column < 3; column++)
            Check(DM.Length((affine3[column] - restored[column]) / scale3[column]) < 1e-12,
                  "double relative error");
        var rigidD = new double4x4(largeRotation, offset);
        Check(DM.IsIdentity(DM.Mul(rigidD, DM.FastInverse(rigidD))), "double rigid inverse");
        Check(DM.TransformNormal((double4x4)new float4x4(b, offset), (double3)n3).Equals((double3)expected),
              "double normal");
        Check(!DM.TryTransformNormal(double4x4.zero, double3.one, out _), "double singular normal");
        return count;
    }
}

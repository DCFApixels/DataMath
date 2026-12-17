using System;
using DCFApixels.DataMath;

public static class MatrixTransformTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix transform " + name);
            count++;
        }
        var plane = float2x3.TRS(new float2(7, 9), DM.PI * 0.5f, new float2(2, 3));
        Check(DM.Distance(DM.TransformVector(plane, new float2(1, 2)), new float2(-6, 2)) < 1e-5f, "2D vector");
        Check(DM.Distance(DM.TransformPoint(plane, new float2(1, 2)), new float2(1, 11)) < 1e-5f, "2D point");

        var translation = new float3(-5, 2, 8);
        var scale = new float3(1.25f, -3f, 0.5f);
        var p = new float3(1, 3, -2);
        for (int i = 0; i <= 48; i++)
        {
            var q = DM.FromEulerDegrees(i * 37f, i * -31f, i * 19f);
            var basis = new float3x3(q);
            var compact = float3x4.TRS(translation, q, scale);
            var full = float4x4.TRS(translation, q, scale);
            var expected = q * (p * scale);
            Check(DM.Distance(new quat(basis) * p, q * p) < 2e-5f, "quaternion " + i);
            Check(DM.Distance(DM.Mul(basis, p), q * p) < 2e-5f, "rotation " + i);
            Check(DM.Distance(DM.TransformVector(compact, p), expected) < 2e-5f, "3x4 vector " + i);
            Check(DM.Distance(DM.TransformPoint(compact, p), expected + translation) < 2e-5f, "3x4 point " + i);
            Check(DM.Distance(DM.TransformVector(full, p), expected) < 2e-5f, "4x4 vector " + i);
            Check(DM.Distance(DM.TransformPoint(full, p), expected + translation) < 2e-5f, "4x4 point " + i);
            Check(DM.Distance(DM.TransformPoint(DM.Inverse(full), expected + translation), p) < 3e-5f, "inverse " + i);
            var parent = new float4x4(q, translation);
            Check(DM.Distance(DM.TransformPoint(DM.Mul(parent, full), p),
                DM.TransformPoint(parent, DM.TransformPoint(full, p))) < 4e-5f, "order " + i);
#if UNITY_5_3_OR_NEWER
            var unity = UnityEngine.Matrix4x4.TRS(translation, q, scale);
            var converted = (float4x4)unity;
            Check(((UnityEngine.Matrix4x4)converted).Equals(unity), "Unity conversion " + i);
            Check(DM.Distance(DM.TransformPoint(full, p), (float3)unity.MultiplyPoint3x4(p)) < 2e-5f, "Unity TRS " + i);
            for (int c = 0; c < 4; c++)
                Check(DM.Distance(full[c], converted[c]) < 2e-5f, $"Unity column {c}, {i}");
#endif
        }
        var projection = float4x4.identity;
        projection.m33 = 2f;
        Check(DM.TryProjectPoint(projection, p, out var projected) && projected.Equals(p / 2f), "homogeneous divide");
        foreach (float w in new[] { 0f, float.NaN, float.PositiveInfinity, float.Epsilon })
        {
            projection.m33 = w;
            Check(!DM.TryProjectPoint(projection, p, out projected) && projected.Equals(float3.zero), "invalid projection");
        }
        return count;
    }
}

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
        var linear2 = new float2x2(plane);
        Check(linear2.Equals(new float2x2(new float3x3(plane))) && linear2.c0.Equals(plane.c0)
            && linear2.c1.Equals(plane.c1), "2D linear block");
        Check(new float2x3(linear2).translation.Equals(float2.zero)
            && new float3x3(linear2).Equals(new float3x3(new float2x3(linear2))), "2D zero translation");
        var planeD = (double2x3)plane;
        var linear2D = new double2x2(planeD);
        Check(linear2D.Equals((double2x2)linear2) && new double2x2(new double3x3(planeD)).Equals(linear2D),
            "2D double linear block");
        Check(new double2x3(linear2D).translation.Equals(double2.zero)
            && new double3x3(linear2D).Equals((double3x3)new float3x3(linear2)), "2D double extension");
        var shear = new double3x3(2, 3, -5, 0, 1, 19, 0, 0, 1.00000000001);
        var affine = new double3x4(shear);
        var homogeneous = new double4x4(shear);
        Check(affine.c3.Equals(double3.zero) && homogeneous.c3.Equals(new double4(0, 0, 0, 1)),
            "3D double extension");
        affine.translation = new double3(5, 6, 7);
        homogeneous.r3 = new double4(2, 3, 4, 5);
        Check(new double3x3(affine).Equals(shear) && new double3x3(homogeneous).Equals(shear),
            "3D double block preserves shear and ignores the last row and column");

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
            Check(new float3x3(compact).Equals(full.upper3x3) && new float3x3(full).Equals(compact.upper3x3),
                "3D block preserves scale " + i);
            Check(new float3x4(basis).Equals(new float3x4(q)) && new float3x4(q).translation.Equals(float3.zero)
                && new float4x4(basis).Equals(new float4x4(q)) && new float4x4(q).c3.Equals(new float4(0, 0, 0, 1)),
                "rotation-only transforms " + i);
            Check(DM.Distance(new quat(new float3x4(q, translation)) * p, q * p) < 2e-5f
                && DM.Distance(new quat(new float4x4(q, translation)) * p, q * p) < 2e-5f, "quaternion ignores translation " + i);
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

using System;
using DCFApixels.DataMath;

public static class MatrixFactoryTests
{
    public static int Run()
    {
        int checks = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix factory " + name);
            checks++;
        }

        var v = new float3(2, -5, 1);
        var t = new float3(7, -3, -4);
        var scale = new float3(2, -1, 0.25f);
        var angles = new float3(-0.851f, 0.572f, 2.36f);
        Check(DM.Distance(DM.Mul(float3x3.RotateX(DM.PI * 0.5f), float3.up), float3.forward) < 1e-6f, "X");
        Check(DM.Distance(DM.Mul(float3x3.RotateY(DM.PI * 0.5f), float3.forward), float3.right) < 1e-6f, "Y");
        Check(DM.Distance(DM.Mul(float3x3.RotateZ(DM.PI * 0.5f), float3.right), float3.up) < 1e-6f, "Z");
        Check(DM.IsIdentity(double3x3.AxisAngle(double3.zero, 1)), "missing axis");
        Check(DM.Approximately(double3x3.AxisAngle(new double3(0, 1e300, 0), 2), double3x3.RotateY(2)), "large axis");
        Check(DM.Approximately(float4x4.AxisAngle(v, 1), new float4x4(DM.FromAxisAngle(v, 1), float3.zero)), "axis angle");
        Check(DM.IsIdentity(float4x4.Euler(0f, 0f, 0f)), "zero rotation");
        foreach (var name in new[] { "XYZ", "XZY", "YXZ", "YZX", "ZXY", "ZYX" })
        {
            var order = (AxisOrder)Enum.Parse(typeof(AxisOrder), name);
            for (int i = 0; i < 24; i++)
            {
                var abc = angles * i;
                var r = float3x3.Euler(abc, order);
                var d = double3x3.Euler(abc, order);
                Check(DM.Approximately(r, (float3x3)d, 2e-6f), "Euler order " + name);
                Check(DM.IsOrthogonal(r) && DM.IsOrthogonal(d), "unit rotation");
                var trs = float4x4.TRS(t, r, scale);
                var composed = DM.Mul(float4x4.Translate(t), DM.Mul(float4x4.Euler(abc, order), float4x4.Scale(scale)));
                Check(DM.Approximately(trs, composed), "TRS composition");
                Check(DM.Approximately(trs, new float4x4(float3x4.TRS(t, DM.FromEuler(abc, order), scale))), "quaternion");
                var precise = double4x4.TRS(t, d, scale);
                Check(DM.Distance(DM.TransformPoint(precise, v), DM.Mul(d, (double3)v * (double3)scale) + (double3)t) < 1e-11, "double transform");
                Check(DM.Approximately(precise, DM.Mul(double4x4.Translate(t),
                    DM.Mul(double4x4.Euler(abc.x, abc.y, abc.z, order), double4x4.Scale(scale)))), "double composition");
            }
        }

        var facing = float3x3.LookRotation(v, float3.up);
        Check(DM.Distance(facing.c2, DM.Normalize(v)) < 1e-6f && DM.IsOrthogonal(facing), "forward");
        var pose = new float4x4(facing, t);
        Check(DM.Approximately(DM.FastInverse(pose), float4x4.LookAt(t, t + v, float3.up)), "world to view");
        Check(DM.Approximately(float3x4.LookRotation(v).upper3x3, facing), "compact rotation");
        Check(DM.IsIdentity(double4x4.LookRotation(double3.forward)), "default up");
        try { float3x3.LookRotation(float3.up, float3.up); throw new Exception("Expected invalid up"); }
        catch (ArgumentException) { checks++; }

        var planar = float2x3.TRS(t.xy, angles.z, scale.xy);
        Check(DM.TransformPoint(float2x3.Translate(t.xy), v.xy).Equals(t.xy + v.xy), "2D translation");
        Check(DM.Distance(DM.TransformPoint(planar, v.xy),
            DM.TransformVector(float2x3.Rotate(angles.z), scale.xy * v.xy) + t.xy) < 1e-5f, "2D rotation");
        var planar3 = DM.Mul(float3x3.Translate(t.xy), DM.Mul(float3x3.RotateZ(angles.z), float3x3.Scale(scale.xy)));
        Check(DM.Distance(DM.Mul(planar3, new float3(v.xy, 1)).xy, DM.TransformPoint(planar, v.xy)) < 1e-5f, "2D homogeneous");
        return checks;
    }
}

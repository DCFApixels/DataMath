using System;
using DCFApixels.DataMath;

public static class RotationTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string test)
        {
            if (!ok) throw new Exception("Rotation " + test);
            count++;
        }
        bool Equivalent(quat a, quat b)
        {
            float4 difference = DM.Dot(a, b) < 0 ? a.value + b.value : a.value - b.value;
            return DM.LengthSq(difference) < 1e-6f;
        }
        Check(DM.NormalizeSafe(default(quat)).Equals(quat.Identity), "zero");
        Check(DM.NormalizeSafe(new quat(float.PositiveInfinity, 0, 0, 1)).Equals(quat.Identity), "nonfinite");
        Check(DM.LookRotationSafe(float3.zero).Equals(quat.Identity), "missing direction");
        Check(DM.IsNormalized(DM.LookRotationSafe(float3.up, float3.up)), "collinear up");
        var forward = new float3(1, 2, 3);
        Check(DM.Distance(DM.LookRotation(forward) * float3.forward, DM.Normalize(forward)) < 1e-5f, "nonunit forward");
        Check(DM.Distance(DM.FromToRotation(float3.up, -float3.up) * float3.up, -float3.up) < 1e-5f, "opposite");
        var small = DM.FromAxisAngle(float3.up, 1e-5f);
        Check(DM.InverseSafe(default(quat)).Equals(quat.Identity), "safe inverse");
        Check(DM.Abs(DM.AngleRad(quat.Identity, small) - 1e-5f) < 1e-7f, "small angular distance");
        Check(DM.Angle(small, -small) == 0f, "antipodal representations");
        var degrees = new float3(42f, 16f, 85f);
        Check(DM.Distance(DM.ToEulerDegrees(DM.FromEulerDegrees(degrees)), degrees) < 0.001f, "degrees roundtrip");
        DM.ToAxisAngle(small, out var axis, out float angle);
        Check(DM.Abs(angle - 1e-5f) < 1e-7f && DM.Distance(axis, float3.up) < 1e-5f, "small axis angle");
        foreach (var name in new[] { "XYZ", "XZY", "YXZ", "YZX", "ZXY", "ZYX" })
        {
            var order = (AxisOrder)Enum.Parse(typeof(AxisOrder), name);
            for (int i = 0; i < 60; i++)
            {
                float3 angles = new float3(i * 0.383f - 2f, i * -0.12f + 1f, 1.23f - i * 0.36f);
                if (i < 12) angles["XYZ".IndexOf(name[1])] = (i % 2 == 0 ? 1 : -1) * DM.PI / 2;
                var q = DM.FromEuler(angles, order);
                quat expected = quat.Identity;
                foreach (char component in name)
                {
                    int index = "XYZ".IndexOf(component);
                    float3 unit = default;
                    unit[index] = 1;
                    expected = DM.FromAxisAngle(unit, angles[index]) * expected;
                }
                Check(Equivalent(q, expected), name + " composition " + i);
                var euler = DM.ToEuler(q, order);
                Check(Equivalent(q, DM.FromEuler(euler, order)), name + " roundtrip " + i + " " + angles + " -> " + euler);
                Check(Equivalent(q * DM.Inverse(q), quat.Identity), "inverse");
                Check(Equivalent(DM.Slerp(q, -q, 0.5f), q), "shortest arc");
#if UNITY_5_3_OR_NEWER
                if (order == AxisOrder.ZXY)
                {
                    var unity = UnityEngine.Quaternion.Euler(angles.x * DM.Rad2Deg, angles.y * DM.Rad2Deg, angles.z * DM.Rad2Deg);
                    Check(Equivalent(unity, q), "Unity default rotation order");
                }
#endif
            }
        }
#if DEBUG || !DCFADATAMATH_DISABLE_SANITIZE_CHECKS
        foreach (int index in new[] { -1, 4 })
        {
            try { _ = quat.Identity[index]; throw new Exception("invalid quaternion index"); } catch (IndexOutOfRangeException) { count++; }
        }
#endif
        return count;
    }
}

using System;
using DCFApixels.DataMath;

public static class BasicsTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Basics " + name);
            count++;
        }

        var values = new float4(1f, 2f, 3f, 4f);
        Span<float> storage = stackalloc float[4];
        storage.Fill(99f);
        Check(!values.TryCopyTo(storage.Slice(0, 3)) && storage[0] == 99f && storage[2] == 99f,
            "short buffer is not partially written");
        Check(values.TryCopyTo(storage) && new float4(storage).Equals(values), "vector span");
        Check(new quat(storage).TryCopyTo(storage) && new quat(storage).value.Equals(values), "quaternion span");
        Check(new color(storage).TryCopyTo(storage) && new colorhsv(storage).a == 4f, "color span");
        Span<byte> packed = stackalloc byte[4];
        Check(new color32(0x11223344u).TryCopyTo(packed) && new color32(packed).ToRgba32() == 0x11223344u,
            "color32 span");
        try { values.CopyTo(storage.Slice(0, 3)); throw new Exception("Expected short buffer rejection"); }
        catch (ArgumentOutOfRangeException ex) { Check(ex.ParamName == "destination", "copy exception"); }
        float sum = 0;
        foreach (float component in values) sum += component;
        Check(sum == 10, "vector enumeration");
        var it = values.GetEnumerator();
        it.MoveNext();
        it.Reset();
        Check(it.MoveNext() && it.Current == 1f, "enumerator reset");
#if !DCFADATAMATH_DISABLE_SANITIZE_CHECKS
        bool below = false, above = false;
        try { _ = values[-1]; } catch (IndexOutOfRangeException) { below = true; }
        try { _ = values[float4.Count]; } catch (IndexOutOfRangeException) { above = true; }
        Check(below && above, "index bounds");
#endif
        var order = SwizzleUtility.Parse("y_xw");
        Check(new float4(new float2(3f, 6f), order).Equals(new float4(6f, 0f, 3f, 0f)), "swizzle padding");
        Check(new int4(9, order).Equals(new int4(0, 0, 9, 0)), "swizzle scalar");
        Check(new bool4(true, order).Equals(new bool4(false, false, true, false)), "swizzle bool");
        Check(DM.Select(new bool3(false), new bool3(true), new bool3(true, false, true))
            .Equals(new bool3(true, false, true)), "boolean mask");

        var first = new double2(double.NaN, -0d);
        var second = new double2(DM.AsDouble(0x7ff8000000000001ul), +0d);
        Check(first.Equals(second) && first.GetHashCode() == second.GetHashCode(), "NaN and signed zero");
        Check(!(first == second).x, "IEEE component equality");
        Check(new double3(1d, 2d, 3d).GetHashCode() != new double3(3d, 2d, 1d).GetHashCode(), "component order");
        Check(new double4(1d).GetHashCode() == DM.Hash(new double4(1d)), "double4 hash");

        Check(DM.Floor2Int(-2f) == -2 && DM.Ceil2Int(2f) == 2 && DM.Ceil2Int(0f) == 0, "integral rounding");
        Check(DM.Round2Int(new float2(-2.5f, 3.5f)).Equals(new int2(-2, 4)), "midpoints to even");
        Check(DM.Ceil2UInt(1f) == 1u && DM.Floor2UInt(2.9f) == 2u, "unsigned rounding");
        Check(DM.AbsMax(16777217, 16777216) == 16777217, "integer precision");
        Check(DM.AbsMax(long.MinValue, long.MaxValue) == long.MinValue, "signed magnitude");
        Check(DM.CMax(1, 2, 3, 4, 5, 6, 7) == 7 && DM.CMin(1f, 2f, 3f, 4f, -1f, 6f, 7f) == -1f,
            "seven component reduction");
        Check(DM.CAbsMin(10, 11, 12, 13, 14, -1, 15) == -1, "absolute component reduction");

        Check(!DM.IsPow2(0) && !DM.IsPow2(int.MinValue) && !DM.IsPow2(-1d), "non-positive powers");
        Check(DM.FloorPow2(5.5f) == 4f && DM.CeilPow2(5.5d) == 8d, "fractional power bounds");
        Check(DM.RoundPow2(5u) == 4u && DM.RoundPow2(6u) == 8u && DM.RoundPow2(0.75d) == 1d, "nearest power");
        Check(DM.FloorPow2(uint.MaxValue) == (1u << 31) && DM.CeilPow2(uint.MaxValue) == 0, "power overflow");
        Check(DM.CeilPow2((1ul << 51) + 1) == (1ul << 52) && DM.FloorPow2(ulong.MaxValue) == (1ul << 63), "64 bit powers");
        Check(DM.RoundPow2(ulong.MaxValue) == (1ul << 63), "largest representable power");

        Check(DM.Pow(values, new float4(4f, 3f, 2f, 1f)).Equals(new float4(1f, 8f, 9f, 4f)), "vector powers");
        Check(DM.Exp2(values).Equals(new float4(2f, 4f, 8f, 16f)), "base two and fourth component");
        Check(DM.Exp10(new double3(-1d, 0d, 2d)).Equals(new double3(0.1d, 1d, 100d)), "base ten");
        Check(Math.Abs(DM.Log10(new double4(1d, 10d, 100d, 1000d)).w - 3d) < 1e-12, "fourth logarithm");
        Check(Math.Abs(DM.Radians(180d) - Math.PI) < 1e-13, "double precision conversion");
        Check(DM.Dot(values, values) == 30f && DM.LengthSq(new double4(0d, 0d, 0d, 5d)) == 25d, "fourth dot component");
        Check(DM.Length(-3d) == 3d && DM.Distance(3f, -2f) == 5f && DM.IsNormalized(-1f), "scalar magnitude");
        Check(!DM.IsNormalized(new float2(0.5f, 0.5f)) && DM.IsNormalized(new float2(-0.6f, 0.8f)), "unit length");
        Check(DM.NormalizeSafe(new double2(0d, 1e-50)).Equals(new double2(0d, 1d)), "double precision normalization");
        Check(DM.NormalizeSafe(new float2(float.PositiveInfinity, 0f), float2.up).Equals(float2.up), "non-finite fallback");
        Check(DM.ProjectSafe(values, float4.before).Equals(new float4(0f, 0f, 0f, 4f)), "safe projection");
        Check(DM.ProjectSafe(values, float4.zero, float4.one).Equals(float4.one), "zero projection");
        Check(DM.Approximately(new float2(1e9f, 1f), new float2(1e9f, 2f)).Equals(new bool2(true, false)),
            "per-component tolerance");

        Check(DM.DeltaAngle(new float2(10f, 350f), new float2(350f, 10f)).Equals(new float2(-20f, 20f)),
            "mixed angle wrapping");
        Check(DM.LerpAngle(new double2(10d, 350d), new double2(350d, 10d), 0.5d).Equals(new double2(0d, 360d)),
            "mixed angle interpolation");
        Check(DM.MoveTowards(float2.zero, new float2(3f, 4f), 2f, out var remaining).Length < 2.001f &&
            remaining == 0f, "no negative excess");
        Check(DM.MoveTowards(float2.zero, new float2(3f, 4f), 8f, out remaining).Length == 5f &&
            remaining == 3f, "positive excess");
        Check(DM.UnLerp(new float2(1f, 2f), new float2(1f, 6f), new float2(8f, 4f)).Equals(new float2(0f, 0.5f)),
            "constant interpolation axis");
        Check(DM.Repeat(10f, 10f, 17f) == 10f && DM.Repeat(9d, 10d, 17d) == 16d, "offset period");
        Check(DM.Repeat(1f, -1e8f, 1e8f) == 1f && DM.PingPong(1f, -1e8f, 1e8f) == 1f, "wide float interval");
        Check(DM.Repeat(1d, -1e20d, 1e20d) == 1d && DM.PingPong(1d, -1e20d, 1e20d) == 1d, "wide double interval");
        Check(DM.Repeat(float.MaxValue, float.MinValue, float.MaxValue) == float.MinValue &&
            DM.PingPong(float.MaxValue, float.MinValue, float.MaxValue) == float.MaxValue, "float upper endpoint");
        Check(DM.Repeat(double.MaxValue, double.MinValue, double.MaxValue) == double.MinValue &&
            DM.PingPong(double.MaxValue, double.MinValue, double.MaxValue) == double.MaxValue, "double upper endpoint");
        Check(DM.PingPong(1u, 4u) == 1u && DM.PingPong(9u, 10u, 14u) == 11u, "unsigned reflection");
        Check(DM.PingPong(long.MinValue, long.MaxValue) == long.MaxValue - 1, "signed reflection overflow");
        Check(DM.Repeat(long.MaxValue, long.MinValue, long.MaxValue) == long.MinValue, "full integer period");
        Check(DM.PingPong(ulong.MaxValue, ulong.MaxValue) == ulong.MaxValue, "unsigned reflection overflow");
        Check(DM.Repeat(new int3(-1, 0, 4), new int3(4, 0, 4)).Equals(new int3(3, 0, 0)), "negative and zero periods");
        Check(DM.Contains(0, 4, 3) && !DM.Overlaps(0, 4, -1), "integer edge");
        Check(DM.Overlaps(0u, 4u, 0u) && !DM.Contains(0u, 1u, 0u, 2u), "unsigned interval edges");
        Check(DM.Contains(new int2(2, 0), new int2(2, 2), new int2(0, 4)).Equals(new bool2(false, false)), "containment mask");
        Check(DM.Overlaps(new float2(3f, 2f), new float2(1f), new float2(1f, 5f)).Equals(new bool2(false, false)), "overlap mask");
        return count;
    }
}

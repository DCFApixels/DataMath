using System;
using DCFApixels.DataMath;

public static class RangesTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Ranges " + name);
            count++;
        }

        // Bounds are unordered, interpolation and endpoint edits are directed.
        var descending = new line1(8f, 2f);
        Check(DM.Clamp(4f, descending) == 4f, "descending clamp");
        Check(DM.Clamp(11f, descending) == 8f, "descending upper bound");
        Check(DM.Repeat(9f, descending) == 3f, "descending repeat");
        Check(DM.PingPong(9f, descending) == 7f, "descending ping pong");
        Check(DM.Lerp(descending, 0.25f) == 6.5f, "descending lerp");
        Check(DM.UnLerp(descending, 6.5f) == 0.25f, "descending inverse lerp");
        Check(descending.Length == 6f && DM.IsNormalized(descending.Normalized), "descending length");
        descending.min = -3f;
        descending.max = 10f;
        Check(descending == new line1(10f, -3f), "preserve descending bounds");
        ray1 directed = descending;
        directed.min = -2f;
        directed.max = 9f;
        Check(directed == new ray1(9f, -11f), "edit ray bounds");
        directed.From = 3f;
        Check(directed.To == -2f && directed.dir == -5f, "edit start keeps end");
        directed.To = 1f;
        Check(directed.src == 3f && directed.dir == -2f, "edit end keeps start");

        var mixed = new line2(new float2(8, 1), new float2(2, 7));
        Check(DM.Clamp(new float2(0, 10), mixed).Equals(new float2(2, 7)), "mixed axes clamp");
        mixed.min = new float2(3, -1);
        mixed.max = new float2(9, 8);
        Check(mixed == new line2(new float2(9, -1), new float2(3, 8)), "mixed axes edit");
        Check(new line2(new ray2(mixed)) == mixed, "mixed axes round trip");
        var grid = new intline2(new int2(6, 10), new int2(2, 10));
        Check(DM.Repeat(new int2(-1, 42), grid).Equals(new int2(3, 10)), "negative repeat and constant axis");
        Check(DM.UnLerp(grid, new int2(4, 10)).Equals(new float2(0.5f, 0f)), "constant inverse lerp axis");

        // Intersection is exact, even when a nonzero tolerance would allow overlap.
        Check(DM.TryIntersection(new line1(6, 2), new line1(4, 8), out var shared)
            && shared == new line1(4, 6), "reversed intersection");
        Check(!DM.TryIntersection(new line1(1, 2), new line1(2.00001f, 3), out shared)
            && shared == default(line1), "small gap is empty");
        Check(!DM.TryIntersection(new line1(float.NaN, 2), new line1(1, 3), out shared), "NaN intersection");
        Check(DM.TryIntersection(new intline1(5, 2), new intline1(5, 8), out var touching)
            && touching == new intline1(5, 5), "closed integer boundary");
        Check(!DM.TryIntersection(new intline1(2, 1), new intline1(5, 8), out touching)
            && touching == default(intline1), "integer gap");

        // A point segment cannot contain arbitrary points and projects everything onto its origin.
        var collapsed = new ray3(new float3(2, -1, 7), float3.zero);
        Check(DM.Contains(collapsed, collapsed.src, 0f), "zero length contains itself");
        Check(!DM.Contains(collapsed, float3.zero), "zero length excludes others");
        Check(DM.ProjectPoint(collapsed, float3.zero).Equals(collapsed.src), "zero length projection");
        Check(DM.UnLerpProjected(collapsed, float3.zero) == 0f, "zero length parameter");
        Check(DM.ProjectPoint(new line1(2f, 2f), 9f) == 2f, "scalar point projection");
        Check(DM.UnLerpProjected(new ray1(4f, 0f), 4f) == 0f, "scalar point parameter");
        Check(DM.Contains(new ray1(1f, -1f), -0.01f, 0.02f), "scalar ray tolerance");
        Check(!DM.Contains(new ray4(float4.zero, float4.zero), float4.one), "4D point segment");
        var axis = new ray2(float2.zero, new float2(100, 0));
        Check(DM.Contains(axis, new float2(50, 0.01f), 0.02f), "distance tolerance on long segment");
        Check(!DM.Contains(axis, new float2(50, 0.03f), 0.02f), "outside distance tolerance");
        Check(DM.ContainsProjected(axis, new float2(-0.01f, 8), 0.02f), "projected distance tolerance");
        Check(!DM.Contains(axis, new float2(50, 8)), "projection differs from containment");
        Check(DM.ClosestPoint(axis, new float2(150, 9)).Equals(new float2(150, 0)), "unbounded projection");
        Check(DM.ClosestPointClamp(axis, new float2(150, 9)).Equals(axis.b), "clamped projection");
        Check(!DM.Contains(new ray3(float3.zero, new float3(0.01f, 0, 0)), new float3(0, 0.1f, 0), 0.02f),
            "distance tolerance on short segment");

        // Rounding the projected position to float moves 1254 by more than the default tolerance.
        var longAxis = new ray2(float2.zero, new float2(5000, 0));
        Check(DM.Contains(longAxis, new float2(1254, 0)), "long axis containment");
        Check(DM.Contains(longAxis, new float2(1254, 0), 0f), "long axis exact containment");
        Check(!DM.Contains(longAxis, new float2(1254, 0.0002f)), "long axis near miss");
        Check(!DM.Contains(longAxis, new float2(5001, 0)), "beyond long axis end");
        var diagonal = new ray3(new float3(20, 30, 40), new float3(-5000, 10000, 15000));
        Check(DM.Contains(diagonal, new float3(-1234, 2538, 3802), 0f), "3D exact diagonal");
        var rounded = new ray2(new float2(0.1f), new float2(0.2f));
        Check(DM.Contains(rounded, rounded.b, 0f), "represented endpoint");
        var fourth = new ray4(float4.zero, new float4(0, 0, 0, 5000));
        Check(DM.Contains(fourth, new float4(0, 0, 0, 1254), 0f), "4D exact containment");
        Check(!DM.Contains(fourth, new float4(0, 0, 0.01f, 1254)), "4D near miss");
        Check(DM.Contains(new intline2(int2.zero, new int2(5000, 0)), new int2(1254, 0)), "integer long axis");
        var wide = new intline3(new int3(int.MinValue), new int3(int.MaxValue));
        Check(DM.Contains(wide, int3.zero, 0f), "wide diagonal midpoint");
        Check(!DM.Contains(wide, new int3(0, 0, 1)), "wide diagonal one unit away");
        var high = new intline4(new int4(int.MaxValue), new int4(int.MaxValue - 2));
        Check(!DM.Contains(high, new float4(2147483648f)), "float point beyond integer endpoint");

        var full = new intline1(int.MinValue, int.MaxValue);
        Check(full.center == -0.5f && full.Center == full.center, "integer midpoint");
        Check(full.Length == 4294967296f && DM.Lerp(full, 0.5f) == -0.5f, "integer span");
        Check(DM.UnLerp(new intline1(int.MaxValue - 1, int.MaxValue), int.MaxValue) == 1f, "adjacent large integers");
        Check(new line1(float.MaxValue, float.MaxValue).Center == float.MaxValue, "large finite midpoint");
        var longRay = new intray2(int2.zero, new int2(65536, 0));
        Check(longRay.Length == 65536f, "length independent of integer squared length");
        Check(DM.ClosestPointClamp(longRay, new int2(32768, 5)).Equals(new float2(32768, 0)), "long integer projection");
        var invalid = new line2(float2.zero, new float2(float.NaN, float.PositiveInfinity));
        Check(DM.IsNaN(invalid).Equals(new bool2(true, false)) && !DM.Any(DM.IsFinite(invalid)), "classify both endpoints");
        Check(DM.IsPositiveInfinity(new ray1(0, float.PositiveInfinity)), "classify displacement");
        var same = invalid;
        Check(invalid.Equals(same) && invalid != same, "NaN collection equality and IEEE operators");
        Check(new ray1(-0f, 2f).GetHashCode() == new ray1(0f, 2f).GetHashCode(), "signed zero hash");
        var gamma = DM.GammaToLinearSpace(new ray1(1f, -0.5f));
        Check(DM.IsFinite(gamma) && Math.Abs(gamma.b - DM.GammaToLinearSpace(0.5f)) < 0.00001f,
            "gamma conversion operates on endpoints");
        return count;
    }
}

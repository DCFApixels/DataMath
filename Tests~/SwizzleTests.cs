using System;
using DCFApixels.DataMath;
using DCFApixels.DataMath.DisplayAttributes;

public static class SwizzleTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string test)
        {
            if (!ok) throw new Exception("Swizzle " + test);
            count++;
        }

        Check(!SwizzleUtility.TryParse("", out _) && !SwizzleUtility.TryParse("zzzzx", out _), "length");
        Check(!SwizzleUtility.TryParse("x~", out _), "invalid character");
        Check(SwizzleUtility.TryParse("RgBa", out var rgba) && rgba == Swizzle.XYZW, "color aliases");
        Check(SwizzleUtility.ParseSafe("X-?z") == Swizzle.XZ, "skip unknown");
        Check(SwizzleUtility.Parse("x?Z") == Swizzle.X_Z, "keep placeholder");
        Check(SwizzleUtility.Parse("xyzwxxxxxxxxxxxxxxxxxxxxxxxxxxxx") == Swizzle.XYZW, "no shift wrap");
        Check(new VectorFieldAttribute(true, "zyx").IsShowDefaultDraw, "attribute");
        var source = new float4(1f, 2f, 3f, 4f);
        foreach (string name in Enum.GetNames(typeof(Swizzle)))
        {
            var expected = (Swizzle)Enum.Parse(typeof(Swizzle), name);
            Check(SwizzleUtility.TryParse(name, out var parsed) && parsed == expected, "mask " + name);
            float4 v = new float4(source, parsed);
            for (int i = 0; i < 4; i++)
            {
                float expectedValue = i < name.Length ? "_XYZW".IndexOf(name[i]) : 0;
                Check(v[i] == expectedValue, "component " + name);
            }
        }
        return count;
    }
}

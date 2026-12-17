using System;
using System.Runtime.InteropServices;
using DCFApixels.DataMath;
using DCFApixels.DataMath.Blends;

public static class ColorTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string test)
        {
            if (!ok) throw new Exception("Color " + test);
            count++;
        }

        Check(Marshal.SizeOf<color32>() == 4 && Marshal.SizeOf<color>() == 16, "packed size");
        Check(new color32(color.blue).ToRgba32() == color32.Blue, "blue");
        Check(new color32(1, 2, 3).a8 == 255 && new color32(((byte)1, (byte)2, (byte)3)).a8 == 255, "opaque default");
        Check(new color32(new color(float.NaN, -1, 0.5f, 1.1f)).ToRgba32() == 0x000080FFu, "quantize");
#if !UNITY_5_3_OR_NEWER
        Check(ColorUtility.ToSharpColor(new color(2f, -1f, 0.5f, 0f)).ToArgb() == 0x00FF0080, "System.Drawing");
#endif
        Check(colorhsv.clean.a == 0f && new colorhsv(new color(1f, 1f, 1f, 0.4f)).a == 0.4f, "alpha");
        var hsv = new colorhsv(0.1f, 0.2f, 0.3f, 0.4f);
        Check(hsv.x == hsv[0] && hsv.y == hsv[1] && hsv.z == hsv[2] && hsv.w == hsv[3], "component order");
        Check(ColorUtility.HSVToRGB(0f, 0f, 2f, false).Equals(color.white), "clamp gray");
        Check(ColorUtility.HSVToRGB(-1.5f, 1f, 1f).Equals(color.cyan), "cyclic hue");
        for (int i = 0; i < 256; i++)
        {
            var rgba = new color32((byte)i, (byte)(i ^ 153), (byte)(255 - i), (byte)i);
            Check(new color32(rgba.ToRgba32()).Equals(rgba), "pack");
            Check(new color32(new color(rgba)).Equals(rgba), "RGB roundtrip");
            Check(new color32(new colorhsv(rgba)).Equals(rgba), "HSV roundtrip");
#if UNITY_5_3_OR_NEWER
            UnityEngine.Color32 unity = (UnityEngine.Color32)rgba;
            Check(new color32(unity).Equals(rgba), "Unity Color32");
            var channel = i / 255f;
            var native = (UnityEngine.Color32)new UnityEngine.Color(channel, 0.5f, 1.2f, -1);
            Check(new color32(native).Equals(new color32(new color(channel, 0.5f, 1.2f, -1))), "Unity quantization");
#endif
        }

        var a = new float4(0f, 0.25f, 0.7f, 1f);
        var b = new float4(1f, 0f, 0.4f, 0.8f);
        foreach (BlendMode mode in Enum.GetValues(typeof(BlendMode)))
        foreach (float t in new[] { 0f, 0.5f, 1f })
        {
            var mixed = DMBlend.Blend(a, b, t, mode);
            var pair = DMBlend.Blend(a.xy, b.xy, t, mode);
            var triple = DMBlend.Blend(a.xyz, b.xyz, t, mode);
            for (int i = 0; i < 4; i++)
            {
                float scalar = DMBlend.Blend(a[i], b[i], t, mode);
                Check(DM.IsFinite(scalar) && DM.Abs(mixed[i] - scalar) < 1e-6f, "float4 " + mode);
                if (i < 3) Check(DM.Abs(triple[i] - scalar) < 1e-6f, "float3 " + mode);
                if (i < 2) Check(DM.Abs(pair[i] - scalar) < 1e-6f, "float2 " + mode);
                if (t == 0f) Check(scalar == a[i], "zero strength " + mode);
            }
        }
        foreach (float c in new[] { 0f, 0.33f, 1f })
        {
            Check(DM.Abs(DMBlend.VividLight(c, 0.5f, 1f) - c) < 1e-6f, "neutral vivid light");
            Check(DM.Abs(DMBlend.PinLight(c, 0.5f, 1f) - c) < 1e-6f, "neutral pin light");
        }
        var iterator = color.cyan.GetEnumerator();
        Check(iterator.MoveNext() && iterator.Current == 0f && iterator.MoveNext() && iterator.Current == 1f, "enumerate");
        iterator.Reset();
        Check(iterator.MoveNext() && iterator.Current == 0f, "enumerator reset");
#if DEBUG || !DCFADATAMATH_DISABLE_SANITIZE_CHECKS
        foreach (int index in new[] { -1, 4 })
        {
            try { hsv[index] = 1; throw new Exception("invalid colorhsv index"); } catch (IndexOutOfRangeException) { count++; }
            try { _ = color.white[index]; throw new Exception("invalid color index"); } catch (IndexOutOfRangeException) { count++; }
            try { _ = new color32()[index]; throw new Exception("invalid color32 index"); } catch (IndexOutOfRangeException) { count++; }
        }
#endif
        return count;
    }
}

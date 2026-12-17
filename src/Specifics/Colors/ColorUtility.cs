#pragma warning disable CS8981
using DotnetColor = System.Drawing.Color;

namespace DCFApixels.DataMath
{
    public static class ColorUtility
    {

        // Match Color32 quantization, including tie-to-even rounding. NaN maps to zero.
        internal static byte ToByte(float channel)
        {
            if (!(channel > 0f)) return 0;
            if (channel >= 1f) return byte.MaxValue;
            return (byte)System.MathF.Round(channel * byte.MaxValue);
        }

        public static DotnetColor ToSharpColor<T>(T color) where T : IColor
        {
            return DotnetColor.FromArgb(ToByte(color.a), ToByte(color.r), ToByte(color.g), ToByte(color.b));
        }
        public static DotnetColor ToSharpColor(color color)
        {
            return ToSharpColor<color>(color);
        }
        public static DotnetColor ToSharpColor(colorhsv hsvColor)
        {
            return ToSharpColor(HSVToRGB(hsvColor));
        }

        public static colorhsv RGBToHSV(color rgbColor)
        {
            colorhsv result = new colorhsv();
            RGBToHSV(rgbColor, out result.h, out result.s, out result.v);
            result.a = rgbColor.a;
            return result;
        }
        public static void RGBToHSV(color rgbColor, out float h, out float s, out float v)
        {
            if ((rgbColor.b > rgbColor.g) && (rgbColor.b > rgbColor.r))
            {
                RGBToHSVInternal(4f, rgbColor.b, rgbColor.r, rgbColor.g, out h, out s, out v);
            }
            else if (rgbColor.g > rgbColor.r)
            {
                RGBToHSVInternal(2f, rgbColor.g, rgbColor.b, rgbColor.r, out h, out s, out v);
            }
            else
            {
                RGBToHSVInternal(0f, rgbColor.r, rgbColor.g, rgbColor.b, out h, out s, out v);
            }
        }
        private static void RGBToHSVInternal(float offset, float dominantcolor, float colorone, float colortwo, out float h, out float s, out float v)
        {
            v = dominantcolor;
            if (v != 0)
            {
                float small = colorone > colortwo ? colortwo : colorone;
                float diff = v - small;

                if (diff != 0)
                {
                    s = diff / v;
                    h = offset + ((colorone - colortwo) / diff);
                }
                else
                {
                    s = 0;
                    h = offset + (colorone - colortwo);
                }
                h /= 6;
                if (h < 0)
                    h += 1.0f;
                return;
            }
            s = 0;
            h = 0;
        }


        public static color HSVToRGB(colorhsv hsvColor)
        {
            color result = HSVToRGB(hsvColor.h, hsvColor.s, hsvColor.v);
            result.a = hsvColor.a;
            return result;
        }
        public static color HSVToRGB(float h, float s, float v)
        {
            return HSVToRGB(h, s, v, true);
        }
        public static color HSVToRGB(float h, float s, float v, bool hdr)
        {
            // Hue is cyclic. Wrap before multiplying so even large finite offsets are valid.
            float sector = (h - System.MathF.Floor(h)) * 6f;
            int index = (int)sector;
            float fraction = sector - index;
            float low = v * (1f - s);
            float falling = v * (1f - s * fraction);
            float rising = v * (1f - s * (1f - fraction));
            color result;
            switch (index)
            {
                case 1: result = new color(falling, v, low); break;
                case 2: result = new color(low, v, rising); break;
                case 3: result = new color(low, falling, v); break;
                case 4: result = new color(rising, low, v); break;
                case 5: result = new color(v, low, falling); break;
                default: result = new color(v, rising, low); break;
            }
            if (!hdr)
            {
                result.r = DM.Clamp01(result.r);
                result.g = DM.Clamp01(result.g);
                result.b = DM.Clamp01(result.b);
            }
            return result;
        }
    }
}

#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct ray1
    {
        #region Length/Normalized
        public float From { [IN(LINE)] get { return a; } [IN(LINE)] set { a = value; } }
        public float To { [IN(LINE)] get { return b; } [IN(LINE)] set { b = value; } }
        public float Min { [IN(LINE)] get { return DM.Min(this); } }
        public float Max { [IN(LINE)] get { return DM.Max(this); } }
        public float Center { [IN(LINE)] get { return center; } }
        public float Length { [IN(LINE)] get { return DM.Length(this); } }
        public float LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public ray1 Normalized { [IN(LINE)] get { return new ray1(src, DM.NormalizeSafe(dir)); } }
        #endregion
    }
    public static partial class DM  // ray1
    {
        #region Abs
        [IN(LINE)] public static ray1 Abs(ray1 a) { return new ray1(a.src, Abs(a.dir)); }
        #endregion

        #region Min/Max
        [IN(LINE)] public static float Max(ray1 range) { return IsPositive(range.dir) ? range.src + range.dir : range.src; }
        [IN(LINE)] public static float Min(ray1 range) { return IsPositive(range.dir) ? range.src : range.src + range.dir; }
        #endregion

        #region Real Value State Checks
        [IN(LINE)] public static bool IsNegative(ray1 a) { return float.IsNegative(a.src); }
        [IN(LINE)] public static bool IsPositive(ray1 a) { return !float.IsNegative(a.src); }
        [IN(LINE)] public static bool IsFinite(ray1 a) { return IsFinite(a.src) && IsFinite(a.dir); }
        [IN(LINE)] public static bool IsNaN(ray1 a) { return IsNaN(a.src) || IsNaN(a.dir); }
        [IN(LINE)] public static bool IsInfinity(ray1 a) { return IsInfinity(a.src) || IsInfinity(a.dir); }
        [IN(LINE)] public static bool IsNegativeInfinity(ray1 a) { return IsNegativeInfinity(a.src) || IsNegativeInfinity(a.dir); }
        [IN(LINE)] public static bool IsPositiveInfinity(ray1 a) { return IsPositiveInfinity(a.src) || IsPositiveInfinity(a.dir); }
        #endregion

        #region Space Converts
        [IN(LINE)] public static ray1 GammaToLinearSpace(ray1 a) { return new ray1(GammaToLinearSpace(new line1(a))); }
        [IN(LINE)] public static ray1 LinearToGammaSpace(ray1 a) { return new ray1(LinearToGammaSpace(new line1(a))); }
        [IN(LINE)] public static ray1 Degrees(ray1 radians) { return new ray1(Degrees(radians.src), Degrees(radians.dir)); }
        [IN(LINE)] public static ray1 Radians(ray1 degrees) { return new ray1(Radians(degrees.src), Radians(degrees.dir)); }
        #endregion

        #region Length/Distance/Normalize
        [IN(LINE)] public static float Length(ray1 a) { return Length(a.dir); }
        [IN(LINE)] public static float LengthSq(ray1 a) { return LengthSq(a.dir); }
        [IN(LINE)] public static ray1 Normalize(ray1 a) { return new ray1(a.src, Normalize(a.dir)); }
        [IN(LINE)] public static ray1 NormalizeSafe(ray1 a, float defaultvalue = 0f) { return new ray1(a.src, NormalizeSafe(a.dir, defaultvalue)); }
        [IN(LINE)] public static bool IsNormalized(ray1 a) { return IsNormalized(a.dir); }
        #endregion

        #region Other
        [IN(LINE)] public static ray1 Reverse(ray1 a) { return new ray1(a.src + a.dir, -a.dir); }
        [IN(LINE)] public static float GetPoint(ray1 ray, float distance) { return ray.src + ray.dir * distance; }
        [IN(LINE)] public static bool Contains(ray1 range, float a, float tolerance = 0.0001f) { return a >= range.Min - tolerance && a <= range.Max + tolerance; }
        [IN(LINE)] public static float ProjectPoint(ray1 ray, float point) { return ClosestPoint(ray, point); }
        [IN(LINE)] public static float UnLerpProjected(ray1 ray, float point) { return ray.dir == 0f ? 0f : (point - ray.src) / ray.dir; }
        [IN(LINE)] public static float ClosestPoint(ray1 ray, float point) { return ray.dir == 0f ? ray.src : point; }
        [IN(LINE)] public static float ClosestPointClamp(ray1 ray, float point) { return Clamp(point, ray.Min, ray.Max); }
        [IN(LINE)] public static bool ContainsProjected(ray1 ray, float point, float tolerance = 0.0001f) { return Contains(ray, point, tolerance); }
        [IN(LINE)] public static bool ContainsProjected(ray1 a, ray1 b, float tolerance = 0.0001f) { return Contains(new line1(a), new line1(b), tolerance); }
        [IN(LINE)] public static bool OverlapsProjected(ray1 a, ray1 b, float tolerance = 0.0001f) { return Overlaps(new line1(a), new line1(b), tolerance); }
        [IN(LINE)] public static ray1 Expand(ray1 ray, float amount)
        {
            if (ray.dir < 0f) { return new ray1(ray.src + amount, ray.dir - amount * 2f); }
            return new ray1(ray.src - amount, ray.dir + amount * 2f);
        }
        #endregion
    }
}

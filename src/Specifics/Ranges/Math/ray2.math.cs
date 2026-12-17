#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct ray2
    {
        #region Length/Normalized
        public float2 From { [IN(LINE)] get { return a; } [IN(LINE)] set { a = value; } }
        public float2 To { [IN(LINE)] get { return b; } [IN(LINE)] set { b = value; } }
        public float2 Min { [IN(LINE)] get { return DM.Min(this); } }
        public float2 Max { [IN(LINE)] get { return DM.Max(this); } }
        public float2 Center { [IN(LINE)] get { return center; } }
        public float Length { [IN(LINE)] get { return DM.Length(this); } }
        public float LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public ray2 Normalized { [IN(LINE)] get { return new ray2(src, DM.NormalizeSafe(dir)); } }
        #endregion
    }
    public static partial class DM // ray2
    {
        #region Abs
        [IN(LINE)] public static ray2 Abs(ray2 a) { return new ray2(a.src, Abs(a.dir)); }
        #endregion

        #region Min/Max
        [IN(LINE)] public static float2 Max(ray2 range) { return Select(range.src, range.src + range.dir, range.dir >= 0f); }
        [IN(LINE)] public static float2 Min(ray2 range) { return Select(range.src + range.dir, range.src, range.dir >= 0f); }
        #endregion

        #region Real Value State Checks
        [IN(LINE)] public static bool2 IsNegative(ray2 a) { return IsNegative(a.src); }
        [IN(LINE)] public static bool2 IsPositive(ray2 a) { return IsPositive(a.src); }
        [IN(LINE)] public static bool2 IsFinite(ray2 a) { return IsFinite(a.src) & IsFinite(a.dir); }
        [IN(LINE)] public static bool2 IsNaN(ray2 a) { return IsNaN(a.src) | IsNaN(a.dir); }
        [IN(LINE)] public static bool2 IsInfinity(ray2 a) { return IsInfinity(a.src) | IsInfinity(a.dir); }
        [IN(LINE)] public static bool2 IsNegativeInfinity(ray2 a) { return IsNegativeInfinity(a.src) | IsNegativeInfinity(a.dir); }
        [IN(LINE)] public static bool2 IsPositiveInfinity(ray2 a) { return IsPositiveInfinity(a.src) | IsPositiveInfinity(a.dir); }
        #endregion

        #region Space Converts
        [IN(LINE)] public static ray2 GammaToLinearSpace(ray2 a) { return new ray2(GammaToLinearSpace(new line2(a))); }
        [IN(LINE)] public static ray2 LinearToGammaSpace(ray2 a) { return new ray2(LinearToGammaSpace(new line2(a))); }
        [IN(LINE)] public static ray2 Degrees(ray2 radians) { return new ray2(Degrees(radians.src), Degrees(radians.dir)); }
        [IN(LINE)] public static ray2 Radians(ray2 degrees) { return new ray2(Radians(degrees.src), Radians(degrees.dir)); }
        #endregion

        #region Length/Distance/Normalize
        [IN(LINE)] public static float Length(ray2 a) { return Length(a.dir); }
        [IN(LINE)] public static float LengthSq(ray2 a) { return LengthSq(a.dir); }
        [IN(LINE)] public static ray2 Normalize(ray2 a) { return new ray2(a.src, Normalize(a.dir)); }
        [IN(LINE)] public static ray2 NormalizeSafe(ray2 a, float defaultvalue = 0f) { return new ray2(a.src, NormalizeSafe(a.dir, defaultvalue)); }
        [IN(LINE)] public static bool IsNormalized(ray2 a) { return IsNormalized(a.dir); }
        #endregion

        #region Other
        [IN(LINE)] public static ray2 Reverse(ray2 a) { return new ray2(a.src + a.dir, -a.dir); }
        [IN(LINE)] public static float2 GetPoint(ray2 ray, float distance) { return ray.src + ray.dir * distance; }
        /// <summary>Tests distance to the finite segment. Tolerance is measured in the same units as point.</summary>
        [IN(LINE)] public static bool Contains(ray2 line, float2 point, float tolerance = 0.0001f)
        {
            // The endpoint exposed by the ray is rounded to float, even at zero tolerance.
            if (All(point == line.b) && All(IsFinite(point))) { return tolerance >= 0f; }
            return ContainsSegment(line.dir, (double2)point - line.src, tolerance);
        }
        [IN(LINE)]
        private static bool ContainsSegment(double2 dir, double2 offset, double tolerance)
        {
            if (tolerance < 0d) { return false; }
            double toleranceSq = tolerance * tolerance;
            double projection = Dot(dir, offset);
            if (projection <= 0d) { return LengthSq(offset) <= toleranceSq; }
            double lengthSq = LengthSq(dir);
            if (projection >= lengthSq) { return LengthSq(offset - dir) <= toleranceSq; }
            // Squared parallelogram area equals length squared times perpendicular distance squared.
            double areaSq = Sq(Cross(dir, offset));
            return areaSq <= toleranceSq * lengthSq;
        }
        [IN(LINE)] public static float2 ProjectPoint(ray2 ray, float2 point) { return ClosestPoint(ray, point); }
        /// <summary>Returns the parameter of the projection on the supporting line, or zero for a point segment.</summary>
        [IN(LINE)]
        public static float UnLerpProjected(ray2 ray, float2 point)
        {
            float lengthSq = LengthSq(ray.dir);
            return lengthSq == 0f ? 0f : Dot(point - ray.src, ray.dir) / lengthSq;
        }
        [IN(LINE)] public static float2 ClosestPoint(ray2 ray, float2 point) { return GetPoint(ray, UnLerpProjected(ray, point)); }
        [IN(LINE)] public static float2 ClosestPointClamp(ray2 ray, float2 point) { return GetPoint(ray, Clamp01(UnLerpProjected(ray, point))); }
        [IN(LINE)]
        public static bool ContainsProjected(ray2 ray, float2 point, float tolerance = 0.0001f)
        {
            float lengthSq = LengthSq(ray.dir);
            if (lengthSq <= 0f) { return LengthSq(point - ray.src) <= tolerance * tolerance; }
            float dot = Dot(ray.dir, point - ray.src);
            // Dot products measure distance scaled by the segment length.
            float margin = tolerance * Sqrt(lengthSq);
            return dot >= -margin && dot <= lengthSq + margin;
        }
        [IN(LINE)]
        public static bool ContainsProjected(ray2 a, ray2 b, float tolerance = 0.0001f)
        {
            float lengthSq = LengthSq(a.dir);
            if (lengthSq <= 0f) { return ContainsProjected(a, b.src, tolerance) && ContainsProjected(a, b.src + b.dir, tolerance); }
            line1 aProjection = new line1(0f, lengthSq);
            line1 bProjection = new line1(Dot(a.dir, b.src - a.src), Dot(a.dir, b.src + b.dir - a.src));
            return Contains(aProjection, bProjection, tolerance * Sqrt(lengthSq));
        }
        [IN(LINE)]
        public static bool OverlapsProjected(ray2 a, ray2 b, float tolerance = 0.0001f)
        {
            float lengthSq = LengthSq(a.dir);
            if (lengthSq <= 0f) { return ContainsProjected(b, a.src, tolerance); }
            line1 aProjection = new line1(0f, lengthSq);
            line1 bProjection = new line1(Dot(a.dir, b.src - a.src), Dot(a.dir, b.src + b.dir - a.src));
            return Overlaps(aProjection, bProjection, tolerance * Sqrt(lengthSq));
        }
        [IN(LINE)]
        public static ray2 Expand(ray2 ray, float amount)
        {
            float lengthSq = LengthSq(ray.dir);
            if (lengthSq <= 0f) { return ray; }
            float2 offset = Normalize(ray.dir) * amount;
            return new ray2(ray.src - offset, ray.dir + offset * 2f);
        }
        #endregion
    }
}

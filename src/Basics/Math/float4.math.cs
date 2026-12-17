#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using DCFApixels.DataMath.Internal;
using System.ComponentModel;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct float4
    {
        #region Length/Normalized
        public float Length { [IN(LINE)] get { return DM.Length(this); } }
        public float LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public float4 Normalized { [IN(LINE)] get { return DM.Normalize(this); } }
        #endregion
    }
    public static partial class DM // float4
    {
        #region Abs/Sign
        [IN(LINE)] public static float4 Abs(float4 a) { return new float4(Abs(a.x), Abs(a.y), Abs(a.z), Abs(a.w)); }
        [IN(LINE)] public static float4 Sign(float4 a) { return new float4(Sign(a.x), Sign(a.y), Sign(a.z), Sign(a.w)); }
        [IN(LINE)] public static float4 SoftSign(float4 a) { return new float4(SoftSign(a.x), SoftSign(a.y), SoftSign(a.z), SoftSign(a.w)); }
        [IN(LINE)] public static int4 Sign2Int(float4 a) { return new int4(Sign2Int(a.x), Sign2Int(a.y), Sign2Int(a.z), Sign2Int(a.w)); }
        #endregion

        #region Round/Floor/Ceil
        [IN(LINE)] public static float4 Round(float4 a) { return new float4(Round(a.x), Round(a.y), Round(a.z), Round(a.w)); }
        [IN(LINE)] public static int4 Round2Int(float4 a) { return new int4(Round2Int(a.x), Round2Int(a.y), Round2Int(a.z), Round2Int(a.w)); }
        [IN(LINE)] public static float4 Floor(float4 a) { return new float4(Floor(a.x), Floor(a.y), Floor(a.z), Floor(a.w)); }
        [IN(LINE)] public static int4 Floor2Int(float4 a) { return new int4(Floor2Int(a.x), Floor2Int(a.y), Floor2Int(a.z), Floor2Int(a.w)); }
        [IN(LINE)] public static float4 Ceil(float4 a) { return new float4(Ceil(a.x), Ceil(a.y), Ceil(a.z), Ceil(a.w)); }
        [IN(LINE)] public static int4 Ceil2Int(float4 a) { return new int4(Ceil2Int(a.x), Ceil2Int(a.y), Ceil2Int(a.z), Ceil2Int(a.w)); }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [IN(LINE)] public static uint4 Round2UInt(float4 a) { return new uint4(Round2UInt(a.x), Round2UInt(a.y), Round2UInt(a.z), Round2UInt(a.w)); }
        [EditorBrowsable(EditorBrowsableState.Never)]
        [IN(LINE)] public static uint4 Floor2UInt(float4 a) { return new uint4(Floor2UInt(a.x), Floor2UInt(a.y), Floor2UInt(a.z), Floor2UInt(a.w)); }
        [EditorBrowsable(EditorBrowsableState.Never)]
        [IN(LINE)] public static uint4 Ceil2UInt(float4 a) { return new uint4(Ceil2UInt(a.x), Ceil2UInt(a.y), Ceil2UInt(a.z), Ceil2UInt(a.w)); }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)] public static float4 Clamp(float4 a, float4 min, float4 max) { return Max(min, Min(max, a)); }
        /// <summary> Clamps the value between 0 and 1. </summary>
        [IN(LINE)] public static float4 Clamp01(float4 a) { return Clamp(a, 0f, 1f); }
        /// <summary> Clamps the value between -1 and 1. </summary>
        [IN(LINE)] public static float4 ClampMirror1(float4 a) { return Clamp(a, -1f, 1f); }

        [IN(LINE)] public static float4 Repeat(float4 a, float4 length) { return new float4(Repeat(a.x, length.x), Repeat(a.y, length.y), Repeat(a.z, length.z), Repeat(a.w, length.w)); }
        [IN(LINE)] public static float4 Repeat(float4 a, float4 min, float4 max) { return new float4(Repeat(a.x, min.x, max.x), Repeat(a.y, min.y, max.y), Repeat(a.z, min.z, max.z), Repeat(a.w, min.w, max.w)); }
        [IN(LINE)] public static float4 Repeat01(float4 a) { return Repeat(a, 1f); }
        [IN(LINE)] public static float4 RepeatMirror1(float4 a) { return Repeat(a, -1f, 1f); }

        [IN(LINE)] public static float4 PingPong(float4 a, float4 length) { return new float4(PingPong(a.x, length.x), PingPong(a.y, length.y), PingPong(a.z, length.z), PingPong(a.w, length.w)); }
        [IN(LINE)] public static float4 PingPong(float4 a, float4 min, float4 max) { return new float4(PingPong(a.x, min.x, max.x), PingPong(a.y, min.y, max.y), PingPong(a.z, min.z, max.z), PingPong(a.w, min.w, max.w)); }
        [IN(LINE)] public static float4 PingPong01(float4 a) { return PingPong(a, 1f); }
        [IN(LINE)] public static float4 PingPongMirror1(float4 a) { return PingPong(a, -1f, 1f); }
        #endregion

        #region SmoothStep
        /// <summary> Clamps the value between from and to. </summary>
        [IN(LINE)]
        public static float4 SmoothStep(float4 from, float4 to, float4 a)
        {
            var t = UnLerpClamp(from, to, a);
            return t * t * (3.0f - (2.0f * t));
        }
        /// <summary> Clamps the value between 0 and 1. </summary>
        [IN(LINE)] public static float4 SmoothStep01(float4 a) { return SmoothStep(0f, 1f, a); }
        /// <summary> Clamps the value between -1 and 1. </summary>
        [IN(LINE)] public static float4 SmoothStepMirror1(float4 a) { return SmoothStep(-1f, 1f, a); }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(float4 a) { return a.x != default && a.y != default && a.z != default && a.w != default; }
        [IN(LINE)] public static bool Any(float4 a) { return a.x != default || a.y != default || a.z != default || a.w != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static float4 Max(float4 a, float4 b) { return new float4(Max(a.x, b.x), Max(a.y, b.y), Max(a.z, b.z), Max(a.w, b.w)); }
        [IN(LINE)] public static float4 AbsMax(float4 a, float4 b) { return new float4(AbsMax(a.x, b.x), AbsMax(a.y, b.y), AbsMax(a.z, b.z), AbsMax(a.w, b.w)); }
        [IN(LINE)] public static float4 Min(float4 a, float4 b) { return new float4(Min(a.x, b.x), Min(a.y, b.y), Min(a.z, b.z), Min(a.w, b.w)); }
        [IN(LINE)] public static float4 AbsMin(float4 a, float4 b) { return new float4(AbsMin(a.x, b.x), AbsMin(a.y, b.y), AbsMin(a.z, b.z), AbsMin(a.w, b.w)); }
        [IN(LINE)] public static float CMax(float4 a) { return CMax(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static float CAbsMax(float4 a) { return CAbsMax(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static float CMin(float4 a) { return CMin(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static float CAbsMin(float4 a) { return CAbsMin(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static float CSum(float4 a) { return (a.x + a.y) + (a.z + a.w); }
        #endregion

        #region Lerp/Slerp/MoveTowards/Angle
        [IN(LINE)] public static float4 Lerp(float4 start, float4 end, float4 t) { return start + t * (end - start); }
        [IN(LINE)] public static float4 LerpClamp(float4 start, float4 end, float4 t) { return Lerp(start, end, Clamp01(t)); }
        [IN(LINE)] public static float4 LerpRepeat(float4 start, float4 end, float4 t) { return Lerp(start, end, Repeat01(t)); }

        [IN(LINE)] public static float4 UnLerp(float4 start, float4 end, float4 a) { return new float4(UnLerp(start.x, end.x, a.x), UnLerp(start.y, end.y, a.y), UnLerp(start.z, end.z, a.z), UnLerp(start.w, end.w, a.w)); }
        [IN(LINE)] public static float4 UnLerpClamp(float4 start, float4 end, float4 a) { return Clamp01(UnLerp(start, end, a)); }
        [IN(LINE)] public static float4 UnLerpRepeat(float4 start, float4 end, float4 a) { return Repeat01(UnLerp(start, end, a)); }

        [IN(LINE)]
        public static float4 Slerp(float4 start, float4 end, float t)
        {
            float lengthStart = Length(start);
            float lengthEnd = Length(end);

            if (lengthStart < 1e-8f || lengthEnd < 1e-8f)
            {
                return Lerp(start, end, t);
            }

            float4 normStart = start / lengthStart;
            float4 normEnd = end / lengthEnd;
            float cosTheta = Dot(normStart, normEnd);
            cosTheta = ClampMirror1(cosTheta);

            float theta = Acos(cosTheta);
            float sinTheta = Sin(theta);

            if (sinTheta < 1e-8f)
            {
                return Lerp(start, end, t);
            }

            float weightStart = Sin((1f - t) * theta) / sinTheta;
            float weightEnd = Sin(t * theta) / sinTheta;

            float4 direction = normStart * weightStart + normEnd * weightEnd;
            float magnitude = Lerp(lengthStart, lengthEnd, t);

            return direction * magnitude;
        }
        [IN(LINE)] public static float4 SlerpClamp(float4 start, float4 end, float t) { return Slerp(start, end, Clamp01(t)); }
        [IN(LINE)] public static float4 SlerpRepeat(float4 start, float4 end, float t) { return Slerp(start, end, Repeat01(t)); }

        [IN(LINE)]
        public static float4 Remap(float4 oldStart, float4 oldEnd, float4 newStart, float4 newEnd, float4 v)
        {
            return Lerp(newStart, newEnd, UnLerp(oldStart, oldEnd, v));
        }

        [IN(LINE)]
        public static float4 LerpAngle(float4 start, float4 end, float t) { return start + DeltaAngle(start, end) * t; }
        [IN(LINE)] public static float4 LerpAngleClamp(float4 start, float4 end, float t) { return LerpAngle(start, end, Clamp01(t)); }
        [IN(LINE)] public static float4 LerpAngleRepeat(float4 start, float4 end, float t) { return LerpAngle(start, end, Repeat01(t)); }

        [IN(LINE)]
        public static float4 DeltaAngle(float4 current, float4 target) { return new float4(DeltaAngle(current.x, target.x), DeltaAngle(current.y, target.y), DeltaAngle(current.z, target.z), DeltaAngle(current.w, target.w)); }
        [IN(LINE)]
        public static float Angle(float4 from, float4 to)
        {
            float sqrt = Sqrt(LengthSq(from) * LengthSq(to));
            if (sqrt < 1E-15f) { return 0f; }
            float dot = ClampMirror1(Dot(from, to) / sqrt);
            return Degrees(Acos(dot));
        }

        [IN(LINE)]
        public static float4 MoveTowards(float4 from, float4 to, float distance)
        {
            float4 dif = to - from;
            float len = Length(dif);
            if (len == 0 || len <= distance) return to;
            return from + dif / len * distance;
        }
        [IN(LINE)]
        public static float4 MoveTowards(float4 from, float4 to, float distance, out float excess)
        {
            float4 dif = to - from;
            float len = Length(dif);
            excess = Max(0f, distance - len);
            if (len == 0 || len <= distance) return to;
            return from + dif / len * distance;
        }
        [IN(LINE)]
        public static float4 MoveTowardsAngle(float4 current, float4 target, float maxDelta)
        {
            float4 delta = DeltaAngle(current, target);
            if (maxDelta >= 0 && LengthSq(delta) <= maxDelta * maxDelta) return target;
            return MoveTowards(current, current + delta, maxDelta);
        }
        #endregion

        #region Real Value State Checks
        [IN(LINE)] public static bool4 IsNegative(float4 a) { return new bool4(IsNegative(a.x), IsNegative(a.y), IsNegative(a.z), IsNegative(a.w)); }
        [IN(LINE)] public static bool4 IsPositive(float4 a) { return new bool4(IsPositive(a.x), IsPositive(a.y), IsPositive(a.z), IsPositive(a.w)); }
        [IN(LINE)] public static bool4 IsNormalReal(float4 a) { return new bool4(IsNormalReal(a.x), IsNormalReal(a.y), IsNormalReal(a.z), IsNormalReal(a.w)); }
        [IN(LINE)] public static bool4 IsFinite(float4 a) { return new bool4(IsFinite(a.x), IsFinite(a.y), IsFinite(a.z), IsFinite(a.w)); }
        [IN(LINE)] public static bool4 IsNaN(float4 a) { return new bool4(IsNaN(a.x), IsNaN(a.y), IsNaN(a.z), IsNaN(a.w)); }
        [IN(LINE)] public static bool4 IsInfinity(float4 a) { return new bool4(IsInfinity(a.x), IsInfinity(a.y), IsInfinity(a.z), IsInfinity(a.w)); }
        [IN(LINE)] public static bool4 IsNegativeInfinity(float4 a) { return new bool4(IsNegativeInfinity(a.x), IsNegativeInfinity(a.y), IsNegativeInfinity(a.z), IsNegativeInfinity(a.w)); }
        [IN(LINE)] public static bool4 IsPositiveInfinity(float4 a) { return new bool4(IsPositiveInfinity(a.x), IsPositiveInfinity(a.y), IsPositiveInfinity(a.z), IsPositiveInfinity(a.w)); }
        #endregion

        #region Space Converts
        [IN(LINE)] public static float4 GammaToLinearSpace(float4 a) { const float Gamma = 2.2f; return Pow(a, Gamma); }
        [IN(LINE)] public static float4 LinearToGammaSpace(float4 a) { const float InverseGamma = 1.0f / 2.2f; return Pow(a, InverseGamma); }
        /// <summary> Convert Radians to Degrees. x * 57.296~ </summary>
        [IN(LINE)] public static float4 Degrees(float4 radians) { return radians * Rad2Deg; }
        /// <summary> Convert Degrees to Radians. x * 0.0175~ </summary>
        [IN(LINE)] public static float4 Radians(float4 degrees) { return degrees * Deg2Rad; }
        #endregion

        #region Approximately
        [IN(LINE)] public static bool4 Approximately(float4 a, float4 b) { return new bool4(Approximately(a.x, b.x), Approximately(a.y, b.y), Approximately(a.z, b.z), Approximately(a.w, b.w)); }
        [IN(LINE)] public static bool4 Approximately(float4 a, float4 b, float4 tolerance) { return Abs(b - a) < tolerance; }
        #endregion

        #region Pow2
        [IN(LINE)] public static float4 CeilPow2(float4 value) { return new float4(CeilPow2(value.x), CeilPow2(value.y), CeilPow2(value.z), CeilPow2(value.w)); }
        [IN(LINE)] public static float4 FloorPow2(float4 value) { return new float4(FloorPow2(value.x), FloorPow2(value.y), FloorPow2(value.z), FloorPow2(value.w)); }
        [IN(LINE)] public static float4 RoundPow2(float4 value) { return new float4(RoundPow2(value.x), RoundPow2(value.y), RoundPow2(value.z), RoundPow2(value.w)); }
        [IN(LINE)] public static bool4 IsPow2(float4 value) { return new bool4(IsPow2(value.x), IsPow2(value.y), IsPow2(value.z), IsPow2(value.w)); }
        #endregion

        #region Length/Distance/Normalize
        [IN(LINE)] public static float Length(float4 a) { return Sqrt(Dot(a, a)); }
        [IN(LINE)] public static float LengthSq(float4 a) { return Dot(a, a); }
        [IN(LINE)] public static float Distance(float4 a, float4 b) { return Length(b - a); }
        [IN(LINE)] public static float DistanceSq(float4 a, float4 b) { return LengthSq(b - a); }
        [IN(LINE)] public static float4 Normalize(float4 a) { return 1.0f / Sqrt(Dot(a, a)) * a; }
        [IN(LINE)]
        public static float4 NormalizeSafe(float4 a, float4 defaultvalue = default)
        {
            var lenSq = Dot(a, a);
            return lenSq >= FloatMinNormal && IsFinite(lenSq) ? RSqrt(lenSq) * a : defaultvalue;
        }
        [IN(LINE)] public static bool IsNormalized(float4 a) { return Abs(LengthSq(a) - 1) < FloatZeroTolerance; }
        #endregion

        #region Other
        [IN(LINE)] public static float4 Project(float4 a, float4 ontoB) { return (Dot(a, ontoB) / Dot(ontoB, ontoB)) * ontoB; }
        [IN(LINE)]
        public static float4 ProjectSafe(float4 a, float4 ontoB, float4 defaultValue = default)
        {
            var lenSq = Dot(ontoB, ontoB);
            if (lenSq == 0 || !IsFinite(lenSq)) return defaultValue;
            var proj = (Dot(a, ontoB) / lenSq) * ontoB;
            return All(IsFinite(proj)) ? proj : defaultValue;
        }
        [IN(LINE)] public static float4 Reflect(float4 v, float4 n) { return v - 2f * n * Dot(v, n); }

        [IN(LINE)] public static float4 Select(float4 falseValue, float4 trueValue, bool4 test) { return new float4(test.x ? trueValue.x : falseValue.x, test.y ? trueValue.y : falseValue.y, test.z ? trueValue.z : falseValue.z, test.w ? trueValue.w : falseValue.w); }
        [IN(LINE)] public static float4 Select(float4 falseValue, float4 trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static float4 Step(float4 threshold, float4 a) { return Select(0.0f, 1.0f, a >= threshold); }
        [IN(LINE)] public static int4 Step2Int(float4 threshold, float4 a) { return Select((int4)0, 1, a >= threshold); }

        [IN(LINE)] public static float4 Cos(float4 a) { return new float4(Cos(a.x), Cos(a.y), Cos(a.z), Cos(a.w)); }
        [IN(LINE)] public static float4 Cosh(float4 a) { return new float4(Cosh(a.x), Cosh(a.y), Cosh(a.z), Cosh(a.w)); }
        [IN(LINE)] public static float4 Acos(float4 a) { return new float4(Acos(a.x), Acos(a.y), Acos(a.z), Acos(a.w)); }
        [IN(LINE)] public static float4 Sin(float4 a) { return new float4(Sin(a.x), Sin(a.y), Sin(a.z), Sin(a.w)); }
        [IN(LINE)] public static float4 Sinh(float4 a) { return new float4(Sinh(a.x), Sinh(a.y), Sinh(a.z), Sinh(a.w)); }
        [IN(LINE)] public static float4 Asin(float4 a) { return new float4(Asin(a.x), Asin(a.y), Asin(a.z), Asin(a.w)); }

        [IN(LINE)] public static float4 Atan(float4 a) { return new float4(Atan(a.x), Atan(a.y), Atan(a.z), Atan(a.w)); }
        [IN(LINE)] public static float4 Atan2(float4 a, float4 b) { return new float4(Atan2(a.x, b.x), Atan2(a.y, b.y), Atan2(a.z, b.z), Atan2(a.w, b.w)); }

        [IN(LINE)] public static float Dot(float4 a, float4 b) { return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w; }
        [IN(LINE)] public static float4 Sq(float4 a) { return a * a; }
        [IN(LINE)] public static float4 Sqrt(float4 a) { return new float4(Sqrt(a.x), Sqrt(a.y), Sqrt(a.z), Sqrt(a.w)); }
        [IN(LINE)] public static float4 RSqrt(float4 a) { return 1f / Sqrt(a); }
        [IN(LINE)] public static float4 Pow(float4 a, float4 b) { return new float4(Pow(a.x, b.x), Pow(a.y, b.y), Pow(a.z, b.z), Pow(a.w, b.w)); }
        [IN(LINE)] public static float4 Exp(float4 pow) { return new float4(Exp(pow.x), Exp(pow.y), Exp(pow.z), Exp(pow.w)); }
        [IN(LINE)] public static float4 Exp2(float4 pow) { return new float4(Exp2(pow.x), Exp2(pow.y), Exp2(pow.z), Exp2(pow.w)); }
        [IN(LINE)] public static float4 Exp10(float4 pow) { return new float4(Exp10(pow.x), Exp10(pow.y), Exp10(pow.z), Exp10(pow.w)); }
        [IN(LINE)] public static float4 Log(float4 f, float4 p) { return new float4(Log(f.x, p.x), Log(f.y, p.y), Log(f.z, p.z), Log(f.w, p.w)); }
        [IN(LINE)] public static float4 Log(float4 f) { return new float4(Log(f.x), Log(f.y), Log(f.z), Log(f.w)); }
        [IN(LINE)] public static float4 Log2(float4 f) { return new float4(Log2(f.x), Log2(f.y), Log2(f.z), Log2(f.w)); }
        [IN(LINE)] public static float4 Log10(float4 f) { return new float4(Log10(f.x), Log10(f.y), Log10(f.z), Log10(f.w)); }

        [IN(LINE)] public static float4 Tan(float4 a) { return new float4(Tan(a.x), Tan(a.y), Tan(a.z), Tan(a.w)); }
        [IN(LINE)] public static float4 Tanh(float4 a) { return new float4(Tanh(a.x), Tanh(a.y), Tanh(a.z), Tanh(a.w)); }

        [IN(LINE)] public static float4 Truncate(float4 a) { return new float4(Truncate(a.x), Truncate(a.y), Truncate(a.z), Truncate(a.w)); }

        [IN(LINE)] public static bool4 Contains(float4 rangePos, float4 rangeSize, float4 pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool4 Contains(float4 rangePos, float4 rangeSize, float4 pos, float4 size) { return new bool4(Contains(rangePos.x, rangeSize.x, pos.x, size.x), Contains(rangePos.y, rangeSize.y, pos.y, size.y), Contains(rangePos.z, rangeSize.z, pos.z, size.z), Contains(rangePos.w, rangeSize.w, pos.w, size.w)); }
        [IN(LINE)] public static bool4 Overlaps(float4 rangePos, float4 rangeSize, float4 pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool4 Overlaps(float4 rangePos, float4 rangeSize, float4 pos, float4 size) { return new bool4(Overlaps(rangePos.x, rangeSize.x, pos.x, size.x), Overlaps(rangePos.y, rangeSize.y, pos.y, size.y), Overlaps(rangePos.z, rangeSize.z, pos.z, size.z), Overlaps(rangePos.w, rangeSize.w, pos.w, size.w)); }
        #endregion


        #region Hash
        [IN(LINE)] public static uint UHash(float4 v) { return unchecked((uint)Hash(v)); }
        [IN(LINE)] public static int Hash(float4 v) { return Hash<float4>(v); }
        #endregion
    }

    public static partial class DMBasic // IVector4<float>
    {
        [IN(LINE)] public static T New<T>(float a, _4_ _ = default) where T : unmanaged, IVector4<float> { return New<T>(a, a, a, a); }
        [IN(LINE)] public static T New<T>(float4 a) where T : unmanaged, IVector4<float> { return New<T>(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static T New<T>(float x, float y, float z, float w) where T : unmanaged, IVector4<float> { T r = default; r.x = x; r.y = y; r.z = z; r.w = w; return r; }
        [IN(LINE)] public static float4 ToBasic<T>(this T a, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return new float4(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static T Add<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return New<T>(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w); }
        [IN(LINE)] public static T Sub<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return New<T>(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w); }
        [IN(LINE)] public static T Mul<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return New<T>(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w); }
        [IN(LINE)] public static T Div<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return New<T>(a.x / b.x, a.y / b.y, a.z / b.z, a.w / b.w); }
        [IN(LINE)] public static T Mod<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return New<T>(a.x % b.x, a.y % b.y, a.z % b.z, a.w % b.w); }
        [IN(LINE)] public static bool4 Equals<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return new bool4(a.x == b.x, a.y == b.y, a.z == b.z, a.w == b.w); }
        [IN(LINE)] public static bool4 Greater<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return new bool4(a.x > b.x, a.y > b.y, a.z > b.z, a.w > b.w); }
        [IN(LINE)] public static bool4 Less<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return new bool4(a.x < b.x, a.y < b.y, a.z < b.z, a.w < b.w); }
        [IN(LINE)] public static bool4 GreaterOrEquals<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return new bool4(a.x >= b.x, a.y >= b.y, a.z >= b.z, a.w >= b.w); }
        [IN(LINE)] public static bool4 LessOrEquals<T>(T a, T b, _4_ _ = default) where T : unmanaged, IVector4Impl<float> { return new bool4(a.x <= b.x, a.y <= b.y, a.z <= b.z, a.w <= b.w); }
    }
}
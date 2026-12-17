#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using System;
using System.ComponentModel;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct double4
    {
        #region Length/Normalized
        public double Length { [IN(LINE)] get { return DM.Length(this); } }
        public double LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public double4 Normalized { [IN(LINE)] get { return DM.Normalize(this); } }
        #endregion
    }
    public static partial class DM // double4
    {
        #region Abs/Sign
        [IN(LINE)] public static double4 Abs(double4 a) { return new double4(Abs(a.x), Abs(a.y), Abs(a.z), Abs(a.w)); }
        [IN(LINE)] public static double4 Sign(double4 a) { return new double4(Sign(a.x), Sign(a.y), Sign(a.z), Sign(a.w)); }
        [IN(LINE)] public static double4 SoftSign(double4 a) { return new double4(SoftSign(a.x), SoftSign(a.y), SoftSign(a.z), SoftSign(a.w)); }
        [IN(LINE)] public static int4 Sign2Int(double4 a) { return new int4(Sign2Int(a.x), Sign2Int(a.y), Sign2Int(a.z), Sign2Int(a.w)); }
        #endregion

        #region Round/Floor/Ceil
        [IN(LINE)] public static double4 Round(double4 a) { return new double4(Round(a.x), Round(a.y), Round(a.z), Round(a.w)); }
        [IN(LINE)] public static int4 Round2Int(double4 a) { return new int4(Round2Int(a.x), Round2Int(a.y), Round2Int(a.z), Round2Int(a.w)); }
        [IN(LINE)] public static double4 Floor(double4 a) { return new double4(Floor(a.x), Floor(a.y), Floor(a.z), Floor(a.w)); }
        [IN(LINE)] public static int4 Floor2Int(double4 a) { return new int4(Floor2Int(a.x), Floor2Int(a.y), Floor2Int(a.z), Floor2Int(a.w)); }
        [IN(LINE)] public static double4 Ceil(double4 a) { return new double4(Ceil(a.x), Ceil(a.y), Ceil(a.z), Ceil(a.w)); }
        [IN(LINE)] public static int4 Ceil2Int(double4 a) { return new int4(Ceil2Int(a.x), Ceil2Int(a.y), Ceil2Int(a.z), Ceil2Int(a.w)); }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [IN(LINE)] public static uint4 Round2UInt(double4 a) { return new uint4(Round2UInt(a.x), Round2UInt(a.y), Round2UInt(a.z), Round2UInt(a.w)); }
        [EditorBrowsable(EditorBrowsableState.Never)]
        [IN(LINE)] public static uint4 Floor2UInt(double4 a) { return new uint4(Floor2UInt(a.x), Floor2UInt(a.y), Floor2UInt(a.z), Floor2UInt(a.w)); }
        [EditorBrowsable(EditorBrowsableState.Never)]
        [IN(LINE)] public static uint4 Ceil2UInt(double4 a) { return new uint4(Ceil2UInt(a.x), Ceil2UInt(a.y), Ceil2UInt(a.z), Ceil2UInt(a.w)); }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)] public static double4 Clamp(double4 a, double4 min, double4 max) { return Max(min, Min(max, a)); }
        /// <summary> Clamps the value between 0 and 1. </summary>
        [IN(LINE)] public static double4 Clamp01(double4 a) { return Clamp(a, 0d, 1d); }
        /// <summary> Clamps the value between -1 and 1. </summary>
        [IN(LINE)] public static double4 ClampMirror1(double4 a) { return Clamp(a, -1d, 1d); }

        [IN(LINE)] public static double4 Repeat(double4 a, double4 length) { return new double4(Repeat(a.x, length.x), Repeat(a.y, length.y), Repeat(a.z, length.z), Repeat(a.w, length.w)); }
        [IN(LINE)] public static double4 Repeat(double4 a, double4 min, double4 max) { return new double4(Repeat(a.x, min.x, max.x), Repeat(a.y, min.y, max.y), Repeat(a.z, min.z, max.z), Repeat(a.w, min.w, max.w)); }
        [IN(LINE)] public static double4 Repeat01(double4 a) { return Repeat(a, 1d); }
        [IN(LINE)] public static double4 RepeatMirror1(double4 a) { return Repeat(a, -1d, 1d); }

        [IN(LINE)] public static double4 PingPong(double4 a, double4 length) { return new double4(PingPong(a.x, length.x), PingPong(a.y, length.y), PingPong(a.z, length.z), PingPong(a.w, length.w)); }
        [IN(LINE)] public static double4 PingPong(double4 a, double4 min, double4 max) { return new double4(PingPong(a.x, min.x, max.x), PingPong(a.y, min.y, max.y), PingPong(a.z, min.z, max.z), PingPong(a.w, min.w, max.w)); }
        [IN(LINE)] public static double4 PingPong01(double4 a) { return PingPong(a, 1d); }
        [IN(LINE)] public static double4 PingPongMirror1(double4 a) { return PingPong(a, -1d, 1d); }
        #endregion

        #region SmoothStep
        /// <summary> Clamps the value between from and to. </summary>
        [IN(LINE)]
        public static double4 SmoothStep(double4 from, double4 to, double4 a)
        {
            var t = UnLerpClamp(from, to, a);
            return t * t * (3.0d - (2.0d * t));
        }
        /// <summary> Clamps the value between 0 and 1. </summary>
        [IN(LINE)] public static double4 SmoothStep01(double4 a) { return SmoothStep(0d, 1d, a); }
        /// <summary> Clamps the value between -1 and 1. </summary>
        [IN(LINE)] public static double4 SmoothStepMirror1(double4 a) { return SmoothStep(-1d, 1d, a); }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(double4 a) { return a.x != default && a.y != default && a.z != default && a.w != default; }
        [IN(LINE)] public static bool Any(double4 a) { return a.x != default || a.y != default || a.z != default || a.w != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static double4 Max(double4 a, double4 b) { return new double4(Max(a.x, b.x), Max(a.y, b.y), Max(a.z, b.z), Max(a.w, b.w)); }
        [IN(LINE)] public static double4 AbsMax(double4 a, double4 b) { return new double4(AbsMax(a.x, b.x), AbsMax(a.y, b.y), AbsMax(a.z, b.z), AbsMax(a.w, b.w)); }
        [IN(LINE)] public static double4 Min(double4 a, double4 b) { return new double4(Min(a.x, b.x), Min(a.y, b.y), Min(a.z, b.z), Min(a.w, b.w)); }
        [IN(LINE)] public static double4 AbsMin(double4 a, double4 b) { return new double4(AbsMin(a.x, b.x), AbsMin(a.y, b.y), AbsMin(a.z, b.z), AbsMin(a.w, b.w)); }
        [IN(LINE)] public static double CMax(double4 a) { return CMax(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static double CAbsMax(double4 a) { return CAbsMax(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static double CMin(double4 a) { return CMin(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static double CAbsMin(double4 a) { return CAbsMin(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static double CSum(double4 a) { return a.x + a.y + a.z + a.w; }
        #endregion

        #region Lerp/Slerp/MoveTowards
        [IN(LINE)] public static double4 Lerp(double4 start, double4 end, double4 t) { return start + t * (end - start); }
        [IN(LINE)] public static double4 LerpClamp(double4 start, double4 end, double4 t) { return Lerp(start, end, Clamp01(t)); }
        [IN(LINE)] public static double4 LerpRepeat(double4 start, double4 end, double4 t) { return Lerp(start, end, Repeat01(t)); }

        [IN(LINE)] public static double4 UnLerp(double4 start, double4 end, double4 a) { return new double4(UnLerp(start.x, end.x, a.x), UnLerp(start.y, end.y, a.y), UnLerp(start.z, end.z, a.z), UnLerp(start.w, end.w, a.w)); }
        [IN(LINE)] public static double4 UnLerpClamp(double4 start, double4 end, double4 a) { return Clamp01(UnLerp(start, end, a)); }
        [IN(LINE)] public static double4 UnLerpRepeat(double4 start, double4 end, double4 a) { return Repeat01(UnLerp(start, end, a)); }

        [IN(LINE)]
        public static double4 Slerp(double4 start, double4 end, double t)
        {
            double lengthStart = Length(start);
            double lengthEnd = Length(end);

            if (lengthStart < 1e-8f || lengthEnd < 1e-8f)
            {
                return Lerp(start, end, t);
            }

            double4 normStart = start / lengthStart;
            double4 normEnd = end / lengthEnd;
            double cosTheta = Dot(normStart, normEnd);
            cosTheta = ClampMirror1(cosTheta);

            double theta = Acos(cosTheta);
            double sinTheta = Sin(theta);

            if (sinTheta < 1e-8f)
            {
                return Lerp(start, end, t);
            }

            double weightStart = Sin((1f - t) * theta) / sinTheta;
            double weightEnd = Sin(t * theta) / sinTheta;

            double4 direction = normStart * weightStart + normEnd * weightEnd;
            double magnitude = Lerp(lengthStart, lengthEnd, t);

            return direction * magnitude;
        }
        [IN(LINE)] public static double4 SlerpClamp(double4 start, double4 end, double t) { return Slerp(start, end, Clamp01(t)); }
        [IN(LINE)] public static double4 SlerpRepeat(double4 start, double4 end, double t) { return Slerp(start, end, Repeat01(t)); }

        [IN(LINE)]
        public static double4 Remap(double4 oldStart, double4 oldEnd, double4 newStart, double4 newEnd, double4 v)
        {
            return Lerp(newStart, newEnd, UnLerp(oldStart, oldEnd, v));
        }

        [IN(LINE)]
        public static double4 LerpAngle(double4 start, double4 end, double t) { return start + DeltaAngle(start, end) * t; }
        [IN(LINE)] public static double4 LerpAngleClamp(double4 start, double4 end, double t) { return LerpAngle(start, end, Clamp01(t)); }
        [IN(LINE)] public static double4 LerpAngleRepeat(double4 start, double4 end, double t) { return LerpAngle(start, end, Repeat01(t)); }

        [IN(LINE)]
        public static double4 DeltaAngle(double4 current, double4 target) { return new double4(DeltaAngle(current.x, target.x), DeltaAngle(current.y, target.y), DeltaAngle(current.z, target.z), DeltaAngle(current.w, target.w)); }
        [IN(LINE)]
        public static double Angle(double4 from, double4 to)
        {
            double sqrt = Sqrt(LengthSq(from) * LengthSq(to));
            if (sqrt < 1E-15f) { return 0f; }
            double dot = ClampMirror1(Dot(from, to) / sqrt);
            return Degrees(Acos(dot));
        }

        [IN(LINE)]
        public static double4 MoveTowards(double4 from, double4 to, double distance)
        {
            double4 dif = to - from;
            double len = Length(dif);
            if (len == 0 || len <= distance) return to;
            return from + dif / len * distance;
        }
        [IN(LINE)]
        public static double4 MoveTowards(double4 from, double4 to, double distance, out double excess)
        {
            double4 dif = to - from;
            double len = Length(dif);
            excess = Max(0d, distance - len);
            if (len == 0 || len <= distance) return to;
            return from + dif / len * distance;
        }
        [IN(LINE)]
        public static double4 MoveTowardsAngle(double4 current, double4 target, double maxDelta)
        {
            double4 delta = DeltaAngle(current, target);
            if (maxDelta >= 0 && LengthSq(delta) <= maxDelta * maxDelta) return target;
            return MoveTowards(current, current + delta, maxDelta);
        }
        #endregion

        #region Real Value State Checks
        [IN(LINE)] public static bool4 IsNegative(double4 a) { return new bool4(IsNegative(a.x), IsNegative(a.y), IsNegative(a.z), IsNegative(a.w)); }
        [IN(LINE)] public static bool4 IsPositive(double4 a) { return new bool4(IsPositive(a.x), IsPositive(a.y), IsPositive(a.z), IsPositive(a.w)); }
        [IN(LINE)] public static bool4 IsNormalReal(double4 a) { return new bool4(IsNormalReal(a.x), IsNormalReal(a.y), IsNormalReal(a.z), IsNormalReal(a.w)); }
        [IN(LINE)] public static bool4 IsFinite(double4 a) { return new bool4(IsFinite(a.x), IsFinite(a.y), IsFinite(a.z), IsFinite(a.w)); }
        [IN(LINE)] public static bool4 IsNaN(double4 a) { return new bool4(IsNaN(a.x), IsNaN(a.y), IsNaN(a.z), IsNaN(a.w)); }
        [IN(LINE)] public static bool4 IsInfinity(double4 a) { return new bool4(IsInfinity(a.x), IsInfinity(a.y), IsInfinity(a.z), IsInfinity(a.w)); }
        [IN(LINE)] public static bool4 IsNegativeInfinity(double4 a) { return new bool4(IsNegativeInfinity(a.x), IsNegativeInfinity(a.y), IsNegativeInfinity(a.z), IsNegativeInfinity(a.w)); }
        [IN(LINE)] public static bool4 IsPositiveInfinity(double4 a) { return new bool4(IsPositiveInfinity(a.x), IsPositiveInfinity(a.y), IsPositiveInfinity(a.z), IsPositiveInfinity(a.w)); }
        #endregion

        #region Space Converts
        [IN(LINE)] public static double4 GammaToLinearSpace(double4 a) { const double Gamma = 2.2d; return Pow(a, Gamma); }
        [IN(LINE)] public static double4 LinearToGammaSpace(double4 a) { const double InverseGamma = 1.0d / 2.2d; return Pow(a, InverseGamma); }
        /// <summary> Convert Radians to Degrees. x * 57.296~ </summary>
        [IN(LINE)] public static double4 Degrees(double4 radians) { return radians * Rad2Deg_D; }
        /// <summary> Convert Degrees to Radians. x * 0.0175~ </summary>
        [IN(LINE)] public static double4 Radians(double4 degrees) { return degrees * Deg2Rad_D; }
        #endregion

        #region Approximately
        [IN(LINE)] public static bool4 Approximately(double4 a, double4 b) { return new bool4(Approximately(a.x, b.x), Approximately(a.y, b.y), Approximately(a.z, b.z), Approximately(a.w, b.w)); }
        [IN(LINE)] public static bool4 Approximately(double4 a, double4 b, double4 tolerance) { return Abs(b - a) < tolerance; }
        #endregion

        #region Pow2
        [IN(LINE)] public static double4 CeilPow2(double4 value) { return new double4(CeilPow2(value.x), CeilPow2(value.y), CeilPow2(value.z), CeilPow2(value.w)); }
        [IN(LINE)] public static double4 FloorPow2(double4 value) { return new double4(FloorPow2(value.x), FloorPow2(value.y), FloorPow2(value.z), FloorPow2(value.w)); }
        [IN(LINE)] public static double4 RoundPow2(double4 value) { return new double4(RoundPow2(value.x), RoundPow2(value.y), RoundPow2(value.z), RoundPow2(value.w)); }
        [IN(LINE)] public static bool4 IsPow2(double4 value) { return new bool4(IsPow2(value.x), IsPow2(value.y), IsPow2(value.z), IsPow2(value.w)); }
        #endregion

        #region Length/Distance/Normalize
        [IN(LINE)] public static double Length(double4 a) { return Sqrt(Dot(a, a)); }
        [IN(LINE)] public static double LengthSq(double4 a) { return Dot(a, a); }
        [IN(LINE)] public static double Distance(double4 a, double4 b) { return Length(b - a); }
        [IN(LINE)] public static double DistanceSq(double4 a, double4 b) { return LengthSq(b - a); }
        [IN(LINE)] public static double4 Normalize(double4 a) { return 1d / Sqrt(Dot(a, a)) * a; }
        [IN(LINE)]
        public static double4 NormalizeSafe(double4 a, double4 defaultvalue = default)
        {
            var lenSq = Dot(a, a);
            return lenSq >= DoubleMinNormal && IsFinite(lenSq) ? RSqrt(lenSq) * a : defaultvalue;
        }
        [IN(LINE)] public static bool IsNormalized(double4 a) { return Abs(LengthSq(a) - 1) < DoubleZeroTolerance; }
        #endregion

        #region Other
        [IN(LINE)] public static double4 Project(double4 a, double4 ontoB) { return (Dot(a, ontoB) / Dot(ontoB, ontoB)) * ontoB; }
        [IN(LINE)]
        public static double4 ProjectSafe(double4 a, double4 ontoB, double4 defaultValue = default)
        {
            var lenSq = Dot(ontoB, ontoB);
            if (lenSq == 0 || !IsFinite(lenSq)) return defaultValue;
            var proj = (Dot(a, ontoB) / lenSq) * ontoB;
            return All(IsFinite(proj)) ? proj : defaultValue;
        }
        [IN(LINE)] public static double4 Reflect(double4 v, double4 n) { return v - 2d * n * Dot(v, n); }

        [IN(LINE)] public static double4 Select(double4 falseValue, double4 trueValue, bool4 test) { return new double4(test.x ? trueValue.x : falseValue.x, test.y ? trueValue.y : falseValue.y, test.z ? trueValue.z : falseValue.z, test.w ? trueValue.w : falseValue.w); }
        [IN(LINE)] public static double4 Select(double4 falseValue, double4 trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static double4 Step(double4 threshold, double4 a) { return Select(0.0d, 1.0d, a >= threshold); }
        [IN(LINE)] public static int4 Step2Int(double4 threshold, double4 a) { return Select((int4)0, 1, a >= threshold); }

        [IN(LINE)] public static double4 Cos(double4 a) { return new double4(Cos(a.x), Cos(a.y), Cos(a.z), Cos(a.w)); }
        [IN(LINE)] public static double4 Cosh(double4 a) { return new double4(Cosh(a.x), Cosh(a.y), Cosh(a.z), Cosh(a.w)); }
        [IN(LINE)] public static double4 Acos(double4 a) { return new double4(Acos(a.x), Acos(a.y), Acos(a.z), Acos(a.w)); }
        [IN(LINE)] public static double4 Sin(double4 a) { return new double4(Sin(a.x), Sin(a.y), Sin(a.z), Sin(a.w)); }
        [IN(LINE)] public static double4 Sinh(double4 a) { return new double4(Sinh(a.x), Sinh(a.y), Sinh(a.z), Sinh(a.w)); }
        [IN(LINE)] public static double4 Asin(double4 a) { return new double4(Asin(a.x), Asin(a.y), Asin(a.z), Asin(a.w)); }

        [IN(LINE)] public static double4 Atan(double4 a) { return new double4(Atan(a.x), Atan(a.y), Atan(a.z), Atan(a.w)); }
        [IN(LINE)] public static double4 Atan2(double4 a, double4 b) { return new double4(Atan2(a.x, b.x), Atan2(a.y, b.y), Atan2(a.z, b.z), Atan2(a.w, b.w)); }

        [IN(LINE)] public static double Dot(double4 a, double4 b) { return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w; }
        [IN(LINE)] public static double4 Sq(double4 a) { return a * a; }
        [IN(LINE)] public static double4 Sqrt(double4 a) { return new double4(Sqrt(a.x), Sqrt(a.y), Sqrt(a.z), Sqrt(a.w)); }
        [IN(LINE)] public static double4 RSqrt(double4 a) { return 1f / Sqrt(a); }
        [IN(LINE)] public static double4 Pow(double4 a, double4 b) { return new double4(Pow(a.x, b.x), Pow(a.y, b.y), Pow(a.z, b.z), Pow(a.w, b.w)); }
        [IN(LINE)] public static double4 Exp(double4 pow) { return new double4(Exp(pow.x), Exp(pow.y), Exp(pow.z), Exp(pow.w)); }
        [IN(LINE)] public static double4 Exp2(double4 pow) { return new double4(Exp2(pow.x), Exp2(pow.y), Exp2(pow.z), Exp2(pow.w)); }
        [IN(LINE)] public static double4 Exp10(double4 pow) { return new double4(Exp10(pow.x), Exp10(pow.y), Exp10(pow.z), Exp10(pow.w)); }
        [IN(LINE)] public static double4 Log(double4 f, double4 p) { return new double4(Log(f.x, p.x), Log(f.y, p.y), Log(f.z, p.z), Log(f.w, p.w)); }
        [IN(LINE)] public static double4 Log(double4 f) { return new double4(Log(f.x), Log(f.y), Log(f.z), Log(f.w)); }
        [IN(LINE)] public static double4 Log2(double4 f) { return new double4(Log2(f.x), Log2(f.y), Log2(f.z), Log2(f.w)); }
        [IN(LINE)] public static double4 Log10(double4 f) { return new double4(Log10(f.x), Log10(f.y), Log10(f.z), Log10(f.w)); }

        [IN(LINE)] public static double4 Tan(double4 a) { return new double4(Tan(a.x), Tan(a.y), Tan(a.z), Tan(a.w)); }
        [IN(LINE)] public static double4 Tanh(double4 a) { return new double4(Tanh(a.x), Tanh(a.y), Tanh(a.z), Tanh(a.w)); }

        [IN(LINE)] public static double4 Truncate(double4 a) { return new double4(Truncate(a.x), Truncate(a.y), Truncate(a.z), Truncate(a.w)); }

        [IN(LINE)] public static bool4 Contains(double4 rangePos, double4 rangeSize, double4 pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool4 Contains(double4 rangePos, double4 rangeSize, double4 pos, double4 size) { return new bool4(Contains(rangePos.x, rangeSize.x, pos.x, size.x), Contains(rangePos.y, rangeSize.y, pos.y, size.y), Contains(rangePos.z, rangeSize.z, pos.z, size.z), Contains(rangePos.w, rangeSize.w, pos.w, size.w)); }
        [IN(LINE)] public static bool4 Overlaps(double4 rangePos, double4 rangeSize, double4 pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool4 Overlaps(double4 rangePos, double4 rangeSize, double4 pos, double4 size) { return new bool4(Overlaps(rangePos.x, rangeSize.x, pos.x, size.x), Overlaps(rangePos.y, rangeSize.y, pos.y, size.y), Overlaps(rangePos.z, rangeSize.z, pos.z, size.z), Overlaps(rangePos.w, rangeSize.w, pos.w, size.w)); }
        #endregion


        #region Hash
        [IN(LINE)]
        public static uint UHash(double4 v) => unchecked((uint)Hash(v));
        [IN(LINE)]
        public static int Hash(double4 v)
        {
            return Hash<double4>(v);
        }
        #endregion
    }
}
#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct int2
    {
        #region Length/Normalized
        public float Length { [IN(LINE)] get { return DM.Length(this); } }
        public int LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public float2 Normalized { [IN(LINE)] get { return DM.Normalize(this); } }
        #endregion
    }
    public static partial class DM // int2
    {
        #region Abs/Sign
        [IN(LINE)] public static int2 Abs(int2 a) { return new int2(Abs(a.x), Abs(a.y)); }
        [IN(LINE)] public static int2 Sign(int2 a) { return new int2(Sign(a.x), Sign(a.y)); }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)] public static int2 Clamp(int2 a, int2 min, int2 max) { return Max(min, Min(max, a)); }

        [IN(LINE)] public static int2 Repeat(int2 a, int2 length) { return new int2(Repeat(a.x, length.x), Repeat(a.y, length.y)); }
        [IN(LINE)] public static int2 Repeat(int2 a, int2 min, int2 max) { return new int2(Repeat(a.x, min.x, max.x), Repeat(a.y, min.y, max.y)); }

        [IN(LINE)] public static int2 PingPong(int2 a, int2 length) { return new int2(PingPong(a.x, length.x), PingPong(a.y, length.y)); }
        [IN(LINE)] public static int2 PingPong(int2 a, int2 min, int2 max) { return new int2(PingPong(a.x, min.x, max.x), PingPong(a.y, min.y, max.y)); }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(int2 a) { return a.x != default && a.y != default; }
        [IN(LINE)] public static bool Any(int2 a) { return a.x != default || a.y != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static int2 Max(int2 a, int2 b) { return new int2(Max(a.x, b.x), Max(a.y, b.y)); }
        [IN(LINE)] public static int2 AbsMax(int2 a, int2 b) { return new int2(AbsMax(a.x, b.x), AbsMax(a.y, b.y)); }
        [IN(LINE)] public static int2 Min(int2 a, int2 b) { return new int2(Min(a.x, b.x), Min(a.y, b.y)); }
        [IN(LINE)] public static int2 AbsMin(int2 a, int2 b) { return new int2(AbsMin(a.x, b.x), AbsMin(a.y, b.y)); }
        [IN(LINE)] public static int CMax(int2 a) { return CMax(a.x, a.y); }
        [IN(LINE)] public static int CAbsMax(int2 a) { return CAbsMax(a.x, a.y); }
        [IN(LINE)] public static int CMin(int2 a) { return CMin(a.x, a.y); }
        [IN(LINE)] public static int CAbsMin(int2 a) { return CAbsMin(a.x, a.y); }
        [IN(LINE)] public static int CSum(int2 a) { return a.x + a.y; }
        #endregion

        #region Pow2
        [IN(LINE)] public static int2 CeilPow2(int2 value) { return new int2(CeilPow2(value.x), CeilPow2(value.y)); }
        [IN(LINE)] public static int2 FloorPow2(int2 value) { return new int2(FloorPow2(value.x), FloorPow2(value.y)); }
        [IN(LINE)] public static int2 RoundPow2(int2 value) { return new int2(RoundPow2(value.x), RoundPow2(value.y)); }
        [IN(LINE)] public static bool2 IsPow2(int2 value) { return new bool2(IsPow2(value.x), IsPow2(value.y)); }
        #endregion

        #region Length/Normalize/Distance
        //Length - float
        //Distance - float
        [IN(LINE)] public static int LengthSq(int2 a) { return Dot(a, a); }
        [IN(LINE)] public static int2 DistanceSq(int2 a, int2 b) { return Sq(b - a); }
        #endregion

        #region Other
        //Sqrt - float
        [IN(LINE)] public static int Dot(int2 a, int2 b) { return a.x * b.x + a.y * b.y; }
        [IN(LINE)] public static int2 Sq(int2 a) { return a * a; }
        [IN(LINE)] public static int2 Pow(int2 a, int2 b) { return new int2(Pow(a.x, b.x), Pow(a.y, b.y)); }
        [IN(LINE)] public static int2 Select(int2 falseValue, int2 trueValue, bool2 test) { return new int2(test.x ? trueValue.x : falseValue.x, test.y ? trueValue.y : falseValue.y); }
        [IN(LINE)] public static int2 Select(int2 falseValue, int2 trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static bool2 Contains(int2 rangePos, int2 rangeSize, int2 pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool2 Contains(int2 rangePos, int2 rangeSize, int2 pos, int2 size) { return new bool2(Contains(rangePos.x, rangeSize.x, pos.x, size.x), Contains(rangePos.y, rangeSize.y, pos.y, size.y)); }
        [IN(LINE)] public static bool2 Overlaps(int2 rangePos, int2 rangeSize, int2 pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool2 Overlaps(int2 rangePos, int2 rangeSize, int2 pos, int2 size) { return new bool2(Overlaps(rangePos.x, rangeSize.x, pos.x, size.x), Overlaps(rangePos.y, rangeSize.y, pos.y, size.y)); }
        #endregion


        #region Hash
        [IN(LINE)] public static uint UHash(int2 v) { return UHash<int2>(v); }
        [IN(LINE)] public static int Hash(int2 v) { return unchecked((int)UHash(v)); }
        #endregion
    }

    public static partial class DMBits // int2
    {
        #region Rnd
        [IN(LINE)] public static int2 NextXorShiftState(int2 a) { unchecked { return new int2(NextXorShiftState(a.x), NextXorShiftState(a.y)); } }
        #endregion

        #region Other
        [IN(LINE)] public static int2 Count(int2 a) { unchecked { return new int2(Count(a.x), Count(a.y)); } }
        [IN(LINE)] public static int2 Reverse(int2 a) { unchecked { return new int2(Reverse(a.x), Reverse(a.y)); } }
        #endregion
    }
}
#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct int3
    {
        #region Length/Normalized
        public float Length { [IN(LINE)] get { return DM.Length(this); } }
        public int LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public float3 Normalized { [IN(LINE)] get { return DM.Normalize(this); } }
        #endregion
    }
    public static partial class DM // int3
    {
        #region Abs/Sign
        [IN(LINE)] public static int3 Abs(int3 a) { return new int3(Abs(a.x), Abs(a.y), Abs(a.z)); }
        [IN(LINE)] public static int3 Sign(int3 a) { return new int3(Sign(a.x), Sign(a.y), Sign(a.z)); }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)] public static int3 Clamp(int3 a, int3 min, int3 max) { return Max(min, Min(max, a)); }

        [IN(LINE)] public static int3 Repeat(int3 a, int3 length) { return new int3(Repeat(a.x, length.x), Repeat(a.y, length.y), Repeat(a.z, length.z)); }
        [IN(LINE)] public static int3 Repeat(int3 a, int3 min, int3 max) { return new int3(Repeat(a.x, min.x, max.x), Repeat(a.y, min.y, max.y), Repeat(a.z, min.z, max.z)); }

        [IN(LINE)] public static int3 PingPong(int3 a, int3 length) { return new int3(PingPong(a.x, length.x), PingPong(a.y, length.y), PingPong(a.z, length.z)); }
        [IN(LINE)] public static int3 PingPong(int3 a, int3 min, int3 max) { return new int3(PingPong(a.x, min.x, max.x), PingPong(a.y, min.y, max.y), PingPong(a.z, min.z, max.z)); }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(int3 a) { return a.x != default && a.y != default && a.z != default; }
        [IN(LINE)] public static bool Any(int3 a) { return a.x != default || a.y != default || a.z != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static int3 Max(int3 a, int3 b) { return new int3(Max(a.x, b.x), Max(a.y, b.y), Max(a.z, b.z)); }
        [IN(LINE)] public static int3 AbsMax(int3 a, int3 b) { return new int3(AbsMax(a.x, b.x), AbsMax(a.y, b.y), AbsMax(a.z, b.z)); }
        [IN(LINE)] public static int3 Min(int3 a, int3 b) { return new int3(Min(a.x, b.x), Min(a.y, b.y), Min(a.z, b.z)); }
        [IN(LINE)] public static int3 AbsMin(int3 a, int3 b) { return new int3(AbsMin(a.x, b.x), AbsMin(a.y, b.y), AbsMin(a.z, b.z)); }
        [IN(LINE)] public static int CMax(int3 a) { return CMax(a.x, a.y, a.z); }
        [IN(LINE)] public static int CAbsMax(int3 a) { return CAbsMax(a.x, a.y, a.z); }
        [IN(LINE)] public static int CMin(int3 a) { return CMin(a.x, a.y, a.z); }
        [IN(LINE)] public static int CAbsMin(int3 a) { return CAbsMin(a.x, a.y, a.z); }
        [IN(LINE)] public static int CSum(int3 a) { return a.x + a.y + a.z; }
        #endregion

        #region Pow2
        [IN(LINE)] public static int3 CeilPow2(int3 value) { return new int3(CeilPow2(value.x), CeilPow2(value.y), CeilPow2(value.z)); }
        [IN(LINE)] public static int3 FloorPow2(int3 value) { return new int3(FloorPow2(value.x), FloorPow2(value.y), FloorPow2(value.z)); }
        [IN(LINE)] public static int3 RoundPow2(int3 value) { return new int3(RoundPow2(value.x), RoundPow2(value.y), RoundPow2(value.z)); }
        [IN(LINE)] public static bool3 IsPow2(int3 value) { return new bool3(IsPow2(value.x), IsPow2(value.y), IsPow2(value.z)); }
        #endregion

        #region Length/Normalize/Distance
        //Length - float
        //Distance - float
        [IN(LINE)] public static int LengthSq(int3 a) { return Dot(a, a); }
        [IN(LINE)] public static int3 DistanceSq(int3 a, int3 b) { return Sq(b - a); }
        #endregion

        #region Other
        //Sqrt - float
        [IN(LINE)] public static int Dot(int3 a, int3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
        [IN(LINE)] public static int3 Sq(int3 a) { return a * a; }
        [IN(LINE)] public static int3 Pow(int3 a, int3 b) { return new int3(Pow(a.x, b.x), Pow(a.y, b.y), Pow(a.z, b.z)); }
        [IN(LINE)] public static int3 Select(int3 falseValue, int3 trueValue, bool3 test) { return new int3(test.x ? trueValue.x : falseValue.x, test.y ? trueValue.y : falseValue.y, test.z ? trueValue.z : falseValue.z); }
        [IN(LINE)] public static int3 Select(int3 falseValue, int3 trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static bool3 Contains(int3 rangePos, int3 rangeSize, int3 pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool3 Contains(int3 rangePos, int3 rangeSize, int3 pos, int3 size) { return new bool3(Contains(rangePos.x, rangeSize.x, pos.x, size.x), Contains(rangePos.y, rangeSize.y, pos.y, size.y), Contains(rangePos.z, rangeSize.z, pos.z, size.z)); }
        [IN(LINE)] public static bool3 Overlaps(int3 rangePos, int3 rangeSize, int3 pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool3 Overlaps(int3 rangePos, int3 rangeSize, int3 pos, int3 size) { return new bool3(Overlaps(rangePos.x, rangeSize.x, pos.x, size.x), Overlaps(rangePos.y, rangeSize.y, pos.y, size.y), Overlaps(rangePos.z, rangeSize.z, pos.z, size.z)); }
        #endregion


        #region Hash
        [IN(LINE)] public static uint UHash(int3 v) { return UHash<int3>(v); }
        [IN(LINE)] public static int Hash(int3 v) { return unchecked((int)UHash(v)); }
        #endregion

        #region Specific
        [IN(LINE)] public static int3 Cross(int3 a, int3 b) { return (a * b.yzx - a.yzx * b).yzx; }
        #endregion
    }

    public static partial class DMBits // int3
    {
        #region Rnd
        [IN(LINE)] public static int3 NextXorShiftState(int3 a) { unchecked { return new int3(NextXorShiftState(a.x), NextXorShiftState(a.y), NextXorShiftState(a.z)); } }
        #endregion

        #region Other
        [IN(LINE)] public static int3 Count(int3 a) { unchecked { return new int3(Count(a.x), Count(a.y), Count(a.z)); } }
        [IN(LINE)] public static int3 Reverse(int3 a) { unchecked { return new int3(Reverse(a.x), Reverse(a.y), Reverse(a.z)); } }
        #endregion
    }
}
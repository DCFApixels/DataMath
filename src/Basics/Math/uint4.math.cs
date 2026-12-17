#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct uint4
    {
        #region Length/Normalized
        public float Length { [IN(LINE)] get { return DM.Length(this); } }
        public uint LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public float4 Normalized { [IN(LINE)] get { return DM.Normalize(this); } }
        #endregion
    }
    public static partial class DM // uint4
    {
        #region Abs/Sign
        [IN(LINE)] public static uint4 Abs(uint4 a) { return a; }
        [IN(LINE)] public static uint4 Sign(uint4 a) { return new uint4(Sign(a.x), Sign(a.y), Sign(a.z), Sign(a.w)); }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)] public static uint4 Clamp(uint4 a, uint4 min, uint4 max) { return Max(min, Min(max, a)); }

        [IN(LINE)] public static uint4 Repeat(uint4 a, uint4 length) { return new uint4(Repeat(a.x, length.x), Repeat(a.y, length.y), Repeat(a.z, length.z), Repeat(a.w, length.w)); }
        [IN(LINE)] public static uint4 Repeat(uint4 a, uint4 min, uint4 max) { return new uint4(Repeat(a.x, min.x, max.x), Repeat(a.y, min.y, max.y), Repeat(a.z, min.z, max.z), Repeat(a.w, min.w, max.w)); }

        [IN(LINE)] public static uint4 PingPong(uint4 a, uint4 length) { return new uint4(PingPong(a.x, length.x), PingPong(a.y, length.y), PingPong(a.z, length.z), PingPong(a.w, length.w)); }
        [IN(LINE)] public static uint4 PingPong(uint4 a, uint4 min, uint4 max) { return new uint4(PingPong(a.x, min.x, max.x), PingPong(a.y, min.y, max.y), PingPong(a.z, min.z, max.z), PingPong(a.w, min.w, max.w)); }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(uint4 a) { return a.x != default && a.y != default && a.z != default && a.w != default; }
        [IN(LINE)] public static bool Any(uint4 a) { return a.x != default || a.y != default || a.z != default || a.w != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static uint4 Max(uint4 a, uint4 b) { return new uint4(Max(a.x, b.x), Max(a.y, b.y), Max(a.z, b.z), Max(a.w, b.w)); }
        [IN(LINE)] public static uint4 AbsMax(uint4 a, uint4 b) { return new uint4(AbsMax(a.x, b.x), AbsMax(a.y, b.y), AbsMax(a.z, b.z), AbsMax(a.w, b.w)); }
        [IN(LINE)] public static uint4 Min(uint4 a, uint4 b) { return new uint4(Min(a.x, b.x), Min(a.y, b.y), Min(a.z, b.z), Min(a.w, b.w)); }
        [IN(LINE)] public static uint4 AbsMin(uint4 a, uint4 b) { return new uint4(AbsMin(a.x, b.x), AbsMin(a.y, b.y), AbsMin(a.z, b.z), AbsMin(a.w, b.w)); }
        [IN(LINE)] public static uint CMax(uint4 a) { return CMax(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static uint CAbsMax(uint4 a) { return CAbsMax(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static uint CMin(uint4 a) { return CMin(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static uint CAbsMin(uint4 a) { return CAbsMin(a.x, a.y, a.z, a.w); }
        [IN(LINE)] public static uint CSum(uint4 a) { return (a.x + a.y) + (a.z + a.w); }
        #endregion

        #region Pow2
        [IN(LINE)] public static uint4 CeilPow2(uint4 value) { return new uint4(CeilPow2(value.x), CeilPow2(value.y), CeilPow2(value.z), CeilPow2(value.w)); }
        [IN(LINE)] public static uint4 FloorPow2(uint4 value) { return new uint4(FloorPow2(value.x), FloorPow2(value.y), FloorPow2(value.z), FloorPow2(value.w)); }
        [IN(LINE)] public static uint4 RoundPow2(uint4 value) { return new uint4(RoundPow2(value.x), RoundPow2(value.y), RoundPow2(value.z), RoundPow2(value.w)); }
        [IN(LINE)] public static bool4 IsPow2(uint4 value) { return new bool4(IsPow2(value.x), IsPow2(value.y), IsPow2(value.z), IsPow2(value.w)); }
        #endregion

        #region Length/Normalize/Distance
        //Length - float
        //Distance - float
        [IN(LINE)] public static uint LengthSq(uint4 a) { return Dot(a, a); }
        [IN(LINE)] public static uint4 DistanceSq(uint4 a, uint4 b) { return Sq(b - a); }
        #endregion

        #region Other
        //Sqrt - float
        [IN(LINE)] public static uint Dot(uint4 a, uint4 b) { return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w; }
        [IN(LINE)] public static uint4 Sq(uint4 a) { return a * a; }
        [IN(LINE)] public static uint4 Pow(uint4 a, uint4 b) { return new uint4(Pow(a.x, b.x), Pow(a.y, b.y), Pow(a.z, b.z), Pow(a.w, b.w)); }
        [IN(LINE)] public static uint4 Select(uint4 falseValue, uint4 trueValue, bool4 test) { return new uint4(test.x ? trueValue.x : falseValue.x, test.y ? trueValue.y : falseValue.y, test.z ? trueValue.z : falseValue.z, test.w ? trueValue.w : falseValue.w); }
        [IN(LINE)] public static uint4 Select(uint4 falseValue, uint4 trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static bool4 Contains(uint4 rangePos, uint4 rangeSize, uint4 pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool4 Contains(uint4 rangePos, uint4 rangeSize, uint4 pos, uint4 size) { return new bool4(Contains(rangePos.x, rangeSize.x, pos.x, size.x), Contains(rangePos.y, rangeSize.y, pos.y, size.y), Contains(rangePos.z, rangeSize.z, pos.z, size.z), Contains(rangePos.w, rangeSize.w, pos.w, size.w)); }
        [IN(LINE)] public static bool4 Overlaps(uint4 rangePos, uint4 rangeSize, uint4 pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool4 Overlaps(uint4 rangePos, uint4 rangeSize, uint4 pos, uint4 size) { return new bool4(Overlaps(rangePos.x, rangeSize.x, pos.x, size.x), Overlaps(rangePos.y, rangeSize.y, pos.y, size.y), Overlaps(rangePos.z, rangeSize.z, pos.z, size.z), Overlaps(rangePos.w, rangeSize.w, pos.w, size.w)); }
        #endregion


        #region Hash
        [IN(LINE)] public static uint UHash(uint4 v) { return UHash<uint4>(v); }
        [IN(LINE)] public static int Hash(uint4 v) { return unchecked((int)UHash(v)); }
        #endregion
    }

    public static partial class DMBits // uint4
    {
        #region Rnd
        [IN(LINE)] public static uint4 NextXorShiftState(uint4 a) { unchecked { return new uint4(NextXorShiftState(a.x), NextXorShiftState(a.y), NextXorShiftState(a.z), NextXorShiftState(a.w)); } }
        #endregion

        #region Other
        [IN(LINE)] public static int4 Count(uint4 a) { unchecked { return new int4(Count(a.x), Count(a.y), Count(a.z), Count(a.w)); } }
        [IN(LINE)] public static uint4 Reverse(uint4 a) { unchecked { return new uint4(Reverse(a.x), Reverse(a.y), Reverse(a.z), Reverse(a.w)); } }
        #endregion
    }
}
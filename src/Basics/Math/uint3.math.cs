#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct uint3
    {
        #region Length/Normalized
        public float Length { [IN(LINE)] get { return DM.Length(this); } }
        public uint LengthSq { [IN(LINE)] get { return DM.LengthSq(this); } }
        public float3 Normalized { [IN(LINE)] get { return DM.Normalize(this); } }
        #endregion
    }
    public static partial class DM // uint3
    {
        #region Abs/Sign
        [IN(LINE)] public static uint3 Abs(uint3 a) { return a; }
        [IN(LINE)] public static uint3 Sign(uint3 a) { return new uint3(Sign(a.x), Sign(a.y), Sign(a.z)); }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)] public static uint3 Clamp(uint3 a, uint3 min, uint3 max) { return Max(min, Min(max, a)); }

        [IN(LINE)] public static uint3 Repeat(uint3 a, uint3 length) { return new uint3(Repeat(a.x, length.x), Repeat(a.y, length.y), Repeat(a.z, length.z)); }
        [IN(LINE)] public static uint3 Repeat(uint3 a, uint3 min, uint3 max) { return new uint3(Repeat(a.x, min.x, max.x), Repeat(a.y, min.y, max.y), Repeat(a.z, min.z, max.z)); }

        [IN(LINE)] public static uint3 PingPong(uint3 a, uint3 length) { return new uint3(PingPong(a.x, length.x), PingPong(a.y, length.y), PingPong(a.z, length.z)); }
        [IN(LINE)] public static uint3 PingPong(uint3 a, uint3 min, uint3 max) { return new uint3(PingPong(a.x, min.x, max.x), PingPong(a.y, min.y, max.y), PingPong(a.z, min.z, max.z)); }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(uint3 a) { return a.x != default && a.y != default && a.z != default; }
        [IN(LINE)] public static bool Any(uint3 a) { return a.x != default || a.y != default || a.z != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static uint3 Max(uint3 a, uint3 b) { return new uint3(Max(a.x, b.x), Max(a.y, b.y), Max(a.z, b.z)); }
        [IN(LINE)] public static uint3 AbsMax(uint3 a, uint3 b) { return new uint3(AbsMax(a.x, b.x), AbsMax(a.y, b.y), AbsMax(a.z, b.z)); }
        [IN(LINE)] public static uint3 Min(uint3 a, uint3 b) { return new uint3(Min(a.x, b.x), Min(a.y, b.y), Min(a.z, b.z)); }
        [IN(LINE)] public static uint3 AbsMin(uint3 a, uint3 b) { return new uint3(AbsMin(a.x, b.x), AbsMin(a.y, b.y), AbsMin(a.z, b.z)); }
        [IN(LINE)] public static uint CMax(uint3 a) { return CMax(a.x, a.y, a.z); }
        [IN(LINE)] public static uint CAbsMax(uint3 a) { return CAbsMax(a.x, a.y, a.z); }
        [IN(LINE)] public static uint CMin(uint3 a) { return CMin(a.x, a.y, a.z); }
        [IN(LINE)] public static uint CAbsMin(uint3 a) { return CAbsMin(a.x, a.y, a.z); }
        [IN(LINE)] public static uint CSum(uint3 a) { return a.x + a.y + a.z; }
        #endregion

        #region Pow2
        [IN(LINE)] public static uint3 CeilPow2(uint3 value) { return new uint3(CeilPow2(value.x), CeilPow2(value.y), CeilPow2(value.z)); }
        [IN(LINE)] public static uint3 FloorPow2(uint3 value) { return new uint3(FloorPow2(value.x), FloorPow2(value.y), FloorPow2(value.z)); }
        [IN(LINE)] public static uint3 RoundPow2(uint3 value) { return new uint3(RoundPow2(value.x), RoundPow2(value.y), RoundPow2(value.z)); }
        [IN(LINE)] public static bool3 IsPow2(uint3 value) { return new bool3(IsPow2(value.x), IsPow2(value.y), IsPow2(value.z)); }
        #endregion

        #region Length/Normalize/Distance
        //Length - float
        //Distance - float
        [IN(LINE)] public static uint LengthSq(uint3 a) { return Dot(a, a); }
        [IN(LINE)] public static uint3 DistanceSq(uint3 a, uint3 b) { return Sq(b - a); }
        #endregion

        #region Other
        //Sqrt - float
        [IN(LINE)] public static uint Dot(uint3 a, uint3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; }
        [IN(LINE)] public static uint3 Sq(uint3 a) { return a * a; }
        [IN(LINE)] public static uint3 Pow(uint3 a, uint3 b) { return new uint3(Pow(a.x, b.x), Pow(a.y, b.y), Pow(a.z, b.z)); }
        [IN(LINE)] public static uint3 Select(uint3 falseValue, uint3 trueValue, bool3 test) { return new uint3(test.x ? trueValue.x : falseValue.x, test.y ? trueValue.y : falseValue.y, test.z ? trueValue.z : falseValue.z); }
        [IN(LINE)] public static uint3 Select(uint3 falseValue, uint3 trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static bool3 Contains(uint3 rangePos, uint3 rangeSize, uint3 pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool3 Contains(uint3 rangePos, uint3 rangeSize, uint3 pos, uint3 size) { return new bool3(Contains(rangePos.x, rangeSize.x, pos.x, size.x), Contains(rangePos.y, rangeSize.y, pos.y, size.y), Contains(rangePos.z, rangeSize.z, pos.z, size.z)); }
        [IN(LINE)] public static bool3 Overlaps(uint3 rangePos, uint3 rangeSize, uint3 pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool3 Overlaps(uint3 rangePos, uint3 rangeSize, uint3 pos, uint3 size) { return new bool3(Overlaps(rangePos.x, rangeSize.x, pos.x, size.x), Overlaps(rangePos.y, rangeSize.y, pos.y, size.y), Overlaps(rangePos.z, rangeSize.z, pos.z, size.z)); }
        #endregion


        #region Hash
        [IN(LINE)] public static uint UHash(uint3 v) { return UHash<uint3>(v); }
        [IN(LINE)] public static int Hash(uint3 v) { return unchecked((int)UHash(v)); }
        #endregion

        #region Specific
        [IN(LINE)] public static uint3 Cross(uint3 a, uint3 b) { return (a * b.yzx - a.yzx * b).yzx; }
        #endregion
    }

    public static partial class DMBits // uint3
    {
        #region Rnd
        [IN(LINE)] public static uint3 NextXorShiftState(uint3 a) { unchecked { return new uint3(NextXorShiftState(a.x), NextXorShiftState(a.y), NextXorShiftState(a.z)); } }
        #endregion

        #region Other
        [IN(LINE)] public static int3 Count(uint3 a) { unchecked { return new int3(Count(a.x), Count(a.y), Count(a.z)); } }
        [IN(LINE)] public static uint3 Reverse(uint3 a) { unchecked { return new uint3(Reverse(a.x), Reverse(a.y), Reverse(a.z)); } }
        #endregion
    }
}
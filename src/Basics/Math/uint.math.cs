#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using DCFApixels.DataMath.Internal;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public static partial class DM // uint self
    {

    }
    public static partial class DM // uint
    {
        #region Abs/Sign
        [IN(LINE)] public static uint Abs(uint a) { return a; }
        [IN(LINE)] public static uint Sign(uint a) { return a > 0u ? 1u : 0u; }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)]
        public static uint Clamp(uint a, uint min, uint max)
        {
            if (a < min) { return min; }
            if (a > max) { return max; }
            return a;
        }

        [IN(LINE)] public static uint Repeat(uint a, uint length) { return length == 0 ? 0 : a % length; }
        [IN(LINE)] public static uint Repeat(uint a, uint min, uint max)
        {
            if (max <= min) return min;
            uint width = max - min;
            if (a >= min) return min + (a - min) % width;
            uint remainder = (min - a) % width;
            return remainder == 0 ? min : max - remainder;
        }

        [IN(LINE)] public static uint PingPong(uint a, uint length)
        {
            if (length == 0) return 0;
            uint offset = a % length;
            return ((a / length) & 1) == 0 ? offset : length - offset;
        }
        [IN(LINE)] public static uint PingPong(uint a, uint min, uint max)
        {
            if (max <= min) return min;
            return min + PingPong(a >= min ? a - min : min - a, max - min);
        }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(uint a) { return a != default; }
        [IN(LINE)] public static bool Any(uint a) { return a != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static uint Max(uint a, uint b) { return a > b ? a : b; }
        [IN(LINE)] public static uint AbsMax(uint a, uint b) { return a > b ? a : b; }
        [IN(LINE)] public static uint Min(uint a, uint b) { return a < b ? a : b; }
        [IN(LINE)] public static uint AbsMin(uint a, uint b) { return a < b ? a : b; }
        [IN(LINE)] public static uint CMax(uint a) { return a; }
        [IN(LINE)] public static uint CAbsMax(uint a) { return a; }
        [IN(LINE)] public static uint CMin(uint a) { return a; }
        [IN(LINE)] public static uint CAbsMin(uint a) { return a; }
        [IN(LINE)] public static uint CSum(uint a) { return a; }
        #endregion

        #region Pow2
        [IN(LINE)]
        public static uint CeilPow2(uint value)
        {
            if (value <= 1) return value;
            return FloorPow2(value - 1) << 1;
        }
        [IN(LINE)]
        public static uint FloorPow2(uint value)
        {
            value |= value >> 16;
            value |= value >> 8;
            value |= value >> 4;
            value |= value >> 2;
            value |= value >> 1;
            return value - (value >> 1);
        }
        [IN(LINE)]
        public static uint RoundPow2(uint value)
        {
            uint floor = FloorPow2(value);
            uint ceil = floor << 1;
            return ceil == 0 || value - floor < ceil - value ? floor : ceil;
        }
        [IN(LINE)] public static bool IsPow2(uint value) { return value > 0 && (value & (value - 1)) == 0; }
        #endregion

        #region Length/Normalize/Distance
        //Length - float
        //Distance - float
        [IN(LINE)] public static uint LengthSq(uint a) { return Sq(a); }
        [IN(LINE)] public static uint DistanceSq(uint a, uint b) { return Sq(b - a); }
        #endregion

        #region Other
        //Sqrt - float
        [IN(LINE)] public static uint Dot(uint a, uint b) { return a * b; }
        [IN(LINE)] public static uint Sq(uint a) { return a * a; }
        [IN(LINE)] public static uint Pow(uint a, uint b) { return InternalMath.Pow(a, b); }
        [IN(LINE)] public static uint Select(uint falseValue, uint trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static bool Contains<T>(T[] array, uint index) { return index < array.Length; }
        [IN(LINE)] public static bool Contains(uint rangePos, uint rangeSize, uint pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool Contains(uint rangePos, uint rangeSize, uint pos, uint size) { return size <= rangeSize && pos >= rangePos && pos - rangePos <= rangeSize - size; }
        [IN(LINE)] public static bool Overlaps(uint rangePos, uint rangeSize, uint pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool Overlaps(uint rangePos, uint rangeSize, uint pos, uint size)
        {
            if (size == 0 || rangeSize == 0) return false;
            return pos >= rangePos ? pos - rangePos < rangeSize : rangePos - pos < size;
        }
        #endregion


        #region Hash
        [IN(LINE)] public static uint UHash(uint v) { return v; }
        [IN(LINE)] public static int Hash(uint v) { return unchecked((int)v); }
        #endregion

        #region Component iteration operations
        [IN(LINE)] public static uint CMax(uint a, uint b) { return Max(a, b); }
        [IN(LINE)] public static uint CMax(uint a, uint b, uint c) { return Max(Max(a, b), c); }
        [IN(LINE)] public static uint CMax(uint a, uint b, uint c, uint d) { return Max(Max(a, b), Max(c, d)); }
        [IN(LINE)] public static uint CMax(uint a, uint b, uint c, uint d, uint e) { return Max(CMax(a, b, c, d), e); }
        [IN(LINE)] public static uint CMax(uint a, uint b, uint c, uint d, uint e, uint f) { return Max(CMax(a, b, c, d), Max(e, f)); }
        [IN(LINE)] public static uint CMax(uint a, uint b, uint c, uint d, uint e, uint f, uint g) { return Max(CMax(a, b, c, d), CMax(e, f, g)); }
        [IN(LINE)] public static uint CMax(uint a, uint b, uint c, uint d, uint e, uint f, uint g, uint h) { return Max(CMax(a, b, c, d), CMax(e, f, g, h)); }

        [IN(LINE)] public static uint CAbsMax(uint a, uint b) { return AbsMax(a, b); }
        [IN(LINE)] public static uint CAbsMax(uint a, uint b, uint c) { return AbsMax(AbsMax(a, b), c); }
        [IN(LINE)] public static uint CAbsMax(uint a, uint b, uint c, uint d) { return AbsMax(AbsMax(a, b), AbsMax(c, d)); }
        [IN(LINE)] public static uint CAbsMax(uint a, uint b, uint c, uint d, uint e) { return AbsMax(CAbsMax(a, b, c, d), e); }
        [IN(LINE)] public static uint CAbsMax(uint a, uint b, uint c, uint d, uint e, uint f) { return AbsMax(CAbsMax(a, b, c, d), AbsMax(e, f)); }
        [IN(LINE)] public static uint CAbsMax(uint a, uint b, uint c, uint d, uint e, uint f, uint g) { return AbsMax(CAbsMax(a, b, c, d), CAbsMax(e, f, g)); }
        [IN(LINE)] public static uint CAbsMax(uint a, uint b, uint c, uint d, uint e, uint f, uint g, uint h) { return AbsMax(CAbsMax(a, b, c, d), CAbsMax(e, f, g, h)); }

        [IN(LINE)] public static uint CMin(uint a, uint b) { return Min(a, b); }
        [IN(LINE)] public static uint CMin(uint a, uint b, uint c) { return Min(Min(a, b), c); }
        [IN(LINE)] public static uint CMin(uint a, uint b, uint c, uint d) { return Min(Min(a, b), Min(c, d)); }
        [IN(LINE)] public static uint CMin(uint a, uint b, uint c, uint d, uint e) { return Min(CMin(a, b, c, d), e); }
        [IN(LINE)] public static uint CMin(uint a, uint b, uint c, uint d, uint e, uint f) { return Min(CMin(a, b, c, d), Min(e, f)); }
        [IN(LINE)] public static uint CMin(uint a, uint b, uint c, uint d, uint e, uint f, uint g) { return Min(CMin(a, b, c, d), CMin(e, f, g)); }
        [IN(LINE)] public static uint CMin(uint a, uint b, uint c, uint d, uint e, uint f, uint g, uint h) { return Min(CMin(a, b, c, d), CMin(e, f, g, h)); }

        [IN(LINE)] public static uint CAbsMin(uint a, uint b) { return AbsMin(a, b); }
        [IN(LINE)] public static uint CAbsMin(uint a, uint b, uint c) { return AbsMin(AbsMin(a, b), c); }
        [IN(LINE)] public static uint CAbsMin(uint a, uint b, uint c, uint d) { return AbsMin(AbsMin(a, b), AbsMin(c, d)); }
        [IN(LINE)] public static uint CAbsMin(uint a, uint b, uint c, uint d, uint e) { return AbsMin(CAbsMin(a, b, c, d), e); }
        [IN(LINE)] public static uint CAbsMin(uint a, uint b, uint c, uint d, uint e, uint f) { return AbsMin(CAbsMin(a, b, c, d), AbsMin(e, f)); }
        [IN(LINE)] public static uint CAbsMin(uint a, uint b, uint c, uint d, uint e, uint f, uint g) { return AbsMin(CAbsMin(a, b, c, d), CAbsMin(e, f, g)); }
        [IN(LINE)] public static uint CAbsMin(uint a, uint b, uint c, uint d, uint e, uint f, uint g, uint h) { return AbsMin(CAbsMin(a, b, c, d), CAbsMin(e, f, g, h)); }


        [IN(LINE)]
        public static uint CMax<T>(T a, uint _ = default) where T : IVectorN<uint>
        {
            switch (a.Count)
            {
                case 0: Throw.ZeroLengthArgument(nameof(a)); break;
                case 1: return a[0];
                case 2: return CMax(a[0], a[1]);
                case 3: return CMax(a[0], a[1], a[2]);
                case 4: return CMax(a[0], a[1], a[2], a[3]);
                default:
                    var result = a[0];
                    for (int i = 1; i < a.Count; i++)
                    {
                        result = CMax(result, a[i]);
                    }
                    return result;
            }
            return default;
        }
        [IN(LINE)]
        public static uint CAbsMax<T>(T a, uint _ = default) where T : IVectorN<uint>
        {
            switch (a.Count)
            {
                case 0: Throw.ZeroLengthArgument(nameof(a)); break;
                case 1: return a[0];
                case 2: return CAbsMax(a[0], a[1]);
                case 3: return CAbsMax(a[0], a[1], a[2]);
                case 4: return CAbsMax(a[0], a[1], a[2], a[3]);
                default:
                    var result = a[0];
                    for (int i = 1; i < a.Count; i++)
                    {
                        result = CAbsMax(result, a[i]);
                    }
                    return result;
            }
            return default;
        }
        [IN(LINE)]
        public static uint CMin<T>(T a, uint _ = default) where T : IVectorN<uint>
        {
            switch (a.Count)
            {
                case 0: Throw.ZeroLengthArgument(nameof(a)); break;
                case 1: return a[0];
                case 2: return CMin(a[0], a[1]);
                case 3: return CMin(a[0], a[1], a[2]);
                case 4: return CMin(a[0], a[1], a[2], a[3]);
                default:
                    var result = a[0];
                    for (int i = 1; i < a.Count; i++)
                    {
                        result = CMin(result, a[i]);
                    }
                    return result;
            }
            return default;
        }
        [IN(LINE)]
        public static uint CAbsMin<T>(T a, uint _ = default) where T : IVectorN<uint>
        {
            switch (a.Count)
            {
                case 0: Throw.ZeroLengthArgument(nameof(a)); break;
                case 1: return a[0];
                case 2: return CAbsMin(a[0], a[1]);
                case 3: return CAbsMin(a[0], a[1], a[2]);
                case 4: return CAbsMin(a[0], a[1], a[2], a[3]);
                default:
                    var result = a[0];
                    for (int i = 1; i < a.Count; i++)
                    {
                        result = CAbsMin(result, a[i]);
                    }
                    return result;
            }
            return default;
        }

        [IN(LINE)]
        public static uint Sum<T>(T a, uint _ = default) where T : IVectorN<uint>
        {
            switch (a.Count)
            {
                case 0: return 0;
                case 1: return a[0];
                case 2: return a[0] + a[1];
                case 3: return a[0] + a[1] + a[2];
                case 4: return a[0] + a[1] + a[2] + a[3];
                default:
                    var result = a[0] + a[1] + a[2] + a[3];
                    for (int i = 4; i < a.Count; i++)
                    {
                        result += a[i];
                    }
                    return result;
            }
        }
        [IN(LINE)]
        public static uint UHash<TVector>(TVector v, uint _ = default) where TVector : IVectorN<uint>
        {
            uint bits = 0;
            for (int i = 0; i < v.Count; i++)
            {
                bits = unchecked(bits * 16777619 ^ UHash(v[i]));
            }
            return bits;
        }
        [IN(LINE)] public static int Hash<TVector>(TVector v, uint _ = default) where TVector : IVectorN<uint> { return unchecked((int)UHash<TVector>(v)); }
        #endregion
    }

    public static partial class DMBits // uint
    {
        #region Rnd
        [IN(LINE)] public static uint NextXorShiftState(uint a) { unchecked { return InternalBits.NextXorShiftState(a); } }
        #endregion

        #region Other
        [IN(LINE)] public static int Count(uint a) { unchecked { return InternalBits.CountBits(a); } }
        [IN(LINE)] public static uint Reverse(uint a) { unchecked { return InternalBits.Reverse(a); } }
        #endregion
    }
}

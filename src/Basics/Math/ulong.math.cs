#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using DCFApixels.DataMath.Internal;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public static partial class DM // ulong self
    {

    }
    public static partial class DM // ulong
    {
        #region Abs/Sign
        [IN(LINE)] public static ulong Abs(ulong a) { return a; }
        [IN(LINE)] public static ulong Sign(ulong a) { return a > 0u ? 1u : 0u; }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)]
        public static ulong Clamp(ulong a, ulong min, ulong max)
        {
            if (a < min) { return min; }
            if (a > max) { return max; }
            return a;
        }

        [IN(LINE)] public static ulong Repeat(ulong a, ulong length) { return length == 0 ? 0 : a % length; }
        [IN(LINE)] public static ulong Repeat(ulong a, ulong min, ulong max)
        {
            if (max <= min) return min;
            ulong width = max - min;
            if (a >= min) return min + (a - min) % width;
            ulong remainder = (min - a) % width;
            return remainder == 0 ? min : max - remainder;
        }

        [IN(LINE)] public static ulong PingPong(ulong a, ulong length)
        {
            if (length == 0) return 0;
            ulong offset = a % length;
            return ((a / length) & 1) == 0 ? offset : length - offset;
        }
        [IN(LINE)] public static ulong PingPong(ulong a, ulong min, ulong max)
        {
            if (max <= min) return min;
            return min + PingPong(a >= min ? a - min : min - a, max - min);
        }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(ulong a) { return a != default; }
        [IN(LINE)] public static bool Any(ulong a) { return a != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static ulong Max(ulong a, ulong b) { return a > b ? a : b; }
        [IN(LINE)] public static ulong AbsMax(ulong a, ulong b) { return a > b ? a : b; }
        [IN(LINE)] public static ulong Min(ulong a, ulong b) { return a < b ? a : b; }
        [IN(LINE)] public static ulong AbsMin(ulong a, ulong b) { return a < b ? a : b; }
        [IN(LINE)] public static ulong CMax(ulong a) { return a; }
        [IN(LINE)] public static ulong CAbsMax(ulong a) { return a; }
        [IN(LINE)] public static ulong CMin(ulong a) { return a; }
        [IN(LINE)] public static ulong CAbsMin(ulong a) { return a; }
        [IN(LINE)] public static ulong CSum(ulong a) { return a; }
        #endregion

        #region Pow2
        [IN(LINE)]
        public static ulong CeilPow2(ulong value)
        {
            if (value <= 1) return value;
            return FloorPow2(value - 1) << 1;
        }
        [IN(LINE)]
        public static ulong FloorPow2(ulong value)
        {
            value |= value >> 32;
            value |= value >> 16;
            value |= value >> 8;
            value |= value >> 4;
            value |= value >> 2;
            value |= value >> 1;
            return value - (value >> 1);
        }
        [IN(LINE)]
        public static ulong RoundPow2(ulong value)
        {
            ulong floor = FloorPow2(value);
            ulong ceil = floor << 1;
            return ceil == 0 || value - floor < ceil - value ? floor : ceil;
        }
        [IN(LINE)] public static bool IsPow2(ulong value) { return value > 0 && (value & (value - 1)) == 0; }
        #endregion

        #region Length/Normalize/Distance
        //Length - float
        //Distance - float
        [IN(LINE)] public static ulong LengthSq(ulong a) { return Sq(a); }
        [IN(LINE)] public static ulong DistanceSq(ulong a, ulong b) { return Sq(b - a); }
        #endregion

        #region Other
        //Sqrt - float
        [IN(LINE)] public static ulong Dot(ulong a, ulong b) { return a * b; }
        [IN(LINE)] public static ulong Sq(ulong a) { return a * a; }
        [IN(LINE)] public static ulong Pow(ulong a, ulong b) { return InternalMath.Pow(a, b); }
        [IN(LINE)] public static ulong Select(ulong falseValue, ulong trueValue, bool test) { return test ? trueValue : falseValue; }
        [IN(LINE)] public static bool Contains<T>(T[] array, ulong index) { return index < (ulong)array.LongLength; }

        [IN(LINE)] public static bool Contains(ulong rangePos, ulong rangeSize, ulong pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool Contains(ulong rangePos, ulong rangeSize, ulong pos, ulong size) { return size <= rangeSize && pos >= rangePos && pos - rangePos <= rangeSize - size; }
        [IN(LINE)] public static bool Overlaps(ulong rangePos, ulong rangeSize, ulong pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool Overlaps(ulong rangePos, ulong rangeSize, ulong pos, ulong size)
        {
            if (size == 0 || rangeSize == 0) return false;
            return pos >= rangePos ? pos - rangePos < rangeSize : rangePos - pos < size;
        }
        #endregion


        #region Hash
        [IN(LINE)] public static ulong UHash(ulong v) { return v; }
        [IN(LINE)] public static int Hash(ulong v) { return unchecked((int)v); }
        #endregion

        #region Component iteration operations
        [IN(LINE)] public static ulong CMax(ulong a, ulong b) { return Max(a, b); }
        [IN(LINE)] public static ulong CMax(ulong a, ulong b, ulong c) { return Max(Max(a, b), c); }
        [IN(LINE)] public static ulong CMax(ulong a, ulong b, ulong c, ulong d) { return Max(Max(a, b), Max(c, d)); }
        [IN(LINE)] public static ulong CMax(ulong a, ulong b, ulong c, ulong d, ulong e) { return Max(CMax(a, b, c, d), e); }
        [IN(LINE)] public static ulong CMax(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f) { return Max(CMax(a, b, c, d), Max(e, f)); }
        [IN(LINE)] public static ulong CMax(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g) { return Max(CMax(a, b, c, d), CMax(e, f, g)); }
        [IN(LINE)] public static ulong CMax(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g, ulong h) { return Max(CMax(a, b, c, d), CMax(e, f, g, h)); }

        [IN(LINE)] public static ulong CAbsMax(ulong a, ulong b) { return AbsMax(a, b); }
        [IN(LINE)] public static ulong CAbsMax(ulong a, ulong b, ulong c) { return AbsMax(AbsMax(a, b), c); }
        [IN(LINE)] public static ulong CAbsMax(ulong a, ulong b, ulong c, ulong d) { return AbsMax(AbsMax(a, b), AbsMax(c, d)); }
        [IN(LINE)] public static ulong CAbsMax(ulong a, ulong b, ulong c, ulong d, ulong e) { return AbsMax(CAbsMax(a, b, c, d), e); }
        [IN(LINE)] public static ulong CAbsMax(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f) { return AbsMax(CAbsMax(a, b, c, d), AbsMax(e, f)); }
        [IN(LINE)] public static ulong CAbsMax(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g) { return AbsMax(CAbsMax(a, b, c, d), CAbsMax(e, f, g)); }
        [IN(LINE)] public static ulong CAbsMax(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g, ulong h) { return AbsMax(CAbsMax(a, b, c, d), CAbsMax(e, f, g, h)); }

        [IN(LINE)] public static ulong CMin(ulong a, ulong b) { return Min(a, b); }
        [IN(LINE)] public static ulong CMin(ulong a, ulong b, ulong c) { return Min(Min(a, b), c); }
        [IN(LINE)] public static ulong CMin(ulong a, ulong b, ulong c, ulong d) { return Min(Min(a, b), Min(c, d)); }
        [IN(LINE)] public static ulong CMin(ulong a, ulong b, ulong c, ulong d, ulong e) { return Min(CMin(a, b, c, d), e); }
        [IN(LINE)] public static ulong CMin(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f) { return Min(CMin(a, b, c, d), Min(e, f)); }
        [IN(LINE)] public static ulong CMin(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g) { return Min(CMin(a, b, c, d), CMin(e, f, g)); }
        [IN(LINE)] public static ulong CMin(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g, ulong h) { return Min(CMin(a, b, c, d), CMin(e, f, g, h)); }

        [IN(LINE)] public static ulong CAbsMin(ulong a, ulong b) { return AbsMin(a, b); }
        [IN(LINE)] public static ulong CAbsMin(ulong a, ulong b, ulong c) { return AbsMin(AbsMin(a, b), c); }
        [IN(LINE)] public static ulong CAbsMin(ulong a, ulong b, ulong c, ulong d) { return AbsMin(AbsMin(a, b), AbsMin(c, d)); }
        [IN(LINE)] public static ulong CAbsMin(ulong a, ulong b, ulong c, ulong d, ulong e) { return AbsMin(CAbsMin(a, b, c, d), e); }
        [IN(LINE)] public static ulong CAbsMin(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f) { return AbsMin(CAbsMin(a, b, c, d), AbsMin(e, f)); }
        [IN(LINE)] public static ulong CAbsMin(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g) { return AbsMin(CAbsMin(a, b, c, d), CAbsMin(e, f, g)); }
        [IN(LINE)] public static ulong CAbsMin(ulong a, ulong b, ulong c, ulong d, ulong e, ulong f, ulong g, ulong h) { return AbsMin(CAbsMin(a, b, c, d), CAbsMin(e, f, g, h)); }


        [IN(LINE)]
        public static ulong CMax<T>(T a, ulong _ = default) where T : IVectorN<ulong>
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
        public static ulong CAbsMax<T>(T a, ulong _ = default) where T : IVectorN<ulong>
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
        public static ulong CMin<T>(T a, ulong _ = default) where T : IVectorN<ulong>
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
        public static ulong CAbsMin<T>(T a, ulong _ = default) where T : IVectorN<ulong>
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
        public static ulong Sum<T>(T a, ulong _ = default) where T : IVectorN<ulong>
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
        public static ulong UHash<TVector>(TVector v, ulong _ = default) where TVector : IVectorN<ulong>
        {
            ulong bits = 0;
            for (int i = 0; i < v.Count; i++)
            {
                bits = unchecked(bits * 16777619 ^ UHash(v[i]));
            }
            return bits;
        }
        [IN(LINE)] public static int Hash<TVector>(TVector v, ulong _ = default) where TVector : IVectorN<ulong> { return unchecked((int)UHash<TVector>(v)); }
        #endregion
    }

    public static partial class DMBits // ulong
    {
        #region Rnd
        [IN(LINE)] public static ulong NextXorShiftState(ulong a) { unchecked { return InternalBits.NextXorShiftState(a); } }
        #endregion

        #region Other
        [IN(LINE)] public static int Count(ulong a) { unchecked { return InternalBits.CountBits(a); } }
        [IN(LINE)] public static ulong Reverse(ulong a) { unchecked { return InternalBits.Reverse(a); } }
        #endregion
    }
}

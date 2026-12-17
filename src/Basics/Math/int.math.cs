#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using DCFApixels.DataMath.Internal;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public static partial class DM // int self
    {

    }
    public static partial class DM // int
    {
        #region Abs/Sign
        [IN(LINE)] public static int Abs(int a) { return a < 0 ? unchecked(-a) : a; }
        [IN(LINE)] public static int Sign(int a) { return (a > 0 ? 1 : 0) - (a < 0 ? 1 : 0); }
        #endregion

        #region Clamp/Repeat/PingPong
        /// <summary> Clamps the value between min and max. </summary>
        [IN(LINE)]
        public static int Clamp(int a, int min, int max)
        {
            if (a < min) { return min; }
            if (a > max) { return max; }
            return a;
        }

        [IN(LINE)]
        public static int Repeat(int a, int length)
        {
            if (length <= 0) return 0;
            int mod = a % length;
            return mod < 0 ? mod + length : mod;
        }
        [IN(LINE)] public static int Repeat(int a, int min, int max)
        {
            if (max <= min) return min;
            // Unsigned distances cover the full interval even across the signed limits.
            unchecked
            {
                uint width = (uint)(max - min);
                if (a >= min) return min + (int)((uint)(a - min) % width);
                uint remainder = (uint)(min - a) % width;
                return remainder == 0 ? min : max - (int)remainder;
            }
        }

        [IN(LINE)] public static int PingPong(int a, int length)
        {
            if (length <= 0) return 0;
            uint offset = unchecked((uint)(a < 0 ? -a : a));
            return (int)PingPong(offset, (uint)length);
        }
        [IN(LINE)] public static int PingPong(int a, int min, int max)
        {
            if (max <= min) return min;
            unchecked
            {
                uint offset = (uint)(a >= min ? a - min : min - a);
                return min + (int)PingPong(offset, (uint)(max - min));
            }
        }
        #endregion

        #region All/Any
        [IN(LINE)] public static bool All(int a) { return a != default; }
        [IN(LINE)] public static bool Any(int a) { return a != default; }
        #endregion

        #region Min/Max/Sum
        [IN(LINE)] public static int Max(int a, int b) { return a > b ? a : b; }
        [IN(LINE)] public static int AbsMax(int a, int b) { return unchecked((uint)Abs(a)) > unchecked((uint)Abs(b)) ? a : b; }
        [IN(LINE)] public static int Min(int a, int b) { return a < b ? a : b; }
        [IN(LINE)] public static int AbsMin(int a, int b) { return unchecked((uint)Abs(a)) < unchecked((uint)Abs(b)) ? a : b; }
        [IN(LINE)] public static int CMax(int a) { return a; }
        [IN(LINE)] public static int CAbsMax(int a) { return a; }
        [IN(LINE)] public static int CMin(int a) { return a; }
        [IN(LINE)] public static int CAbsMin(int a) { return a; }
        [IN(LINE)] public static int CSum(int a) { return a; }
        #endregion

        #region Pow2
        [IN(LINE)] public static int CeilPow2(int value) { return value <= 0 || value > (int.MaxValue >> 1) + 1 ? 0 : (int)CeilPow2((uint)value); }
        [IN(LINE)] public static int FloorPow2(int value) { return value <= 0 ? 0 : (int)FloorPow2((uint)value); }
        [IN(LINE)] public static int RoundPow2(int value)
        {
            if (value <= 0) return 0;
            const int largest = (int.MaxValue >> 1) + 1;
            return value >= largest ? largest : (int)RoundPow2((uint)value);
        }
        [IN(LINE)] public static bool IsPow2(int value) { return value > 0 && (value & (value - 1)) == 0; }
        #endregion

        #region Length/Normalize/Distance
        //Length - float
        //Distance - float
        [IN(LINE)] public static int LengthSq(int a) { return Sq(a); }
        [IN(LINE)] public static int DistanceSq(int a, int b) { return Sq(b - a); }
        #endregion

        #region Other
        //Sqrt - float
        [IN(LINE)] public static int Dot(int a, int b) { return a * b; }
        [IN(LINE)] public static int Sq(int a) { return a * a; }
        [IN(LINE)] public static int Pow(int a, int b) { return InternalMath.Pow(a, b); }
        [IN(LINE)] public static int Select(int falseValue, int trueValue, bool test) { return test ? trueValue : falseValue; }
        
        [IN(LINE)] public static bool Contains<T>(T[] array, int index) { return index >= 0 && index < array.Length; }

        [IN(LINE)] public static bool Contains(int rangePos, int rangeSize, int pos) { return Contains(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool Contains(int rangePos, int rangeSize, int pos, int size)
        {
            return size >= 0 && size <= rangeSize && pos >= rangePos &&
                unchecked((uint)(pos - rangePos)) <= (uint)(rangeSize - size);
        }
        [IN(LINE)] public static bool Overlaps(int rangePos, int rangeSize, int pos) { return Overlaps(rangePos, rangeSize, pos, 1); }
        [IN(LINE)] public static bool Overlaps(int rangePos, int rangeSize, int pos, int size)
        {
            if (size <= 0 || rangeSize <= 0) return false;
            return pos >= rangePos
                ? unchecked((uint)(pos - rangePos)) < (uint)rangeSize
                : unchecked((uint)(rangePos - pos)) < (uint)size;
        }
        #endregion


        #region Hash
        [IN(LINE)] public static uint UHash(int v) { return unchecked((uint)v); }
        [IN(LINE)] public static int Hash(int v) { return v; }
        #endregion

        #region Component iteration operations
        [IN(LINE)] public static int CMax(int a, int b) { return Max(a, b); }
        [IN(LINE)] public static int CMax(int a, int b, int c) { return Max(Max(a, b), c); }
        [IN(LINE)] public static int CMax(int a, int b, int c, int d) { return Max(Max(a, b), Max(c, d)); }
        [IN(LINE)] public static int CMax(int a, int b, int c, int d, int e) { return Max(CMax(a, b, c, d), e); }
        [IN(LINE)] public static int CMax(int a, int b, int c, int d, int e, int f) { return Max(CMax(a, b, c, d), Max(e, f)); }
        [IN(LINE)] public static int CMax(int a, int b, int c, int d, int e, int f, int g) { return Max(CMax(a, b, c, d), CMax(e, f, g)); }
        [IN(LINE)] public static int CMax(int a, int b, int c, int d, int e, int f, int g, int h) { return Max(CMax(a, b, c, d), CMax(e, f, g, h)); }

        [IN(LINE)] public static int CAbsMax(int a, int b) { return AbsMax(a, b); }
        [IN(LINE)] public static int CAbsMax(int a, int b, int c) { return AbsMax(AbsMax(a, b), c); }
        [IN(LINE)] public static int CAbsMax(int a, int b, int c, int d) { return AbsMax(AbsMax(a, b), AbsMax(c, d)); }
        [IN(LINE)] public static int CAbsMax(int a, int b, int c, int d, int e) { return AbsMax(CAbsMax(a, b, c, d), e); }
        [IN(LINE)] public static int CAbsMax(int a, int b, int c, int d, int e, int f) { return AbsMax(CAbsMax(a, b, c, d), AbsMax(e, f)); }
        [IN(LINE)] public static int CAbsMax(int a, int b, int c, int d, int e, int f, int g) { return AbsMax(CAbsMax(a, b, c, d), CAbsMax(e, f, g)); }
        [IN(LINE)] public static int CAbsMax(int a, int b, int c, int d, int e, int f, int g, int h) { return AbsMax(CAbsMax(a, b, c, d), CAbsMax(e, f, g, h)); }

        [IN(LINE)] public static int CMin(int a, int b) { return Min(a, b); }
        [IN(LINE)] public static int CMin(int a, int b, int c) { return Min(Min(a, b), c); }
        [IN(LINE)] public static int CMin(int a, int b, int c, int d) { return Min(Min(a, b), Min(c, d)); }
        [IN(LINE)] public static int CMin(int a, int b, int c, int d, int e) { return Min(CMin(a, b, c, d), e); }
        [IN(LINE)] public static int CMin(int a, int b, int c, int d, int e, int f) { return Min(CMin(a, b, c, d), Min(e, f)); }
        [IN(LINE)] public static int CMin(int a, int b, int c, int d, int e, int f, int g) { return Min(CMin(a, b, c, d), CMin(e, f, g)); }
        [IN(LINE)] public static int CMin(int a, int b, int c, int d, int e, int f, int g, int h) { return Min(CMin(a, b, c, d), CMin(e, f, g, h)); }

        [IN(LINE)] public static int CAbsMin(int a, int b) { return AbsMin(a, b); }
        [IN(LINE)] public static int CAbsMin(int a, int b, int c) { return AbsMin(AbsMin(a, b), c); }
        [IN(LINE)] public static int CAbsMin(int a, int b, int c, int d) { return AbsMin(AbsMin(a, b), AbsMin(c, d)); }
        [IN(LINE)] public static int CAbsMin(int a, int b, int c, int d, int e) { return AbsMin(CAbsMin(a, b, c, d), e); }
        [IN(LINE)] public static int CAbsMin(int a, int b, int c, int d, int e, int f) { return AbsMin(CAbsMin(a, b, c, d), AbsMin(e, f)); }
        [IN(LINE)] public static int CAbsMin(int a, int b, int c, int d, int e, int f, int g) { return AbsMin(CAbsMin(a, b, c, d), CAbsMin(e, f, g)); }
        [IN(LINE)] public static int CAbsMin(int a, int b, int c, int d, int e, int f, int g, int h) { return AbsMin(CAbsMin(a, b, c, d), CAbsMin(e, f, g, h)); }


        [IN(LINE)]
        public static int CMax<T>(T a, int _ = default) where T : IVectorN<int>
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
        public static int CAbsMax<T>(T a, int _ = default) where T : IVectorN<int>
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
        public static int CMin<T>(T a, int _ = default) where T : IVectorN<int>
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
        public static int CAbsMin<T>(T a, int _ = default) where T : IVectorN<int>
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
        public static int CSum<T>(T a, int _ = default) where T : IVectorN<int>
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
        [IN(LINE)] public static uint UHash<TVector>(TVector v, int _ = default) where TVector : IVectorN<int> { return unchecked((uint)Hash<TVector>(v)); }
        [IN(LINE)]
        public static int Hash<TVector>(TVector v, int _ = default) where TVector : IVectorN<int>
        {
            int bits = 0;
            for (int i = 0; i < v.Count; i++)
            {
                bits = unchecked(bits * 16777619 ^ Hash(v[i]));
            }
            return bits;
        }
        #endregion
    }

    public static partial class DMBits // int
    {
        #region Rnd
        [IN(LINE)] public static int NextXorShiftState(int a) { unchecked { return InternalBits.NextXorShiftState(a); } }
        #endregion

        #region Other
        [IN(LINE)] public static int Count(int a) { unchecked { return InternalBits.CountBits((uint)a); } }
        [IN(LINE)] public static int Reverse(int a) { unchecked { return InternalBits.Reverse(a); } }
        #endregion
    }
}

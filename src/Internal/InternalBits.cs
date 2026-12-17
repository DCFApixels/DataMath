#if DISABLE_DEBUG
#undef DEBUG
#endif
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;


namespace DCFApixels.DataMath.Internal
{
    internal static partial class InternalBits
    {
        [IN(LINE)]
        public static float Q32ToFloat(uint a)
        {
            return DM.AsFloat((a >> 9) | 0x3F80_0000) - 1f;
        }
        [IN(LINE)]
        public static double Q64ToDouble(ulong a)
        {
            return DM.AsDouble((a >> 12) | 0x3FF0_0000_0000_0000) - 1d;
        }

        [IN(LINE)]
        public static int CountBits(uint a)
        {
            a = a - ((a >> 1) & 0x55555555);
            a = (a & 0x33333333) + ((a >> 2) & 0x33333333);
            return (int)(unchecked(((a + (a >> 4)) & 0x0F0F0F0F) * 0x01010101) >> 24);
        }
        [IN(LINE)]
        public static int CountBits(ulong a)
        {
            a = a - ((a >> 1) & 0x55555555_55555555);
            a = (a & 0x33333333_33333333) + ((a >> 2) & 0x33333333_33333333);
            return (int)(unchecked(((a + (a >> 4)) & 0x0F0F0F0F_0F0F0F0F) * 0x01010101_01010101) >> 56);
        }
        [IN(LINE)]
        public static int CountZeroBits(uint x)
        {
            if (x == 0)
            {
                return 32;
            }
            DoubleLongUnion u;
            u.doubleValue = 0.0;
            u.longValue = 0x4330000000000000L + x;
            u.doubleValue -= 4503599627370496.0;
            return 0x41E - (int)(u.longValue >> 52);
        }

        [IN(LINE)]
        public static int Reverse(int a)
        {
            unchecked { return (int)Reverse((uint)a); }
        }
        [IN(LINE)]
        public static uint Reverse(uint a)
        {
            a = ((a >> 1) & 0x55555555u) | ((a & 0x55555555u) << 1);
            a = ((a >> 2) & 0x33333333u) | ((a & 0x33333333u) << 2);
            a = ((a >> 4) & 0x0F0F0F0Fu) | ((a & 0x0F0F0F0Fu) << 4);
            a = ((a >> 8) & 0x00FF00FFu) | ((a & 0x00FF00FFu) << 8);
            return (a >> 16) | (a << 16);
        }

        [IN(LINE)]
        public static long Reverse(long a)
        {
            unchecked { return (long)Reverse((ulong)a); }
        }
        [IN(LINE)]
        public static ulong Reverse(ulong a)
        {
            a = ((a >> 1) & 0x5555555555555555ul) | ((a & 0x5555555555555555ul) << 1);
            a = ((a >> 2) & 0x3333333333333333ul) | ((a & 0x3333333333333333ul) << 2);
            a = ((a >> 4) & 0x0F0F0F0F0F0F0F0Ful) | ((a & 0x0F0F0F0F0F0F0F0Ful) << 4);
            a = ((a >> 8) & 0x00FF00FF00FF00FFul) | ((a & 0x00FF00FF00FF00FFul) << 8);
            a = ((a >> 16) & 0x0000FFFF0000FFFFul) | ((a & 0x0000FFFF0000FFFFul) << 16);
            return (a >> 32) | (a << 32);
        }

        #region XorShift
        [IN(LINE)]
        public static int NextXorShiftState(int a)
        {
            unchecked { return (int)NextXorShiftState((uint)a); }
        }
        [IN(LINE)]
        public static uint NextXorShiftState(uint a)
        {
            unchecked
            {
                a ^= a << 13;
                a ^= a >> 17;
                a ^= a << 5;
                return a;
            }
        }
        [IN(LINE)]
        public static long NextXorShiftState(long a)
        {
            unchecked { return (long)NextXorShiftState((ulong)a); }
        }
        [IN(LINE)]
        public static ulong NextXorShiftState(ulong a)
        {
            unchecked
            {
                a ^= a << 13;
                a ^= a >> 7;
                a ^= a << 17;
                return a;
            }
        }
        #endregion
    }
}

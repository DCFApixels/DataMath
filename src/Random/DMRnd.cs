using System;
using System.Threading;
using DCFApixels.DataMath.Internal;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public static class DMRnd
    {
        // Keep clock access and mutable state out of the deterministic sampling path.
        private static class SeedSource
        {
            internal static int Counter = unchecked((int)DateTime.UtcNow.Ticks ^ Environment.TickCount);
        }

        /// <summary>Returns a nonzero seed. Concurrent calls use separate counter values.</summary>
        public static uint NewAutoSeed()
        {
            int counter;
            do { counter = Interlocked.Increment(ref SeedSource.Counter); } while (counter == 0);
            // Both steps are permutations. Adjacent seeds no longer follow the generator's own stream.
            return NextXorShiftState(unchecked((uint)counter * 0x9E37_79B9u));
        }

        [IN(LINE)] public static int NextXorShiftState(int state) => InternalBits.NextXorShiftState(state);
        [IN(LINE)] public static uint NextXorShiftState(uint state) => InternalBits.NextXorShiftState(state);
        [IN(LINE)] public static float Q32ToFloat(uint value) => InternalBits.Q32ToFloat(value);
        [IN(LINE)] public static double Q64ToDouble(ulong value) => InternalBits.Q64ToDouble(value);

        [IN(LINE)] public static uint CompresseU32(uint value, int range) => (uint)((value * (ulong)range) >> 32);
        [IN(LINE)] public static int Compresse32(uint value, int range) => (int)((value * (ulong)range) >> 32);
        [IN(LINE)] public static uint CompresseU32(uint value, ulong ulrange) => (uint)((value * ulrange) >> 32);
        [IN(LINE)] public static int Compresse32(uint value, ulong range) => (int)((value * range) >> 32);

        [IN(LINE)] public static uint CompresseU32(uint value, int min, ulong ulrange) => (uint)((value * ulrange) >> 32) + (uint)min;
        [IN(LINE)] public static int Compresse32(uint value, int min, ulong range) => unchecked((int)((value * range) >> 32) + min);

        [IN(LINE)] public static uint CompresseU32(uint value, uint min, ulong ulrange) => (uint)((value * ulrange) >> 32) + min;

        // Each bounded call consumes the same samples as its unbounded counterpart.
        // Sort each lane independently. Equal endpoints select that value.
        [IN(LINE)]
        internal static int ScaleInt(uint sample, int min, int max)
        {
            if (max < min) (min, max) = (max, min);
            // A signed range can span up to uint.MaxValue. Avoid sign extension to ulong.
            uint width = unchecked((uint)(max - min));
            return Compresse32(sample, min, width);
        }
        [IN(LINE)]
        internal static uint ScaleUInt(uint sample, uint min, uint max)
        {
            if (max < min) (min, max) = (max, min);
            return CompresseU32(sample, min, max - min);
        }

        [IN(LINE)]
        internal static long ScaleLong(ulong sample, long min, long max, bool quasi)
        {
            if (max < min) (min, max) = (max, min);
            ulong width = unchecked((ulong)(max - min));
            return unchecked(min + (long)ScaleULong(sample, 0, width, quasi));
        }
        [IN(LINE)]
        internal static ulong ScaleULong(ulong sample, ulong min, ulong max, bool quasi)
        {
            if (max < min) (min, max) = (max, min);
            if (min == max) return min;
            ulong width = max - min;
            // Quasi-random low bits can stay constant for billions of points.
            // Keep the historical remainder mapping for seeded XorRandom sequences.
            return min + (quasi ? MultiplyHigh(sample, width) : sample % width);
        }

        // Upper 64 bits of an unsigned product, using 32-bit limbs for Unity's .NET profile.
        [IN(LINE)]
        private static ulong MultiplyHigh(ulong x, ulong y)
        {
            ulong x0 = unchecked((uint)x), x1 = x >> 32;
            ulong y0 = unchecked((uint)y), y1 = y >> 32;
            ulong middle = x1 * y0 + ((x0 * y0) >> 32);
            ulong carry = (x0 * y1 + unchecked((uint)middle)) >> 32;
            return x1 * y1 + (middle >> 32) + carry;
        }

        [IN(LINE)]
        internal static float ScaleFloat(float sample, float min, float max)
        {
            if (max < min) (min, max) = (max, min);
            if (min == max) return min;
            float width = max - min;
            float value = float.IsInfinity(width)
                ? (1f - sample) * min + sample * max
                : min + sample * width;

            // A finite interpolation can round up to the excluded endpoint.
            if (value >= max)
                return max == 0f ? -float.Epsilon : DM.AsFloat(DM.AsInt(max) + (max < 0f ? 1 : -1));
            return value;
        }
        [IN(LINE)]
        internal static double ScaleDouble(double sample, double min, double max)
        {
            if (max < min) (min, max) = (max, min);
            if (min == max) return min;
            double width = max - min;
            double value = double.IsInfinity(width)
                ? (1d - sample) * min + sample * max
                : min + sample * width;

            if (value >= max)
                return max == 0d ? -double.Epsilon : DM.AsDouble(DM.AsLong(max) + (max < 0d ? 1L : -1L));
            return value;
        }

        [IN(LINE)]
        internal static int2 ScaleInt(uint2 sample, int2 min, int2 max)
        {
            return new int2(
                ScaleInt(sample.x, min.x, max.x),
                ScaleInt(sample.y, min.y, max.y));
        }
        [IN(LINE)]
        internal static int3 ScaleInt(uint3 sample, int3 min, int3 max)
        {
            return new int3(
                ScaleInt(sample.x, min.x, max.x),
                ScaleInt(sample.y, min.y, max.y),
                ScaleInt(sample.z, min.z, max.z));
        }
        [IN(LINE)]
        internal static int4 ScaleInt(uint4 sample, int4 min, int4 max)
        {
            return new int4(
                ScaleInt(sample.x, min.x, max.x),
                ScaleInt(sample.y, min.y, max.y),
                ScaleInt(sample.z, min.z, max.z),
                ScaleInt(sample.w, min.w, max.w));
        }
        [IN(LINE)]
        internal static uint2 ScaleUInt(uint2 sample, uint2 min, uint2 max)
        {
            return new uint2(
                ScaleUInt(sample.x, min.x, max.x),
                ScaleUInt(sample.y, min.y, max.y));
        }
        [IN(LINE)]
        internal static uint3 ScaleUInt(uint3 sample, uint3 min, uint3 max)
        {
            return new uint3(
                ScaleUInt(sample.x, min.x, max.x),
                ScaleUInt(sample.y, min.y, max.y),
                ScaleUInt(sample.z, min.z, max.z));
        }
        [IN(LINE)]
        internal static uint4 ScaleUInt(uint4 sample, uint4 min, uint4 max)
        {
            return new uint4(
                ScaleUInt(sample.x, min.x, max.x),
                ScaleUInt(sample.y, min.y, max.y),
                ScaleUInt(sample.z, min.z, max.z),
                ScaleUInt(sample.w, min.w, max.w));
        }
        [IN(LINE)]
        internal static float2 ScaleFloat(float2 sample, float2 min, float2 max)
        {
            return new float2(
                ScaleFloat(sample.x, min.x, max.x),
                ScaleFloat(sample.y, min.y, max.y));
        }
        [IN(LINE)]
        internal static float3 ScaleFloat(float3 sample, float3 min, float3 max)
        {
            return new float3(
                ScaleFloat(sample.x, min.x, max.x),
                ScaleFloat(sample.y, min.y, max.y),
                ScaleFloat(sample.z, min.z, max.z));
        }
        [IN(LINE)]
        internal static float4 ScaleFloat(float4 sample, float4 min, float4 max)
        {
            return new float4(
                ScaleFloat(sample.x, min.x, max.x),
                ScaleFloat(sample.y, min.y, max.y),
                ScaleFloat(sample.z, min.z, max.z),
                ScaleFloat(sample.w, min.w, max.w));
        }
        [IN(LINE)]
        internal static double2 ScaleDouble(double2 sample, double2 min, double2 max)
        {
            return new double2(
                ScaleDouble(sample.x, min.x, max.x),
                ScaleDouble(sample.y, min.y, max.y));
        }
        [IN(LINE)]
        internal static double3 ScaleDouble(double3 sample, double3 min, double3 max)
        {
            return new double3(
                ScaleDouble(sample.x, min.x, max.x),
                ScaleDouble(sample.y, min.y, max.y),
                ScaleDouble(sample.z, min.z, max.z));
        }
        [IN(LINE)]
        internal static double4 ScaleDouble(double4 sample, double4 min, double4 max)
        {
            return new double4(
                ScaleDouble(sample.x, min.x, max.x),
                ScaleDouble(sample.y, min.y, max.y),
                ScaleDouble(sample.z, min.z, max.z),
                ScaleDouble(sample.w, min.w, max.w));
        }
    }
}

using System;
using static DCFApixels.DataMath.DMRnd;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    /// <summary>Sobol quasi-random low-discrepancy generator for one to four dimensions. State is the point index.</summary>
    [Serializable]
    public struct SobolRandom :
        IRandom,
        IRandom4,
        IEquatable<SobolRandom>,
        IFormattable
    {
        private const double U32ToDouble = 1d / 4294967296d;

        private uint _index;
        private uint4 _state;

        public uint State
        {
            [IN(LINE)] get { return _index; }
            [IN(LINE)] set
            {
                _index = value;
                _state = GetState(value);
            }
        }

        #region Constructors
        [IN(LINE)]
        public SobolRandom(int seed)
        {
            _index = unchecked((uint)seed);
            _state = GetState(_index);
        }
        [IN(LINE)]
        public SobolRandom(uint seed)
        {
            _index = seed;
            _state = GetState(_index);
        }
        public static SobolRandom AutoSeed(uint offset = 0)
        {
            return new SobolRandom(unchecked(NewAutoSeed() + offset));
        }
        #endregion

        #region Math
        [IN(LINE)]
        private static uint4 GetState(uint index)
        {
            uint gray = index ^ (index >> 1);
            uint x = 0u;
            uint y = 0u;
            uint z = 0u;
            uint w = 0u;

            int bit = 0;
            while (gray != 0u)
            {
                if ((gray & 1u) != 0u)
                {
                    x ^= Direction0(bit);
                    y ^= Direction1(bit);
                    z ^= Direction2(bit);
                    w ^= Direction3(bit);
                }
                gray >>= 1;
                bit++;
            }

            return new uint4(x, y, z, w);
        }
        [IN(LINE)]
        private uint4 NextState()
        {
            int bit = FirstZeroBit(_index);
            _index = unchecked(_index + 1u);

            if (_index == 0u)
            {
                _state = default;
                return _state;
            }

            _state = new uint4(
                _state.x ^ Direction0(bit),
                _state.y ^ Direction1(bit),
                _state.z ^ Direction2(bit),
                _state.w ^ Direction3(bit));
            return _state;
        }
        [IN(LINE)]
        private static int FirstZeroBit(uint value)
        {
            int bit = 0;
            while ((value & 1u) != 0u)
            {
                value >>= 1;
                bit++;
            }
            return bit;
        }
        [IN(LINE)] private static uint Direction0(int bit) { return 1u << (31 - bit); }
        [IN(LINE)]
        private static uint Direction1(int bit)
        {
            uint v0 = 0x80000000u;
            for (int i = 1; i <= bit; i++) { v0 ^= v0 >> 1; }
            return v0;
        }
        [IN(LINE)]
        private static uint Direction2(int bit)
        {
            uint v0 = 0x80000000u;
            uint v1 = 0xC0000000u;
            if (bit == 0) { return v0; }
            if (bit == 1) { return v1; }

            for (int i = 2; i <= bit; i++)
            {
                uint next = v0 ^ (v0 >> 2) ^ v1;
                v0 = v1;
                v1 = next;
            }
            return v1;
        }
        [IN(LINE)]
        private static uint Direction3(int bit)
        {
            uint v0 = 0x80000000u;
            uint v1 = 0xC0000000u;
            uint v2 = 0x20000000u;
            if (bit == 0) { return v0; }
            if (bit == 1) { return v1; }
            if (bit == 2) { return v2; }

            for (int i = 3; i <= bit; i++)
            {
                uint next = v0 ^ (v0 >> 3) ^ v1;
                v0 = v1;
                v1 = v2;
                v2 = next;
            }
            return v2;
        }
        [IN(LINE)] private static double U32ToDouble01(uint value) { return value * U32ToDouble; }
        #endregion

        #region Int
        [IN(LINE)] public int NextInt() => unchecked((int)NextUInt());
        [IN(LINE)] public int NextInt(int max) => ScaleInt(NextUInt(), 0, max);
        [IN(LINE)] public int NextInt(int min, int max) => ScaleInt(NextUInt(), min, max);

        [IN(LINE)]
        public int2 NextInt2()
        {
            uint2 sample = NextUInt2();
            return unchecked(new int2((int)sample.x, (int)sample.y));
        }
        [IN(LINE)] public int2 NextInt2(int max) => ScaleInt(NextUInt2(), 0, max);
        [IN(LINE)] public int2 NextInt2(int min, int max) => ScaleInt(NextUInt2(), min, max);
        [IN(LINE)] public int2 NextInt2(int2 max) => ScaleInt(NextUInt2(), 0, max);
        [IN(LINE)] public int2 NextInt2(int2 min, int2 max) => ScaleInt(NextUInt2(), min, max);

        [IN(LINE)]
        public int3 NextInt3()
        {
            uint3 sample = NextUInt3();
            return unchecked(new int3((int)sample.x, (int)sample.y, (int)sample.z));
        }
        [IN(LINE)] public int3 NextInt3(int max) => ScaleInt(NextUInt3(), 0, max);
        [IN(LINE)] public int3 NextInt3(int min, int max) => ScaleInt(NextUInt3(), min, max);
        [IN(LINE)] public int3 NextInt3(int3 max) => ScaleInt(NextUInt3(), 0, max);
        [IN(LINE)] public int3 NextInt3(int3 min, int3 max) => ScaleInt(NextUInt3(), min, max);

        [IN(LINE)]
        public int4 NextInt4()
        {
            uint4 sample = NextUInt4();
            return unchecked(new int4((int)sample.x, (int)sample.y, (int)sample.z, (int)sample.w));
        }
        [IN(LINE)] public int4 NextInt4(int max) => ScaleInt(NextUInt4(), 0, max);
        [IN(LINE)] public int4 NextInt4(int min, int max) => ScaleInt(NextUInt4(), min, max);
        [IN(LINE)] public int4 NextInt4(int4 max) => ScaleInt(NextUInt4(), 0, max);
        [IN(LINE)] public int4 NextInt4(int4 min, int4 max) => ScaleInt(NextUInt4(), min, max);
        #endregion

        #region UInt
        [IN(LINE)] public uint NextUInt() => NextState().x;
        [IN(LINE)] public uint NextUInt(uint max) => ScaleUInt(NextUInt(), 0u, max);
        [IN(LINE)] public uint NextUInt(uint min, uint max) => ScaleUInt(NextUInt(), min, max);

        [IN(LINE)]
        public uint2 NextUInt2()
        {
            uint4 s = NextState();
            return new uint2(s.x, s.y);
        }
        [IN(LINE)] public uint2 NextUInt2(uint max) => ScaleUInt(NextUInt2(), 0u, max);
        [IN(LINE)] public uint2 NextUInt2(uint min, uint max) => ScaleUInt(NextUInt2(), min, max);
        [IN(LINE)] public uint2 NextUInt2(uint2 max) => ScaleUInt(NextUInt2(), 0u, max);
        [IN(LINE)] public uint2 NextUInt2(uint2 min, uint2 max) => ScaleUInt(NextUInt2(), min, max);

        [IN(LINE)]
        public uint3 NextUInt3()
        {
            uint4 s = NextState();
            return new uint3(s.x, s.y, s.z);
        }
        [IN(LINE)] public uint3 NextUInt3(uint max) => ScaleUInt(NextUInt3(), 0u, max);
        [IN(LINE)] public uint3 NextUInt3(uint min, uint max) => ScaleUInt(NextUInt3(), min, max);
        [IN(LINE)] public uint3 NextUInt3(uint3 max) => ScaleUInt(NextUInt3(), 0u, max);
        [IN(LINE)] public uint3 NextUInt3(uint3 min, uint3 max) => ScaleUInt(NextUInt3(), min, max);

        [IN(LINE)] public uint4 NextUInt4() => NextState();
        [IN(LINE)] public uint4 NextUInt4(uint max) => ScaleUInt(NextUInt4(), 0u, max);
        [IN(LINE)] public uint4 NextUInt4(uint min, uint max) => ScaleUInt(NextUInt4(), min, max);
        [IN(LINE)] public uint4 NextUInt4(uint4 max) => ScaleUInt(NextUInt4(), 0u, max);
        [IN(LINE)] public uint4 NextUInt4(uint4 min, uint4 max) => ScaleUInt(NextUInt4(), min, max);
        #endregion

        #region Long
        [IN(LINE)] public long NextLong() => unchecked((long)NextULong());
        [IN(LINE)] public long NextLong(long max) => ScaleLong(NextULong(), 0L, max, quasi: true);
        [IN(LINE)] public long NextLong(long min, long max) => ScaleLong(NextULong(), min, max, quasi: true);
        #endregion

        #region ULong
        [IN(LINE)]
        public ulong NextULong()
        {
            uint4 s = NextState();
            return ((ulong)s.x << 32) | s.y;
        }
        [IN(LINE)] public ulong NextULong(ulong max) => ScaleULong(NextULong(), 0UL, max, quasi: true);
        [IN(LINE)] public ulong NextULong(ulong min, ulong max) => ScaleULong(NextULong(), min, max, quasi: true);
        #endregion

        #region Float
        [IN(LINE)] public float NextFloat() => Q32ToFloat(NextState().x);
        [IN(LINE)] public float NextFloat(float max) => ScaleFloat(NextFloat(), 0f, max);
        [IN(LINE)] public float NextFloat(float min, float max) => ScaleFloat(NextFloat(), min, max);

        [IN(LINE)]
        public float2 NextFloat2()
        {
            uint4 s = NextState();
            return new float2(Q32ToFloat(s.x), Q32ToFloat(s.y));
        }
        [IN(LINE)] public float2 NextFloat2(float max) => ScaleFloat(NextFloat2(), 0f, max);
        [IN(LINE)] public float2 NextFloat2(float min, float max) => ScaleFloat(NextFloat2(), min, max);
        [IN(LINE)] public float2 NextFloat2(float2 max) => ScaleFloat(NextFloat2(), 0f, max);
        [IN(LINE)] public float2 NextFloat2(float2 min, float2 max) => ScaleFloat(NextFloat2(), min, max);

        [IN(LINE)]
        public float3 NextFloat3()
        {
            uint4 s = NextState();
            return new float3(Q32ToFloat(s.x), Q32ToFloat(s.y), Q32ToFloat(s.z));
        }
        [IN(LINE)] public float3 NextFloat3(float max) => ScaleFloat(NextFloat3(), 0f, max);
        [IN(LINE)] public float3 NextFloat3(float min, float max) => ScaleFloat(NextFloat3(), min, max);
        [IN(LINE)] public float3 NextFloat3(float3 max) => ScaleFloat(NextFloat3(), 0f, max);
        [IN(LINE)] public float3 NextFloat3(float3 min, float3 max) => ScaleFloat(NextFloat3(), min, max);

        [IN(LINE)]
        public float4 NextFloat4()
        {
            uint4 s = NextState();
            return new float4(Q32ToFloat(s.x), Q32ToFloat(s.y), Q32ToFloat(s.z), Q32ToFloat(s.w));
        }
        [IN(LINE)] public float4 NextFloat4(float max) => ScaleFloat(NextFloat4(), 0f, max);
        [IN(LINE)] public float4 NextFloat4(float min, float max) => ScaleFloat(NextFloat4(), min, max);
        [IN(LINE)] public float4 NextFloat4(float4 max) => ScaleFloat(NextFloat4(), 0f, max);
        [IN(LINE)] public float4 NextFloat4(float4 min, float4 max) => ScaleFloat(NextFloat4(), min, max);
        #endregion

        #region Double
        [IN(LINE)] public double NextDouble() => U32ToDouble01(NextState().x);
        [IN(LINE)] public double NextDouble(double max) => ScaleDouble(NextDouble(), 0d, max);
        [IN(LINE)] public double NextDouble(double min, double max) => ScaleDouble(NextDouble(), min, max);

        [IN(LINE)]
        public double2 NextDouble2()
        {
            uint4 s = NextState();
            return new double2(U32ToDouble01(s.x), U32ToDouble01(s.y));
        }
        [IN(LINE)] public double2 NextDouble2(double max) => ScaleDouble(NextDouble2(), 0d, max);
        [IN(LINE)] public double2 NextDouble2(double min, double max) => ScaleDouble(NextDouble2(), min, max);
        [IN(LINE)] public double2 NextDouble2(double2 max) => ScaleDouble(NextDouble2(), 0d, max);
        [IN(LINE)] public double2 NextDouble2(double2 min, double2 max) => ScaleDouble(NextDouble2(), min, max);

        [IN(LINE)]
        public double3 NextDouble3()
        {
            uint4 s = NextState();
            return new double3(U32ToDouble01(s.x), U32ToDouble01(s.y), U32ToDouble01(s.z));
        }
        [IN(LINE)] public double3 NextDouble3(double max) => ScaleDouble(NextDouble3(), 0d, max);
        [IN(LINE)] public double3 NextDouble3(double min, double max) => ScaleDouble(NextDouble3(), min, max);
        [IN(LINE)] public double3 NextDouble3(double3 max) => ScaleDouble(NextDouble3(), 0d, max);
        [IN(LINE)] public double3 NextDouble3(double3 min, double3 max) => ScaleDouble(NextDouble3(), min, max);

        [IN(LINE)]
        public double4 NextDouble4()
        {
            uint4 s = NextState();
            return new double4(U32ToDouble01(s.x), U32ToDouble01(s.y), U32ToDouble01(s.z), U32ToDouble01(s.w));
        }
        [IN(LINE)] public double4 NextDouble4(double max) => ScaleDouble(NextDouble4(), 0d, max);
        [IN(LINE)] public double4 NextDouble4(double min, double max) => ScaleDouble(NextDouble4(), min, max);
        [IN(LINE)] public double4 NextDouble4(double4 max) => ScaleDouble(NextDouble4(), 0d, max);
        [IN(LINE)] public double4 NextDouble4(double4 min, double4 max) => ScaleDouble(NextDouble4(), min, max);
        #endregion

        #region Other
        [IN(LINE)] public override int GetHashCode() { return unchecked((int)_index); }
        [IN(LINE)] public override bool Equals(object o) { return o is SobolRandom target && Equals(target); }
        [IN(LINE)] public bool Equals(SobolRandom a) { return a._index == _index; }
        [IN(LINE)] public override string ToString() { return $"{nameof(SobolRandom)}({_index})"; }
        [IN(LINE)]
        public string ToString(string format, IFormatProvider formatProvider)
        {
            return $"{nameof(SobolRandom)}({_index.ToString(format, formatProvider)})";
        }
        #endregion
    }
}

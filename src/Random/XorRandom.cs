#if DISABLE_DEBUG
#undef DEBUG
#endif
using System;
using static DCFApixels.DataMath.InlineConsts;
using static DCFApixels.DataMath.DMRnd;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    /// <summary>Xorshift32. A zero state, including default(XorRandom), uses a fixed fallback seed on its next draw.</summary>
    [Serializable]
    public struct XorRandom :
        IRandom,
        IRandom4,
        IEquatable<XorRandom>,
        IFormattable
    {
        private uint _state;
        public uint State { [IN(LINE)] get { return _state; } [IN(LINE)] set { _state = value; } }

        #region Constructors
        [IN(LINE)]
        public XorRandom(int seed)
        {
            _state = unchecked((uint)seed);
        }
        [IN(LINE)]
        public XorRandom(uint seed)
        {
            _state = seed;
        }
        public static XorRandom AutoSeed()
        {
            return new XorRandom(NewAutoSeed());
        }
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
        [IN(LINE)] public uint NextUInt() => _state = NextXorShiftState(_state == 0u ? 0x6D2B79F5u : _state);
        [IN(LINE)] public uint NextUInt(uint max) => ScaleUInt(NextUInt(), 0u, max);
        [IN(LINE)] public uint NextUInt(uint min, uint max) => ScaleUInt(NextUInt(), min, max);

        [IN(LINE)] public uint2 NextUInt2() => new uint2(NextUInt(), NextUInt());
        [IN(LINE)] public uint2 NextUInt2(uint max) => ScaleUInt(NextUInt2(), 0u, max);
        [IN(LINE)] public uint2 NextUInt2(uint min, uint max) => ScaleUInt(NextUInt2(), min, max);
        [IN(LINE)] public uint2 NextUInt2(uint2 max) => ScaleUInt(NextUInt2(), 0u, max);
        [IN(LINE)] public uint2 NextUInt2(uint2 min, uint2 max) => ScaleUInt(NextUInt2(), min, max);

        [IN(LINE)] public uint3 NextUInt3() => new uint3(NextUInt(), NextUInt(), NextUInt());
        [IN(LINE)] public uint3 NextUInt3(uint max) => ScaleUInt(NextUInt3(), 0u, max);
        [IN(LINE)] public uint3 NextUInt3(uint min, uint max) => ScaleUInt(NextUInt3(), min, max);
        [IN(LINE)] public uint3 NextUInt3(uint3 max) => ScaleUInt(NextUInt3(), 0u, max);
        [IN(LINE)] public uint3 NextUInt3(uint3 min, uint3 max) => ScaleUInt(NextUInt3(), min, max);

        [IN(LINE)] public uint4 NextUInt4() => new uint4(NextUInt(), NextUInt(), NextUInt(), NextUInt());
        [IN(LINE)] public uint4 NextUInt4(uint max) => ScaleUInt(NextUInt4(), 0u, max);
        [IN(LINE)] public uint4 NextUInt4(uint min, uint max) => ScaleUInt(NextUInt4(), min, max);
        [IN(LINE)] public uint4 NextUInt4(uint4 max) => ScaleUInt(NextUInt4(), 0u, max);
        [IN(LINE)] public uint4 NextUInt4(uint4 min, uint4 max) => ScaleUInt(NextUInt4(), min, max);
        #endregion

        #region Long
        [IN(LINE)] public long NextLong() => unchecked((long)NextULong());
        [IN(LINE)] public long NextLong(long max) => ScaleLong(NextULong(), 0L, max, quasi: false);
        [IN(LINE)] public long NextLong(long min, long max) => ScaleLong(NextULong(), min, max, quasi: false);
        #endregion

        #region ULong
        [IN(LINE)] public ulong NextULong() => ((ulong)NextUInt() << 32) | NextUInt();
        [IN(LINE)] public ulong NextULong(ulong max) => ScaleULong(NextULong(), 0UL, max, quasi: false);
        [IN(LINE)] public ulong NextULong(ulong min, ulong max) => ScaleULong(NextULong(), min, max, quasi: false);
        #endregion

        #region Float
        [IN(LINE)] public float NextFloat() => Q32ToFloat(NextUInt());
        [IN(LINE)] public float NextFloat(float max) => ScaleFloat(NextFloat(), 0f, max);
        [IN(LINE)] public float NextFloat(float min, float max) => ScaleFloat(NextFloat(), min, max);

        [IN(LINE)] public float2 NextFloat2() => new float2(NextFloat(), NextFloat());
        [IN(LINE)] public float2 NextFloat2(float max) => ScaleFloat(NextFloat2(), 0f, max);
        [IN(LINE)] public float2 NextFloat2(float min, float max) => ScaleFloat(NextFloat2(), min, max);
        [IN(LINE)] public float2 NextFloat2(float2 max) => ScaleFloat(NextFloat2(), 0f, max);
        [IN(LINE)] public float2 NextFloat2(float2 min, float2 max) => ScaleFloat(NextFloat2(), min, max);

        [IN(LINE)] public float3 NextFloat3() => new float3(NextFloat(), NextFloat(), NextFloat());
        [IN(LINE)] public float3 NextFloat3(float max) => ScaleFloat(NextFloat3(), 0f, max);
        [IN(LINE)] public float3 NextFloat3(float min, float max) => ScaleFloat(NextFloat3(), min, max);
        [IN(LINE)] public float3 NextFloat3(float3 max) => ScaleFloat(NextFloat3(), 0f, max);
        [IN(LINE)] public float3 NextFloat3(float3 min, float3 max) => ScaleFloat(NextFloat3(), min, max);

        [IN(LINE)] public float4 NextFloat4() => new float4(NextFloat(), NextFloat(), NextFloat(), NextFloat());
        [IN(LINE)] public float4 NextFloat4(float max) => ScaleFloat(NextFloat4(), 0f, max);
        [IN(LINE)] public float4 NextFloat4(float min, float max) => ScaleFloat(NextFloat4(), min, max);
        [IN(LINE)] public float4 NextFloat4(float4 max) => ScaleFloat(NextFloat4(), 0f, max);
        [IN(LINE)] public float4 NextFloat4(float4 min, float4 max) => ScaleFloat(NextFloat4(), min, max);
        #endregion

        #region Double
        [IN(LINE)] public double NextDouble() => Q64ToDouble(NextULong());
        [IN(LINE)] public double NextDouble(double max) => ScaleDouble(NextDouble(), 0d, max);
        [IN(LINE)] public double NextDouble(double min, double max) => ScaleDouble(NextDouble(), min, max);

        [IN(LINE)] public double2 NextDouble2() => new double2(NextDouble(), NextDouble());
        [IN(LINE)] public double2 NextDouble2(double max) => ScaleDouble(NextDouble2(), 0d, max);
        [IN(LINE)] public double2 NextDouble2(double min, double max) => ScaleDouble(NextDouble2(), min, max);
        [IN(LINE)] public double2 NextDouble2(double2 max) => ScaleDouble(NextDouble2(), 0d, max);
        [IN(LINE)] public double2 NextDouble2(double2 min, double2 max) => ScaleDouble(NextDouble2(), min, max);

        [IN(LINE)] public double3 NextDouble3() => new double3(NextDouble(), NextDouble(), NextDouble());
        [IN(LINE)] public double3 NextDouble3(double max) => ScaleDouble(NextDouble3(), 0d, max);
        [IN(LINE)] public double3 NextDouble3(double min, double max) => ScaleDouble(NextDouble3(), min, max);
        [IN(LINE)] public double3 NextDouble3(double3 max) => ScaleDouble(NextDouble3(), 0d, max);
        [IN(LINE)] public double3 NextDouble3(double3 min, double3 max) => ScaleDouble(NextDouble3(), min, max);

        [IN(LINE)] public double4 NextDouble4() => new double4(NextDouble(), NextDouble(), NextDouble(), NextDouble());
        [IN(LINE)] public double4 NextDouble4(double max) => ScaleDouble(NextDouble4(), 0d, max);
        [IN(LINE)] public double4 NextDouble4(double min, double max) => ScaleDouble(NextDouble4(), min, max);
        [IN(LINE)] public double4 NextDouble4(double4 max) => ScaleDouble(NextDouble4(), 0d, max);
        [IN(LINE)] public double4 NextDouble4(double4 min, double4 max) => ScaleDouble(NextDouble4(), min, max);
        #endregion

        #region Other
        [IN(LINE)] public override int GetHashCode() => unchecked((int)_state);
        [IN(LINE)] public override bool Equals(object o) => o is XorRandom target && Equals(target);
        [IN(LINE)] public bool Equals(XorRandom a) => a._state == _state;
        [IN(LINE)] public override string ToString() => $"{nameof(XorRandom)}({_state})";
        [IN(LINE)]
        public string ToString(string format, IFormatProvider formatProvider)
        {
            return $"{nameof(XorRandom)}({_state.ToString(format, formatProvider)})";
        }
        #endregion
    }
}

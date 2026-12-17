using System;
using static DCFApixels.DataMath.InlineConsts;
using static DCFApixels.DataMath.DMRnd;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;
using q32 = System.UInt32;
using q64 = System.UInt64;

namespace DCFApixels.DataMath
{
    /// <summary>R sequence in one to four dimensions. Each draw advances one point.</summary>
    [Serializable]
    public struct QuasiRandom :
        IRandom,
        IRandom4,
        IEquatable<QuasiRandom>,
        IFormattable
    {
        #region Consts
        private const q32 Q32_MAX = q32.MaxValue;
        private const q64 Q64_MAX = q64.MaxValue;

        private const decimal G1 = 1.6180339887498948482045868383m;
        private const q32 X1_Q32 = (q32)(1m / G1 * Q32_MAX) + 1;
        private const q64 X1_Q64 = (q64)(1m / G1 * Q64_MAX) + 1;

        private const decimal G2 = 1.3247179572447460259609088563m;
        private const q32 X2_Q32 = (q32)(1m / G2 * Q32_MAX) + 1;
        private const q32 Y2_Q32 = (q32)(1m / (G2 * G2) * Q32_MAX) + 1;
        private const q64 X2_Q64 = (q64)(1m / G2 * Q64_MAX) + 1;
        private const q64 Y2_Q64 = (q64)(1m / (G2 * G2) * Q64_MAX) + 1;

        private const decimal G3 = 1.2207440846057594753616853503m;
        private const q32 X3_Q32 = (q32)(1m / G3 * Q32_MAX) + 1;
        private const q32 Y3_Q32 = (q32)(1m / (G3 * G3) * Q32_MAX) + 1;
        private const q32 Z3_Q32 = (q32)(1m / (G3 * G3 * G3) * Q32_MAX) + 1;
        private const q64 X3_Q64 = (q64)(1m / G3 * Q64_MAX) + 1;
        private const q64 Y3_Q64 = (q64)(1m / (G3 * G3) * Q64_MAX) + 1;
        private const q64 Z3_Q64 = (q64)(1m / (G3 * G3 * G3) * Q64_MAX) + 1;

        private const decimal G4 = 1.1673039782614186842560459007m;
        private const q32 X4_Q32 = (q32)(1m / G4 * Q32_MAX) + 1;
        private const q32 Y4_Q32 = (q32)(1m / (G4 * G4) * Q32_MAX) + 1;
        private const q32 Z4_Q32 = (q32)(1m / (G4 * G4 * G4) * Q32_MAX) + 1;
        private const q32 W4_Q32 = (q32)(1m / (G4 * G4 * G4 * G4) * Q32_MAX) + 1;
        private const q64 X4_Q64 = (q64)(1m / G4 * Q64_MAX) + 1;
        private const q64 Y4_Q64 = (q64)(1m / (G4 * G4) * Q64_MAX) + 1;
        private const q64 Z4_Q64 = (q64)(1m / (G4 * G4 * G4) * Q64_MAX) + 1;
        private const q64 W4_Q64 = (q64)(1m / (G4 * G4 * G4 * G4) * Q64_MAX) + 1;
        #endregion

        #region Math
        /*----------------------------------------------------------------------------------------------------------------*/

        [IN(LINE)]
        private readonly uint GetX1_Q32(uint state) => unchecked(X1_Q32 * state);
        [IN(LINE)]
        private readonly ulong GetX1_Q64(uint state) => unchecked(X1_Q64 * state);

        [IN(LINE)]
        private readonly float GetX1_F(uint state) => Q32ToFloat(GetX1_Q32(state));
        [IN(LINE)]
        private readonly double GetX1_D(uint state) => Q64ToDouble(GetX1_Q64(state));

        /*----------------------------------------------------------------------------------------------------------------*/

        [IN(LINE)]
        private readonly uint GetX2_Q32(uint state) => unchecked(X2_Q32 * state);
        [IN(LINE)]
        private readonly uint GetY2_Q32(uint state) => unchecked(Y2_Q32 * state);

        [IN(LINE)]
        private readonly ulong GetX2_Q64(uint state) => unchecked(X2_Q64 * state);
        [IN(LINE)]
        private readonly ulong GetY2_Q64(uint state) => unchecked(Y2_Q64 * state);

        [IN(LINE)]
        private readonly float GetX2_F(uint state) => Q32ToFloat(GetX2_Q32(state));
        [IN(LINE)]
        private readonly float GetY2_F(uint state) => Q32ToFloat(GetY2_Q32(state));

        [IN(LINE)]
        private readonly double GetX2_D(uint state) => Q64ToDouble(GetX2_Q64(state));
        [IN(LINE)]
        private readonly double GetY2_D(uint state) => Q64ToDouble(GetY2_Q64(state));

        /*----------------------------------------------------------------------------------------------------------------*/

        [IN(LINE)]
        private readonly uint GetX3_Q32(uint state) => unchecked(X3_Q32 * state);
        [IN(LINE)]
        private readonly uint GetY3_Q32(uint state) => unchecked(Y3_Q32 * state);
        [IN(LINE)]
        private readonly uint GetZ3_Q32(uint state) => unchecked(Z3_Q32 * state);

        [IN(LINE)]
        private readonly ulong GetX3_Q64(uint state) => unchecked(X3_Q64 * state);
        [IN(LINE)]
        private readonly ulong GetY3_Q64(uint state) => unchecked(Y3_Q64 * state);
        [IN(LINE)]
        private readonly ulong GetZ3_Q64(uint state) => unchecked(Z3_Q64 * state);

        [IN(LINE)]
        private readonly float GetX3_F(uint state) => Q32ToFloat(GetX3_Q32(state));
        [IN(LINE)]
        private readonly float GetY3_F(uint state) => Q32ToFloat(GetY3_Q32(state));
        [IN(LINE)]
        private readonly float GetZ3_F(uint state) => Q32ToFloat(GetZ3_Q32(state));

        [IN(LINE)]
        private readonly double GetX3_D(uint state) => Q64ToDouble(GetX3_Q64(state));
        [IN(LINE)]
        private readonly double GetY3_D(uint state) => Q64ToDouble(GetY3_Q64(state));
        [IN(LINE)]
        private readonly double GetZ3_D(uint state) => Q64ToDouble(GetZ3_Q64(state));

        /*----------------------------------------------------------------------------------------------------------------*/

        [IN(LINE)]
        private readonly uint GetX4_Q32(uint state) => unchecked(X4_Q32 * state);
        [IN(LINE)]
        private readonly uint GetY4_Q32(uint state) => unchecked(Y4_Q32 * state);
        [IN(LINE)]
        private readonly uint GetZ4_Q32(uint state) => unchecked(Z4_Q32 * state);
        [IN(LINE)]
        private readonly uint GetW4_Q32(uint state) => unchecked(W4_Q32 * state);

        [IN(LINE)]
        private readonly ulong GetX4_Q64(uint state) => unchecked(X4_Q64 * state);
        [IN(LINE)]
        private readonly ulong GetY4_Q64(uint state) => unchecked(Y4_Q64 * state);
        [IN(LINE)]
        private readonly ulong GetZ4_Q64(uint state) => unchecked(Z4_Q64 * state);
        [IN(LINE)]
        private readonly ulong GetW4_Q64(uint state) => unchecked(W4_Q64 * state);

        [IN(LINE)]
        private readonly float GetX4_F(uint state) => Q32ToFloat(GetX4_Q32(state));
        [IN(LINE)]
        private readonly float GetY4_F(uint state) => Q32ToFloat(GetY4_Q32(state));
        [IN(LINE)]
        private readonly float GetZ4_F(uint state) => Q32ToFloat(GetZ4_Q32(state));
        [IN(LINE)]
        private readonly float GetW4_F(uint state) => Q32ToFloat(GetW4_Q32(state));

        [IN(LINE)]
        private readonly double GetX4_D(uint state) => Q64ToDouble(GetX4_Q64(state));
        [IN(LINE)]
        private readonly double GetY4_D(uint state) => Q64ToDouble(GetY4_Q64(state));
        [IN(LINE)]
        private readonly double GetZ4_D(uint state) => Q64ToDouble(GetZ4_Q64(state));
        [IN(LINE)]
        private readonly double GetW4_D(uint state) => Q64ToDouble(GetW4_Q64(state));

        /*----------------------------------------------------------------------------------------------------------------*/
        #endregion

        private uint _state;
        public uint State { [IN(LINE)] get { return _state; } [IN(LINE)] set { _state = value; } }

        #region Constructors
        [IN(LINE)]
        public QuasiRandom(int seed)
        {
            _state = unchecked((uint)seed);
        }
        [IN(LINE)]
        public QuasiRandom(uint seed)
        {
            _state = seed;
        }
        public static QuasiRandom AutoSeed(uint offset = 0)
        {
            return new QuasiRandom(unchecked(NewAutoSeed() + offset));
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
        [IN(LINE)] public uint NextUInt() => GetX1_Q32(unchecked(++_state));
        [IN(LINE)] public uint NextUInt(uint max) => ScaleUInt(NextUInt(), 0u, max);
        [IN(LINE)] public uint NextUInt(uint min, uint max) => ScaleUInt(NextUInt(), min, max);

        [IN(LINE)]
        public uint2 NextUInt2()
        {
            uint index = unchecked(++_state);
            return new uint2(GetX2_Q32(index), GetY2_Q32(index));
        }
        [IN(LINE)] public uint2 NextUInt2(uint max) => ScaleUInt(NextUInt2(), 0u, max);
        [IN(LINE)] public uint2 NextUInt2(uint min, uint max) => ScaleUInt(NextUInt2(), min, max);
        [IN(LINE)] public uint2 NextUInt2(uint2 max) => ScaleUInt(NextUInt2(), 0u, max);
        [IN(LINE)] public uint2 NextUInt2(uint2 min, uint2 max) => ScaleUInt(NextUInt2(), min, max);

        [IN(LINE)]
        public uint3 NextUInt3()
        {
            uint index = unchecked(++_state);
            return new uint3(GetX3_Q32(index), GetY3_Q32(index), GetZ3_Q32(index));
        }
        [IN(LINE)] public uint3 NextUInt3(uint max) => ScaleUInt(NextUInt3(), 0u, max);
        [IN(LINE)] public uint3 NextUInt3(uint min, uint max) => ScaleUInt(NextUInt3(), min, max);
        [IN(LINE)] public uint3 NextUInt3(uint3 max) => ScaleUInt(NextUInt3(), 0u, max);
        [IN(LINE)] public uint3 NextUInt3(uint3 min, uint3 max) => ScaleUInt(NextUInt3(), min, max);

        [IN(LINE)]
        public uint4 NextUInt4()
        {
            uint index = unchecked(++_state);
            return new uint4(GetX4_Q32(index), GetY4_Q32(index), GetZ4_Q32(index), GetW4_Q32(index));
        }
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
        [IN(LINE)] public ulong NextULong() => GetX1_Q64(unchecked(++_state));
        [IN(LINE)] public ulong NextULong(ulong max) => ScaleULong(NextULong(), 0UL, max, quasi: true);
        [IN(LINE)] public ulong NextULong(ulong min, ulong max) => ScaleULong(NextULong(), min, max, quasi: true);
        #endregion

        #region Float
        [IN(LINE)] public float NextFloat() => GetX1_F(unchecked(++_state));
        [IN(LINE)] public float NextFloat(float max) => ScaleFloat(NextFloat(), 0f, max);
        [IN(LINE)] public float NextFloat(float min, float max) => ScaleFloat(NextFloat(), min, max);

        [IN(LINE)]
        public float2 NextFloat2()
        {
            uint index = unchecked(++_state);
            return new float2(GetX2_F(index), GetY2_F(index));
        }
        [IN(LINE)] public float2 NextFloat2(float max) => ScaleFloat(NextFloat2(), 0f, max);
        [IN(LINE)] public float2 NextFloat2(float min, float max) => ScaleFloat(NextFloat2(), min, max);
        [IN(LINE)] public float2 NextFloat2(float2 max) => ScaleFloat(NextFloat2(), 0f, max);
        [IN(LINE)] public float2 NextFloat2(float2 min, float2 max) => ScaleFloat(NextFloat2(), min, max);

        [IN(LINE)]
        public float3 NextFloat3()
        {
            uint index = unchecked(++_state);
            return new float3(GetX3_F(index), GetY3_F(index), GetZ3_F(index));
        }
        [IN(LINE)] public float3 NextFloat3(float max) => ScaleFloat(NextFloat3(), 0f, max);
        [IN(LINE)] public float3 NextFloat3(float min, float max) => ScaleFloat(NextFloat3(), min, max);
        [IN(LINE)] public float3 NextFloat3(float3 max) => ScaleFloat(NextFloat3(), 0f, max);
        [IN(LINE)] public float3 NextFloat3(float3 min, float3 max) => ScaleFloat(NextFloat3(), min, max);

        [IN(LINE)]
        public float4 NextFloat4()
        {
            uint index = unchecked(++_state);
            return new float4(GetX4_F(index), GetY4_F(index), GetZ4_F(index), GetW4_F(index));
        }
        [IN(LINE)] public float4 NextFloat4(float max) => ScaleFloat(NextFloat4(), 0f, max);
        [IN(LINE)] public float4 NextFloat4(float min, float max) => ScaleFloat(NextFloat4(), min, max);
        [IN(LINE)] public float4 NextFloat4(float4 max) => ScaleFloat(NextFloat4(), 0f, max);
        [IN(LINE)] public float4 NextFloat4(float4 min, float4 max) => ScaleFloat(NextFloat4(), min, max);
        #endregion

        #region Double
        [IN(LINE)] public double NextDouble() => GetX1_D(unchecked(++_state));
        [IN(LINE)] public double NextDouble(double max) => ScaleDouble(NextDouble(), 0d, max);
        [IN(LINE)] public double NextDouble(double min, double max) => ScaleDouble(NextDouble(), min, max);

        [IN(LINE)]
        public double2 NextDouble2()
        {
            uint index = unchecked(++_state);
            return new double2(GetX2_D(index), GetY2_D(index));
        }
        [IN(LINE)] public double2 NextDouble2(double max) => ScaleDouble(NextDouble2(), 0d, max);
        [IN(LINE)] public double2 NextDouble2(double min, double max) => ScaleDouble(NextDouble2(), min, max);
        [IN(LINE)] public double2 NextDouble2(double2 max) => ScaleDouble(NextDouble2(), 0d, max);
        [IN(LINE)] public double2 NextDouble2(double2 min, double2 max) => ScaleDouble(NextDouble2(), min, max);

        [IN(LINE)]
        public double3 NextDouble3()
        {
            uint index = unchecked(++_state);
            return new double3(GetX3_D(index), GetY3_D(index), GetZ3_D(index));
        }
        [IN(LINE)] public double3 NextDouble3(double max) => ScaleDouble(NextDouble3(), 0d, max);
        [IN(LINE)] public double3 NextDouble3(double min, double max) => ScaleDouble(NextDouble3(), min, max);
        [IN(LINE)] public double3 NextDouble3(double3 max) => ScaleDouble(NextDouble3(), 0d, max);
        [IN(LINE)] public double3 NextDouble3(double3 min, double3 max) => ScaleDouble(NextDouble3(), min, max);

        [IN(LINE)]
        public double4 NextDouble4()
        {
            uint index = unchecked(++_state);
            return new double4(GetX4_D(index), GetY4_D(index), GetZ4_D(index), GetW4_D(index));
        }
        [IN(LINE)] public double4 NextDouble4(double max) => ScaleDouble(NextDouble4(), 0d, max);
        [IN(LINE)] public double4 NextDouble4(double min, double max) => ScaleDouble(NextDouble4(), min, max);
        [IN(LINE)] public double4 NextDouble4(double4 max) => ScaleDouble(NextDouble4(), 0d, max);
        [IN(LINE)] public double4 NextDouble4(double4 min, double4 max) => ScaleDouble(NextDouble4(), min, max);
        #endregion

        #region Other
        [IN(LINE)] public override int GetHashCode() => unchecked((int)_state);
        [IN(LINE)] public override bool Equals(object o) => o is QuasiRandom target && Equals(target);
        [IN(LINE)] public bool Equals(QuasiRandom a) => a._state == _state;
        [IN(LINE)] public override string ToString() => $"{nameof(QuasiRandom)}({_state})";
        [IN(LINE)]
        public string ToString(string format, IFormatProvider formatProvider)
        {
            return $"{nameof(QuasiRandom)}({_state.ToString(format, formatProvider)})";
        }
        #endregion
    }
}

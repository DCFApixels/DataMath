namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        // Each column of A * B is A times the corresponding column of B.
        // The generated overloads reuse these matrix-vector products.
        public static int2 Mul(int2x2 a, int2 v) => a.c0 * v.x + a.c1 * v.y;
        public static int2 Mul(int2x3 a, int3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static int2 Mul(int2x4 a, int4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static int3 Mul(int3x2 a, int2 v) => a.c0 * v.x + a.c1 * v.y;
        public static int3 Mul(int3x3 a, int3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static int3 Mul(int3x4 a, int4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static int4 Mul(int4x2 a, int2 v) => a.c0 * v.x + a.c1 * v.y;
        public static int4 Mul(int4x3 a, int3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static int4 Mul(int4x4 a, int4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;

        public static uint2 Mul(uint2x2 a, uint2 v) => a.c0 * v.x + a.c1 * v.y;
        public static uint2 Mul(uint2x3 a, uint3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static uint2 Mul(uint2x4 a, uint4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static uint3 Mul(uint3x2 a, uint2 v) => a.c0 * v.x + a.c1 * v.y;
        public static uint3 Mul(uint3x3 a, uint3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static uint3 Mul(uint3x4 a, uint4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static uint4 Mul(uint4x2 a, uint2 v) => a.c0 * v.x + a.c1 * v.y;
        public static uint4 Mul(uint4x3 a, uint3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static uint4 Mul(uint4x4 a, uint4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;

        public static float2 Mul(float2x2 a, float2 v) => a.c0 * v.x + a.c1 * v.y;
        public static float2 Mul(float2x3 a, float3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static float2 Mul(float2x4 a, float4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static float3 Mul(float3x2 a, float2 v) => a.c0 * v.x + a.c1 * v.y;
        public static float3 Mul(float3x3 a, float3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static float3 Mul(float3x4 a, float4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static float4 Mul(float4x2 a, float2 v) => a.c0 * v.x + a.c1 * v.y;
        public static float4 Mul(float4x3 a, float3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static float4 Mul(float4x4 a, float4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;

        public static double2 Mul(double2x2 a, double2 v) => a.c0 * v.x + a.c1 * v.y;
        public static double2 Mul(double2x3 a, double3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static double2 Mul(double2x4 a, double4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static double3 Mul(double3x2 a, double2 v) => a.c0 * v.x + a.c1 * v.y;
        public static double3 Mul(double3x3 a, double3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static double3 Mul(double3x4 a, double4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
        public static double4 Mul(double4x2 a, double2 v) => a.c0 * v.x + a.c1 * v.y;
        public static double4 Mul(double4x3 a, double3 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z;
        public static double4 Mul(double4x4 a, double4 v) => a.c0 * v.x + a.c1 * v.y + a.c2 * v.z + a.c3 * v.w;
    }
}

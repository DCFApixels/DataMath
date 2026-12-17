#if UNITY_5_3_OR_NEWER
using UnityEngine;

namespace DCFApixels.DataMath
{
    public partial struct float4x4
    {
        public float4x4(Matrix4x4 m) : this(m.GetColumn(0), m.GetColumn(1), m.GetColumn(2), m.GetColumn(3)) { }

        // Matrix4x4 and float4x4 give operator * different meanings. Keep the boundary explicit.
        public static explicit operator float4x4(Matrix4x4 m) => new float4x4(m);
        public static explicit operator Matrix4x4(float4x4 m) => new Matrix4x4(m.c0, m.c1, m.c2, m.c3);
    }
}
#endif

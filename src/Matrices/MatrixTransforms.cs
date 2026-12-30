namespace DCFApixels.DataMath
{
    public partial struct float2x2
    {
        /// <summary>Copies only the upper-left 2x2 block.</summary>
        public float2x2(float2x3 m) : this(m.c0, m.c1) { }
        /// <summary>Copies only the upper-left 2x2 block.</summary>
        public float2x2(float3x3 m) : this(m.c0.xy, m.c1.xy) { }

        /// <summary>Counterclockwise rotation in radians for column vectors.</summary>
        public static float2x2 Rotate(float radians)
        {
            float c = DM.Cos(radians), s = DM.Sin(radians);
            return new float2x2(c, -s, s, c);
        }
    }

    public partial struct float2x3
    {
        public float2x3(float2x2 linear) : this(linear, float2.zero) { }
        public float2x3(float2x2 linear, float2 translation) : this(linear.c0, linear.c1, translation) { }

        public static float2x3 TRS(float2 translation, float radians, float2 scale)
        {
            var rotation = float2x2.Rotate(radians);
            return new float2x3(rotation.c0 * scale.x, rotation.c1 * scale.y, translation);
        }
    }

    public partial struct float3x3
    {
        /// <summary>Embeds a 2D linear transform with zero translation and homogeneous Z equal to one.</summary>
        public float3x3(float2x2 linear) : this(new float2x3(linear)) { }
        /// <summary>Copies only the upper-left 3x3 block, preserving scale and shear.</summary>
        public float3x3(float3x4 m) : this(m.c0, m.c1, m.c2) { }
        /// <summary>Copies only the upper-left 3x3 block, preserving scale and shear.</summary>
        public float3x3(float4x4 m) : this(m.upper3x3) { }

        public float3x3(quat rotation)
        {
            var q = DM.NormalizeSafe(rotation);
            c0 = q * float3.right;
            c1 = q * float3.up;
            c2 = q * float3.forward;
        }
    }

    public partial struct quat
    {
        /// <summary>Requires an orthonormal rotation matrix without scale or reflection.</summary>
        public quat(float3x3 rotation) : this(rotation.c0, rotation.c1, rotation.c2) { }
        /// <summary>Uses the upper-left 3x3 rotation. For scale or shear use DM.ExtractRotation.</summary>
        public quat(float3x4 m) : this(m.upper3x3) { }
        /// <summary>Uses the upper-left 3x3 rotation. For scale or shear use DM.ExtractRotation.</summary>
        public quat(float4x4 m) : this(m.upper3x3) { }
    }

    public partial struct float3x4
    {
        public float3x4(float3x3 linear) : this(linear, float3.zero) { }
        public float3x4(quat rotation) : this(rotation, float3.zero) { }

        public float3x4(float3x3 linear, float3 translation)
            : this(linear.c0, linear.c1, linear.c2, translation) { }

        public float3x4(quat rotation, float3 translation)
            : this(new float3x3(rotation), translation) { }

        public static float3x4 TRS(float3 translation, quat rotation, float3 scale)
            => TRS(translation, new float3x3(rotation), scale);

        public static float3x4 TRS(float3 translation, float3x3 rotation, float3 scale)
            => new float3x4(rotation.c0 * scale.x, rotation.c1 * scale.y, rotation.c2 * scale.z, translation);
    }

    public partial struct float4x4
    {
        public float4x4(float3x3 linear) : this(linear, float3.zero) { }
        public float4x4(quat rotation) : this(rotation, float3.zero) { }

        public float4x4(float3x4 affine)
            : this(new float4(affine.c0, 0f), new float4(affine.c1, 0f),
                   new float4(affine.c2, 0f), new float4(affine.c3, 1f)) { }

        public float4x4(float3x3 linear, float3 translation) : this(new float3x4(linear, translation)) { }
        public float4x4(quat rotation, float3 translation) : this(new float3x4(rotation, translation)) { }

        /// <summary>Applies scale, then rotation, then translation to a column vector.</summary>
        public static float4x4 TRS(float3 translation, quat rotation, float3 scale)
            => new float4x4(float3x4.TRS(translation, rotation, scale));

        public static float4x4 TRS(float3 translation, float3x3 rotation, float3 scale)
            => new float4x4(float3x4.TRS(translation, rotation, scale));
    }

    public static partial class DM
    {
        public static float2 TransformVector(float2x3 m, float2 v) => m.c0 * v.x + m.c1 * v.y;
        public static float2 TransformPoint(float2x3 m, float2 p) => TransformVector(m, p) + m.c2;
        public static float3 TransformVector(float3x4 m, float3 v) => m.c0 * v.x + m.c1 * v.y + m.c2 * v.z;
        public static float3 TransformPoint(float3x4 m, float3 p) => TransformVector(m, p) + m.c3;
        public static float3 TransformVector(float4x4 m, float3 v) => m.c0.xyz * v.x + m.c1.xyz * v.y + m.c2.xyz * v.z;

        /// <summary>Affine point transform, with no perspective divide. For projections use TryProjectPoint.</summary>
        public static float3 TransformPoint(float4x4 m, float3 p) => TransformVector(m, p) + m.c3.xyz;

        public static bool TryProjectPoint(float4x4 m, float3 p, out float3 projected)
        {
            float4 h = Mul(m, new float4(p, 1f));
            if (h.w != 0f && All(IsFinite(h)))
            {
                float3 result = h.xyz / h.w;
                if (All(IsFinite(result)))
                {
                    projected = result;
                    return true;
                }
            }
            projected = default;
            return false;
        }
    }
}

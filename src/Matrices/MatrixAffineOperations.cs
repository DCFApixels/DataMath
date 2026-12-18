using System;

namespace DCFApixels.DataMath
{
    public partial struct float3x3
    {
        /// <summary>Extends a 2D affine transform with the homogeneous row (0, 0, 1).</summary>
        public float3x3(float2x3 affine)
            : this(new float3(affine.c0, 0f), new float3(affine.c1, 0f), new float3(affine.c2, 1f)) { }
    }

    public partial struct double3x3
    {
        /// <summary>Extends a 2D affine transform with the homogeneous row (0, 0, 1).</summary>
        public double3x3(double2x3 affine)
            : this(new double3(affine.c0, 0d), new double3(affine.c1, 0d), new double3(affine.c2, 1d)) { }
    }

    public static partial class DM
    {
        /// <summary>Applies child first, then parent. Only the last column receives the parent translation.</summary>
        public static float2x3 ComposeAffine(float2x3 parent, float2x3 child)
            => new float2x3(TransformVector(parent, child.c0), TransformVector(parent, child.c1),
                TransformPoint(parent, child.c2));

        /// <inheritdoc cref="ComposeAffine(float2x3, float2x3)"/>
        public static double2x3 ComposeAffine(double2x3 parent, double2x3 child)
            => new double2x3(TransformVector(parent, child.c0), TransformVector(parent, child.c1),
                TransformPoint(parent, child.c2));

        /// <inheritdoc cref="ComposeAffine(float2x3, float2x3)"/>
        public static float3x4 ComposeAffine(float3x4 parent, float3x4 child)
            => new float3x4(TransformVector(parent, child.c0), TransformVector(parent, child.c1),
                TransformVector(parent, child.c2), TransformPoint(parent, child.c3));

        /// <inheritdoc cref="ComposeAffine(float2x3, float2x3)"/>
        public static double3x4 ComposeAffine(double3x4 parent, double3x4 child)
            => new double3x4(TransformVector(parent, child.c0), TransformVector(parent, child.c1),
                TransformVector(parent, child.c2), TransformPoint(parent, child.c3));

        /// <summary>Removes the last row of a finite 2D transform if it equals (0, 0, 1).
        /// A singular linear part is allowed. Returns false and zero for invalid input.</summary>
        public static bool TryCompactAffine(float3x3 m, out float2x3 compact)
        {
            bool ok = m.r2.Equals(new float3(0, 0, 1)) && IsFinite(m);
            compact = ok ? new float2x3(m.c0.xy, m.c1.xy, m.c2.xy) : default;
            return ok;
        }

        /// <inheritdoc cref="TryCompactAffine(float3x3, out float2x3)"/>
        public static bool TryCompactAffine(double3x3 m, out double2x3 compact)
        {
            bool ok = m.r2.Equals(new double3(0, 0, 1)) && IsFinite(m);
            compact = ok ? new double2x3(m.c0.xy, m.c1.xy, m.c2.xy) : default;
            return ok;
        }

        /// <summary>Removes the last row of a finite 3D transform if it equals (0, 0, 0, 1).
        /// A singular linear part is allowed. Returns false and zero for invalid input.</summary>
        public static bool TryCompactAffine(float4x4 m, out float3x4 compact)
        {
            bool ok = HasAffineRow(m) && IsFinite(m);
            compact = ok ? AffinePart(m) : default;
            return ok;
        }

        /// <inheritdoc cref="TryCompactAffine(float4x4, out float3x4)"/>
        public static bool TryCompactAffine(double4x4 m, out double3x4 compact)
        {
            bool ok = HasAffineRow(m) && IsFinite(m);
            compact = ok ? AffinePart(m) : default;
            return ok;
        }

        private static InvalidOperationException InvalidAffineMatrix()
            => new InvalidOperationException("Expected a finite transform with an affine last row.");

        /// <summary>Removes the homogeneous row. Throws InvalidOperationException for projective or non-finite data.</summary>
        public static float2x3 CompactAffine(float3x3 m)
            => TryCompactAffine(m, out var result) ? result : throw InvalidAffineMatrix();
        /// <inheritdoc cref="CompactAffine(float3x3)"/>
        public static double2x3 CompactAffine(double3x3 m)
            => TryCompactAffine(m, out var result) ? result : throw InvalidAffineMatrix();
        /// <inheritdoc cref="CompactAffine(float3x3)"/>
        public static float3x4 CompactAffine(float4x4 m)
            => TryCompactAffine(m, out var result) ? result : throw InvalidAffineMatrix();
        /// <inheritdoc cref="CompactAffine(float3x3)"/>
        public static double3x4 CompactAffine(double4x4 m)
            => TryCompactAffine(m, out var result) ? result : throw InvalidAffineMatrix();

        /// <summary>Inverts an affine transform including nonuniform scale, reflection and shear.
        /// Returns false and zero on singularity, non-finite data or overflow.</summary>
        public static bool TryInverseAffine(double2x3 m, out double2x3 inverse)
        {
            inverse = default;
            var linear = new double2x2(m.c0, m.c1);
            if (!All(IsFinite(m.c2)) || !TryInverse(linear, out var inv)) return false;

            // For x' = A*x + t the inverse translation is -A^-1*t. A balanced
            // solve can recover finite results when individual products overflow.
            var offset = -Mul(inv, m.c2);
            if (!All(IsFinite(offset)) && !TrySolve(linear, -m.c2, out offset)) return false;
            inverse = new double2x3(inv, offset);
            return true;
        }

        /// <inheritdoc cref="TryInverseAffine(double2x3, out double2x3)"/>
        public static bool TryInverseAffine(double3x4 m, out double3x4 inverse)
        {
            inverse = default;
            var linear = m.upper3x3;
            if (!All(IsFinite(m.c3)) || !TryInverse(linear, out var inv)) return false;
            var offset = -Mul(inv, m.c3);
            if (!All(IsFinite(offset)) && !TrySolve(linear, -m.c3, out offset)) return false;
            inverse = new double3x4(inv, offset);
            return true;
        }

        // Keep the inverse linear part in double precision until translation is known.
        /// <inheritdoc cref="TryInverseAffine(double2x3, out double2x3)"/>
        public static bool TryInverseAffine(float2x3 m, out float2x3 inverse)
        {
            bool ok = TryInverseAffine((double2x3)m, out var wide) &&
                All(wide >= -float.MaxValue) && All(wide <= float.MaxValue);
            inverse = ok ? (float2x3)wide : default;
            return ok;
        }

        /// <inheritdoc cref="TryInverseAffine(double2x3, out double2x3)"/>
        public static bool TryInverseAffine(float3x4 m, out float3x4 inverse)
        {
            bool ok = TryInverseAffine((double3x4)m, out var wide) &&
                All(wide >= -float.MaxValue) && All(wide <= float.MaxValue);
            inverse = ok ? (float3x4)wide : default;
            return ok;
        }

        /// <summary>Inverts a homogeneous 2D transform. Requires the last row (0, 0, 1).</summary>
        public static bool TryInverseAffine(float3x3 m, out float3x3 inverse)
        {
            inverse = default;
            if (!TryCompactAffine(m, out var compact) || !TryInverseAffine(compact, out var inv)) return false;
            inverse = new float3x3(inv);
            return true;
        }

        /// <inheritdoc cref="TryInverseAffine(float3x3, out float3x3)"/>
        public static bool TryInverseAffine(double3x3 m, out double3x3 inverse)
        {
            inverse = default;
            if (!TryCompactAffine(m, out var compact) || !TryInverseAffine(compact, out var inv)) return false;
            inverse = new double3x3(inv);
            return true;
        }

        /// <summary>Inverts a homogeneous 3D transform. Requires the last row (0, 0, 0, 1).</summary>
        public static bool TryInverseAffine(float4x4 m, out float4x4 inverse)
        {
            inverse = default;
            if (!TryCompactAffine(m, out var compact) || !TryInverseAffine(compact, out var inv)) return false;
            inverse = new float4x4(inv);
            return true;
        }

        /// <inheritdoc cref="TryInverseAffine(float4x4, out float4x4)"/>
        public static bool TryInverseAffine(double4x4 m, out double4x4 inverse)
        {
            inverse = default;
            if (!TryCompactAffine(m, out var compact) || !TryInverseAffine(compact, out var inv)) return false;
            inverse = new double4x4(inv);
            return true;
        }

        private static InvalidOperationException NoAffineInverse()
            => new InvalidOperationException("Expected an affine transform with a finite representable inverse.");

        /// <summary>Inverts a 2D affine transform. Throws InvalidOperationException on failure.</summary>
        public static float2x3 InverseAffine(float2x3 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();
        /// <inheritdoc cref="InverseAffine(float2x3)"/>
        public static double2x3 InverseAffine(double2x3 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();
        /// <inheritdoc cref="InverseAffine(float2x3)"/>
        public static float3x3 InverseAffine(float3x3 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();
        /// <inheritdoc cref="InverseAffine(float2x3)"/>
        public static double3x3 InverseAffine(double3x3 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();

        /// <summary>Inverts a 3D affine transform. Throws InvalidOperationException on failure.</summary>
        public static float3x4 InverseAffine(float3x4 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();
        /// <inheritdoc cref="InverseAffine(float3x4)"/>
        public static double3x4 InverseAffine(double3x4 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();
        /// <inheritdoc cref="InverseAffine(float3x4)"/>
        public static float4x4 InverseAffine(float4x4 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();
        /// <inheritdoc cref="InverseAffine(float3x4)"/>
        public static double4x4 InverseAffine(double4x4 m)
            => TryInverseAffine(m, out var result) ? result : throw NoAffineInverse();
    }
}

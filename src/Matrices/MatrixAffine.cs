using System;

namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        private static bool HasAffineRow(float4x4 m) => m.r3.Equals(new float4(0, 0, 0, 1));
        private static bool HasAffineRow(double4x4 m) => m.r3.Equals(new double4(0, 0, 0, 1));
        private static float3x4 AffinePart(float4x4 m) => new float3x4(m.upper3x3, m.translation);
        private static double3x4 AffinePart(double4x4 m) => new double3x4(m.upper3x3, m.translation);

        // Divide before taking a norm to keep squared components representable.
        private static bool ExtractAxis(ref double3 axis, out double length)
        {
            length = 0;
            double largest = CMax(Abs(axis));
            if (largest == 0) return false;
            axis /= largest;
            double norm = Length(axis);
            axis /= norm;
            length = largest * norm;
            return IsFinite(length);
        }

        /// <summary>
        /// Decomposes an affine transform. Reflection is assigned to the X scale.
        /// Tolerance bounds the absolute cosine between axes and must be in [0, 1).
        /// Returns false and default outputs for shear beyond tolerance, zero scale or non-finite data.
        /// </summary>
        public static bool TryDecomposeTRS(double3x4 m, out double3 translation, out double3x3 rotation,
            out double3 scale, double tolerance = 1e-12)
        {
            translation = default;
            rotation = default;
            scale = default;
            if (!(tolerance >= 0 && tolerance < 1) || !IsFinite(m)) return false;

            double3 x = m.c0, y = m.c1, z = m.c2;
            if (!ExtractAxis(ref x, out double sx) || !ExtractAxis(ref y, out double sy) ||
                !ExtractAxis(ref z, out double sz)) return false;
            if (Abs(Dot(x, y)) > tolerance || Abs(Dot(y, z)) > tolerance || Abs(Dot(z, x)) > tolerance)
                return false;
            double orientation = Dot(Cross(x, y), z);
            if (Abs(orientation) < 1d - tolerance) return false;
            if (orientation < 0d)
            {
                x = -x;
                sx = -sx;
            }

            // Remove any residual shear within tolerance from the returned rotation.
            z = Normalize(Cross(x, y));
            rotation = new double3x3(x, Cross(z, x), z);
            translation = m.translation;
            scale = new double3(sx, sy, sz);
            return true;
        }

        /// <summary>As above, returning a unit quaternion for single-precision transforms.</summary>
        public static bool TryDecomposeTRS(float3x4 m, out float3 translation, out quat rotation,
            out float3 scale, float tolerance = 1e-5f)
        {
            if (TryDecomposeTRS((double3x4)m, out _, out var basis, out var sizes, tolerance)
                && All(Abs(sizes) <= (double)float.MaxValue))
            {
                translation = m.translation;
                rotation = new quat((float3x3)basis);
                scale = (float3)sizes;
                return true;
            }
            translation = default;
            rotation = default;
            scale = default;
            return false;
        }

        /// <summary>Requires an affine last row (0, 0, 0, 1).</summary>
        public static bool TryDecomposeTRS(float4x4 m, out float3 translation, out quat rotation,
            out float3 scale, float tolerance = 1e-5f)
        {
            if (HasAffineRow(m))
                return TryDecomposeTRS(AffinePart(m), out translation, out rotation, out scale, tolerance);
            translation = default;
            rotation = default;
            scale = default;
            return false;
        }

        /// <summary>Requires an affine last row (0, 0, 0, 1).</summary>
        public static bool TryDecomposeTRS(double4x4 m, out double3 translation, out double3x3 rotation,
            out double3 scale, double tolerance = 1e-12)
        {
            if (HasAffineRow(m))
                return TryDecomposeTRS(AffinePart(m), out translation, out rotation, out scale, tolerance);
            translation = default;
            rotation = default;
            scale = default;
            return false;
        }

        /// <summary>Decomposes a 2D affine transform. The angle is in radians.</summary>
        public static bool TryDecomposeTRS(double2x3 m, out double2 translation, out double radians,
            out double2 scale, double tolerance = 1e-12)
        {
            var affine = new double3x4(new double3(m.c0, 0), new double3(m.c1, 0),
                double3.forward, new double3(m.c2, 0));
            if (TryDecomposeTRS(affine, out _, out var basis, out var sizes, tolerance))
            {
                translation = m.translation;
                radians = Atan2(basis.m10, basis.m00);
                scale = sizes.xy;
                return true;
            }
            translation = default;
            radians = default;
            scale = default;
            return false;
        }

        /// <summary>Decomposes a 2D affine transform. The angle is in radians.</summary>
        public static bool TryDecomposeTRS(float2x3 m, out float2 translation, out float radians,
            out float2 scale, float tolerance = 1e-5f)
        {
            if (TryDecomposeTRS((double2x3)m, out _, out var angle, out var sizes, tolerance)
                && All(Abs(sizes) <= (double)float.MaxValue))
            {
                translation = m.translation;
                radians = (float)angle;
                scale = (float2)sizes;
                return true;
            }
            translation = default;
            radians = default;
            scale = default;
            return false;
        }

        /// <summary>Fast inverse for an affine transform with orthonormal columns. This precondition is unchecked.</summary>
        public static float2x3 FastInverse(float2x3 m)
        {
            var inverse = Transpose(new float2x2(m.c0, m.c1));
            return new float2x3(inverse, -Mul(inverse, m.c2));
        }

        /// <inheritdoc cref="FastInverse(float2x3)"/>
        public static float3x4 FastInverse(float3x4 m)
        {
            var inverse = Transpose(m.upper3x3);
            return new float3x4(inverse, -Mul(inverse, m.c3));
        }

        /// <inheritdoc cref="FastInverse(float2x3)"/>
        public static float4x4 FastInverse(float4x4 m) => new float4x4(FastInverse(AffinePart(m)));

        // Solve A^T n' = n directly, even when forming the inverse would overflow.
        /// <summary>Applies the inverse transpose without normalizing. Returns false and zero on failure.</summary>
        public static bool TryTransformNormal(float2x2 m, float2 normal, out float2 result)
            => TrySolve(Transpose(m), normal, out result);

        /// <inheritdoc cref="TryTransformNormal(float2x2, float2, out float2)"/>
        public static bool TryTransformNormal(float2x3 m, float2 normal, out float2 result)
        {
            result = default;
            return All(IsFinite(m.c2)) && TryTransformNormal(new float2x2(m.c0, m.c1), normal, out result);
        }

        /// <inheritdoc cref="TryTransformNormal(float2x2, float2, out float2)"/>
        public static bool TryTransformNormal(float3x3 m, float3 normal, out float3 result)
            => TrySolve(Transpose(m), normal, out result);

        /// <inheritdoc cref="TryTransformNormal(float2x2, float2, out float2)"/>
        public static bool TryTransformNormal(float3x4 m, float3 normal, out float3 result)
        {
            result = default;
            return All(IsFinite(m.c3)) && TryTransformNormal(m.upper3x3, normal, out result);
        }

        /// <summary>Requires an affine last row. Applies the inverse transpose without normalizing.</summary>
        public static bool TryTransformNormal(float4x4 m, float3 normal, out float3 result)
        {
            result = default;
            return HasAffineRow(m) && TryTransformNormal(AffinePart(m), normal, out result);
        }

        private static InvalidOperationException InvalidNormalTransform()
            => new InvalidOperationException("A finite normal and an invertible affine map with a finite result are required.");

        /// <summary>Applies the inverse transpose without normalizing. Throws InvalidOperationException on failure.</summary>
        public static float2 TransformNormal(float2x2 m, float2 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(float2x2, float2)"/>
        public static float2 TransformNormal(float2x3 m, float2 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(float2x2, float2)"/>
        public static float3 TransformNormal(float3x3 m, float3 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(float2x2, float2)"/>
        public static float3 TransformNormal(float3x4 m, float3 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(float2x2, float2)"/>
        public static float3 TransformNormal(float4x4 m, float3 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <summary>Fast inverse for an affine transform with orthonormal columns. This precondition is unchecked.</summary>
        public static double2x3 FastInverse(double2x3 m)
        {
            var inverse = Transpose(new double2x2(m.c0, m.c1));
            return new double2x3(inverse, -Mul(inverse, m.c2));
        }

        /// <inheritdoc cref="FastInverse(double2x3)"/>
        public static double3x4 FastInverse(double3x4 m)
        {
            var inverse = Transpose(m.upper3x3);
            return new double3x4(inverse, -Mul(inverse, m.c3));
        }

        /// <inheritdoc cref="FastInverse(double2x3)"/>
        public static double4x4 FastInverse(double4x4 m) => new double4x4(FastInverse(AffinePart(m)));

        // Solve A^T n' = n directly, even when forming the inverse would overflow.
        /// <summary>Applies the inverse transpose without normalizing. Returns false and zero on failure.</summary>
        public static bool TryTransformNormal(double2x2 m, double2 normal, out double2 result)
            => TrySolve(Transpose(m), normal, out result);

        /// <inheritdoc cref="TryTransformNormal(double2x2, double2, out double2)"/>
        public static bool TryTransformNormal(double2x3 m, double2 normal, out double2 result)
        {
            result = default;
            return All(IsFinite(m.c2)) && TryTransformNormal(new double2x2(m.c0, m.c1), normal, out result);
        }

        /// <inheritdoc cref="TryTransformNormal(double2x2, double2, out double2)"/>
        public static bool TryTransformNormal(double3x3 m, double3 normal, out double3 result)
            => TrySolve(Transpose(m), normal, out result);

        /// <inheritdoc cref="TryTransformNormal(double2x2, double2, out double2)"/>
        public static bool TryTransformNormal(double3x4 m, double3 normal, out double3 result)
        {
            result = default;
            return All(IsFinite(m.c3)) && TryTransformNormal(m.upper3x3, normal, out result);
        }

        /// <summary>Requires an affine last row. Applies the inverse transpose without normalizing.</summary>
        public static bool TryTransformNormal(double4x4 m, double3 normal, out double3 result)
        {
            result = default;
            return HasAffineRow(m) && TryTransformNormal(AffinePart(m), normal, out result);
        }

        /// <summary>Applies the inverse transpose without normalizing. Throws InvalidOperationException on failure.</summary>
        public static double2 TransformNormal(double2x2 m, double2 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(double2x2, double2)"/>
        public static double2 TransformNormal(double2x3 m, double2 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(double2x2, double2)"/>
        public static double3 TransformNormal(double3x3 m, double3 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(double2x2, double2)"/>
        public static double3 TransformNormal(double3x4 m, double3 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();

        /// <inheritdoc cref="TransformNormal(double2x2, double2)"/>
        public static double3 TransformNormal(double4x4 m, double3 normal)
            => TryTransformNormal(m, normal, out var result) ? result : throw InvalidNormalTransform();
    }
}

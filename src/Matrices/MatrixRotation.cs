using System;

namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        // Nearest proper rotation (orthogonal Procrustes). Rebuild the last
        // axis on both sides so any reflection is assigned to the direction
        // with least stretch. A rank-two input also determines this rotation.
        private static bool NearestRotation(double3x3 linear, double tolerance, out double3x3 rotation)
        {
            rotation = default;
            if (!FactorSvd(linear, out var u, out var s, out var v, out _) ||
                s.y <= tolerance * s.x) return false;
            var left = u.upper3x3;
            var right = v.upper3x3;
            left.c2 = Cross(left.c0, left.c1);
            right.c2 = Cross(right.c0, right.c1);
            rotation = Mul(left, Transpose(right));
            return true;
        }

        /// <summary>Returns the nearest proper rotation in Frobenius norm, allowing scale and shear.
        /// Requires two independent axes. On failure returns false and a zero matrix.</summary>
        public static bool TryExtractRotation(double3x3 m, out double3x3 rotation)
            => NearestRotation(m, 1e-12, out rotation);

        /// <summary>Returns the nearest proper rotation as a unit quaternion.
        /// Requires two independent axes. On failure returns false and a zero quaternion.</summary>
        public static bool TryExtractRotation(float3x3 m, out quat rotation)
        {
            bool ok = NearestRotation(m, 1e-5, out var basis);
            rotation = ok ? new quat((float3x3)basis) : default;
            return ok;
        }

        /// <summary>Extracts the rotation from the linear part of a finite affine transform.</summary>
        public static bool TryExtractRotation(double3x4 m, out double3x3 rotation)
        {
            rotation = default;
            return All(IsFinite(m.c3)) && TryExtractRotation(m.upper3x3, out rotation);
        }

        /// <inheritdoc cref="TryExtractRotation(double3x4, out double3x3)"/>
        public static bool TryExtractRotation(float3x4 m, out quat rotation)
        {
            rotation = default;
            return All(IsFinite(m.c3)) && TryExtractRotation(m.upper3x3, out rotation);
        }

        /// <summary>Requires the last row (0, 0, 0, 1) and finite affine data.</summary>
        public static bool TryExtractRotation(double4x4 m, out double3x3 rotation)
        {
            rotation = default;
            return HasAffineRow(m) && TryExtractRotation(AffinePart(m), out rotation);
        }

        /// <inheritdoc cref="TryExtractRotation(double4x4, out double3x3)"/>
        public static bool TryExtractRotation(float4x4 m, out quat rotation)
        {
            rotation = default;
            return HasAffineRow(m) && TryExtractRotation(AffinePart(m), out rotation);
        }

        private static InvalidOperationException InvalidRotationMatrix()
            => new InvalidOperationException("Expected a finite affine transform with at least two independent axes.");

        public static double3x3 ExtractRotation(double3x3 m)
            => TryExtractRotation(m, out var rotation) ? rotation : throw InvalidRotationMatrix();
        public static double3x3 ExtractRotation(double3x4 m)
            => TryExtractRotation(m, out var rotation) ? rotation : throw InvalidRotationMatrix();
        public static double3x3 ExtractRotation(double4x4 m)
            => TryExtractRotation(m, out var rotation) ? rotation : throw InvalidRotationMatrix();
        public static quat ExtractRotation(float3x3 m)
            => TryExtractRotation(m, out var rotation) ? rotation : throw InvalidRotationMatrix();
        public static quat ExtractRotation(float3x4 m)
            => TryExtractRotation(m, out var rotation) ? rotation : throw InvalidRotationMatrix();
        public static quat ExtractRotation(float4x4 m)
            => TryExtractRotation(m, out var rotation) ? rotation : throw InvalidRotationMatrix();
    }
}

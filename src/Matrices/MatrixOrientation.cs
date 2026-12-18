using System;

namespace DCFApixels.DataMath
{
    public static partial class DM
    {
        internal static bool TryUnitDirection(double3 value, out double3 direction)
        {
            direction = default;
            if (!All(IsFinite(value))) return false;
            // Scale before taking length to support very large and very small finite vectors.
            double scale = CMax(Abs(value));
            if (scale == 0) return false;
            direction = Normalize(value / scale);
            return true;
        }

        /// <summary>
        /// Builds a right-handed frame. Cross(tangent, bitangent) is the normalized input.
        /// Returns false and two zero vectors for a zero or non-finite normal.
        /// </summary>
        public static bool TryOrthonormalBasis(double3 normal, out double3 tangent, out double3 bitangent)
        {
            tangent = bitangent = default;
            if (!TryUnitDirection(normal, out var n)) return false;

            // Choose the less aligned axis, keeping the length of the cross product at least 1/sqrt(2).
            var seed = Math.Abs(n.y) <= Math.Abs(n.z) ? double3.up : double3.forward;
            tangent = Normalize(Cross(seed, n));
            bitangent = Cross(n, tangent);
            return true;
        }

        /// <inheritdoc cref="TryOrthonormalBasis(double3, out double3, out double3)"/>
        public static bool TryOrthonormalBasis(float3 normal, out float3 tangent, out float3 bitangent)
        {
            bool valid = TryOrthonormalBasis((double3)normal, out var t, out var b);
            tangent = (float3)t;
            bitangent = (float3)b;
            return valid;
        }

        /// <summary>Builds a right-handed frame from any finite nonzero normal.</summary>
        /// <exception cref="ArgumentException">The normal is zero or non-finite.</exception>
        public static void OrthonormalBasis(double3 normal, out double3 tangent, out double3 bitangent)
        {
            if (!TryOrthonormalBasis(normal, out tangent, out bitangent))
                throw new ArgumentException("Expected a finite, nonzero normal.", nameof(normal));
        }

        /// <summary>Builds a right-handed frame from any finite nonzero normal.</summary>
        /// <exception cref="ArgumentException">The normal is zero or non-finite.</exception>
        public static void OrthonormalBasis(float3 normal, out float3 tangent, out float3 bitangent)
        {
            if (!TryOrthonormalBasis(normal, out tangent, out bitangent))
                throw new ArgumentException("Expected a finite, nonzero normal.", nameof(normal));
        }
    }

    public partial struct double3x3
    {
        /// <summary>Aligns local +Z with forward. Returns false and zero for invalid or parallel directions.</summary>
        public static bool TryLookRotation(double3 forward, double3 up, out double3x3 rotation)
        {
            rotation = default;
            if (!DM.TryUnitDirection(forward, out var z) || !DM.TryUnitDirection(up, out var upUnit)) return false;
            var right = DM.Cross(upUnit, z);
            if (DM.LengthSq(right) <= 1e-24) return false;

            // Cross again to remove any error along Z before normalizing nearly parallel inputs.
            var y = DM.Normalize(DM.Cross(z, right));
            rotation = new double3x3(DM.Cross(y, z), y, z);
            return true;
        }

        public static bool TryLookRotation(double3 forward, out double3x3 rotation)
            => TryLookRotation(forward, double3.up, out rotation);

        /// <summary>Aligns local +Z with forward, or returns the identity transform on failure.</summary>
        public static double3x3 LookRotationSafe(double3 forward, double3 up)
            => TryLookRotation(forward, up, out var rotation) ? rotation : identity;

        public static double3x3 LookRotationSafe(double3 forward) => LookRotationSafe(forward, double3.up);
    }

    public partial struct double3x4
    {
        /// <summary>Aligns local +Z with forward. Returns false and zero for invalid or parallel directions.</summary>
        public static bool TryLookRotation(double3 forward, double3 up, out double3x4 rotation)
        {
            bool valid = double3x3.TryLookRotation(forward, up, out var basis);
            rotation = valid ? new double3x4(basis, double3.zero) : default;
            return valid;
        }

        public static bool TryLookRotation(double3 forward, out double3x4 rotation)
            => TryLookRotation(forward, double3.up, out rotation);

        /// <summary>Aligns local +Z with forward, or returns the identity transform on failure.</summary>
        public static double3x4 LookRotationSafe(double3 forward, double3 up)
            => new double3x4(double3x3.LookRotationSafe(forward, up), double3.zero);

        public static double3x4 LookRotationSafe(double3 forward) => LookRotationSafe(forward, double3.up);
    }

    public partial struct double4x4
    {
        /// <summary>Aligns local +Z with forward. Returns false and zero for invalid or parallel directions.</summary>
        public static bool TryLookRotation(double3 forward, double3 up, out double4x4 rotation)
        {
            bool valid = double3x3.TryLookRotation(forward, up, out var basis);
            rotation = valid ? new double4x4(basis, double3.zero) : default;
            return valid;
        }

        public static bool TryLookRotation(double3 forward, out double4x4 rotation)
            => TryLookRotation(forward, double3.up, out rotation);

        /// <summary>Aligns local +Z with forward, or returns the identity transform on failure.</summary>
        public static double4x4 LookRotationSafe(double3 forward, double3 up)
            => new double4x4(double3x3.LookRotationSafe(forward, up), double3.zero);

        public static double4x4 LookRotationSafe(double3 forward) => LookRotationSafe(forward, double3.up);
    }

    public partial struct float3x3
    {
        /// <summary>Aligns local +Z with forward. Returns false and zero for invalid or parallel directions.</summary>
        public static bool TryLookRotation(float3 forward, float3 up, out float3x3 rotation)
        {
            bool valid = double3x3.TryLookRotation(forward, up, out var basis);
            rotation = (float3x3)basis;
            return valid;
        }

        public static bool TryLookRotation(float3 forward, out float3x3 rotation)
            => TryLookRotation(forward, float3.up, out rotation);

        /// <summary>Aligns local +Z with forward, or returns the identity transform on failure.</summary>
        public static float3x3 LookRotationSafe(float3 forward, float3 up)
            => TryLookRotation(forward, up, out var rotation) ? rotation : identity;

        public static float3x3 LookRotationSafe(float3 forward) => LookRotationSafe(forward, float3.up);
    }

    public partial struct float3x4
    {
        /// <summary>Aligns local +Z with forward. Returns false and zero for invalid or parallel directions.</summary>
        public static bool TryLookRotation(float3 forward, float3 up, out float3x4 rotation)
        {
            bool valid = float3x3.TryLookRotation(forward, up, out var basis);
            rotation = valid ? new float3x4(basis, float3.zero) : default;
            return valid;
        }

        public static bool TryLookRotation(float3 forward, out float3x4 rotation)
            => TryLookRotation(forward, float3.up, out rotation);

        /// <summary>Aligns local +Z with forward, or returns the identity transform on failure.</summary>
        public static float3x4 LookRotationSafe(float3 forward, float3 up)
            => new float3x4(float3x3.LookRotationSafe(forward, up), float3.zero);

        public static float3x4 LookRotationSafe(float3 forward) => LookRotationSafe(forward, float3.up);
    }

    public partial struct float4x4
    {
        /// <summary>Aligns local +Z with forward. Returns false and zero for invalid or parallel directions.</summary>
        public static bool TryLookRotation(float3 forward, float3 up, out float4x4 rotation)
        {
            bool valid = float3x3.TryLookRotation(forward, up, out var basis);
            rotation = valid ? new float4x4(basis, float3.zero) : default;
            return valid;
        }

        public static bool TryLookRotation(float3 forward, out float4x4 rotation)
            => TryLookRotation(forward, float3.up, out rotation);

        /// <summary>Aligns local +Z with forward, or returns the identity transform on failure.</summary>
        public static float4x4 LookRotationSafe(float3 forward, float3 up)
            => new float4x4(float3x3.LookRotationSafe(forward, up), float3.zero);

        public static float4x4 LookRotationSafe(float3 forward) => LookRotationSafe(forward, float3.up);
    }
}

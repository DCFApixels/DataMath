using System;

namespace DCFApixels.DataMath
{
    /// <summary>Camera space looks along +Z for Left and -Z for Right.</summary>
    public enum Handedness { Left, Right }

    /// <summary>Normalized depth at the near and far planes, after dividing by W.</summary>
    public enum DepthRange { ZeroToOne, NegativeOneToOne }

    public partial struct double4x4
    {
        /// <summary>World-to-view matrix. The eye maps to zero and the target lies on the viewing axis.</summary>
        public static double4x4 LookAt(double3 eye, double3 target, double3 up, Handedness handedness = Handedness.Left)
        {
            var basis = CameraBasis(eye, target, up, handedness);
            double3 x = basis.c0, y = basis.c1, z = basis.c2;
            var offset = new double3(-DM.Dot(x, eye), -DM.Dot(y, eye), -DM.Dot(z, eye));
            if (!DM.All(DM.IsFinite(offset))) throw new ArgumentOutOfRangeException(nameof(eye));
            return new double4x4(
                x.x, x.y, x.z, offset.x,
                y.x, y.y, y.z, offset.y,
                z.x, z.y, z.z, offset.z,
                0, 0, 0, 1);
        }

        /// <summary>Camera-to-world pose. Inverse of LookAt, with the eye as translation.</summary>
        public static double4x4 LookAtTransform(double3 eye, double3 target, double3 up, Handedness handedness = Handedness.Left)
            => new double4x4(CameraBasis(eye, target, up, handedness), eye);

        private static double3x3 CameraBasis(double3 eye, double3 target, double3 up, Handedness handedness)
        {
            if (!DM.All(DM.IsFinite(eye))) throw new ArgumentOutOfRangeException(nameof(eye));
            if (!DM.All(DM.IsFinite(target))) throw new ArgumentOutOfRangeException(nameof(target));
            var direction = target - eye;
            if (!DM.All(DM.IsFinite(direction))) direction = target * 0.5 - eye * 0.5;
            return ViewBasis(direction, up, handedness, nameof(target));
        }

        internal static double3x3 ViewBasis(double3 direction, double3 up, Handedness handedness, string directionParam)
        {
            if (double3x3.TryLookRotation(ViewSign(handedness) * direction, up, out var basis)) return basis;
            if (!DM.All(DM.IsFinite(direction)) || direction.Equals(double3.zero))
                throw new ArgumentException("Expected a finite, nonzero camera direction.", directionParam);
            throw new ArgumentException("Expected a finite, nonzero up vector not parallel to the viewing axis.", nameof(up));
        }

        private static double ViewSign(Handedness handedness) => handedness switch
        {
            Handedness.Left => 1d,
            Handedness.Right => -1d,
            _ => throw new ArgumentOutOfRangeException(nameof(handedness))
        };

        /// <summary>Vertical field of view in radians. Aspect is width divided by height.</summary>
        public static double4x4 Perspective(double verticalFov, double aspect, double near, double far,
            Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
        {
            if (!(verticalFov > 0 && verticalFov < Math.PI)) throw new ArgumentOutOfRangeException(nameof(verticalFov));
            if (!(aspect > 0) || !DM.IsFinite(aspect)) throw new ArgumentOutOfRangeException(nameof(aspect));
            double y = 1 / Math.Tan(verticalFov * 0.5);
            return Projection(y / aspect, y, 0, 0, near, far, true, handedness, depthRange);
        }

        /// <summary>Frustum edges are measured at the near plane. Both distances must be positive.</summary>
        public static double4x4 PerspectiveOffCenter(double left, double right, double bottom, double top,
            double near, double far, Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
            => OffCenter(left, right, bottom, top, near, far, true, handedness, depthRange);

        /// <summary>Centered orthographic box. Near and far are signed distances along the viewing direction.</summary>
        public static double4x4 Orthographic(double width, double height, double near, double far,
            Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
        {
            if (!(width > 0) || !DM.IsFinite(width)) throw new ArgumentOutOfRangeException(nameof(width));
            if (!(height > 0) || !DM.IsFinite(height)) throw new ArgumentOutOfRangeException(nameof(height));
            return Projection(2 / width, 2 / height, 0, 0, near, far, false, handedness, depthRange);
        }

        public static double4x4 OrthographicOffCenter(double left, double right, double bottom, double top,
            double near, double far, Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
            => OffCenter(left, right, bottom, top, near, far, false, handedness, depthRange);

        private static double4x4 OffCenter(double left, double right, double bottom, double top,
            double near, double far, bool perspective, Handedness handedness, DepthRange depthRange)
        {
            if (!DM.IsFinite(left)) throw new ArgumentOutOfRangeException(nameof(left));
            if (!DM.IsFinite(right) || right <= left) throw new ArgumentOutOfRangeException(nameof(right));
            if (!DM.IsFinite(bottom)) throw new ArgumentOutOfRangeException(nameof(bottom));
            if (!DM.IsFinite(top) || top <= bottom) throw new ArgumentOutOfRangeException(nameof(top));

            double halfWidth = right * 0.5 - left * 0.5;
            double halfHeight = top * 0.5 - bottom * 0.5;
            double scale = perspective ? near : 1;
            return Projection(scale / halfWidth, scale / halfHeight,
                -(right * 0.5 + left * 0.5) / halfWidth, -(top * 0.5 + bottom * 0.5) / halfHeight,
                near, far, perspective, handedness, depthRange);
        }

        private static double4x4 Projection(double sx, double sy, double ox, double oy,
            double near, double far, bool perspective, Handedness handedness, DepthRange depthRange)
        {
            if (!DM.IsFinite(near) || (perspective && near <= 0)) throw new ArgumentOutOfRangeException(nameof(near));
            if (!DM.IsFinite(far) || far <= near) throw new ArgumentOutOfRangeException(nameof(far));

            double sign = ViewSign(handedness);
            double low = depthRange switch
            {
                DepthRange.ZeroToOne => 0d,
                DepthRange.NegativeOneToOne => -1d,
                _ => throw new ArgumentOutOfRangeException(nameof(depthRange))
            };

            // Let d = sign * z. Map d = near to low, d = far to 1 after the perspective divide.
            if (perspective)
            {
                double slope = 1 + (1 - low) * (near / (far - near));
                double offset = -(1 - low) * near * (far / (far - near));
                CheckProjection(sx, sy, slope, offset, true);
                return new double4x4(
                    sx, 0, sign * ox, 0,
                    0, sy, sign * oy, 0,
                    0, 0, sign * slope, offset,
                    0, 0, sign, 0);
            }
            else
            {
                double slope = ((1 - low) * 0.5) / (far * 0.5 - near * 0.5);
                double offset = low - near * slope;
                CheckProjection(sx, sy, slope, offset, false);
                return new double4x4(
                    sx, 0, 0, ox,
                    0, sy, 0, oy,
                    0, 0, sign * slope, offset,
                    0, 0, 0, 1);
            }
        }

        internal static void CheckProjection(double sx, double sy, double slope, double offset, bool perspective)
        {
            if (sx == 0 || sy == 0 || slope == 0 || (perspective && offset == 0)
                || !DM.IsFinite(sx) || !DM.IsFinite(sy) || !DM.IsFinite(slope) || !DM.IsFinite(offset))
                throw new ArgumentException("Projection coefficients exceed the representable range.");
        }
    }

    public partial struct float4x4
    {
        /// <summary>Transforms world coordinates to camera space. The default viewing direction is +Z.</summary>
        public static float4x4 LookAt(float3 eye, float3 target, float3 up, Handedness handedness = Handedness.Left)
        {
            var view = (float4x4)double4x4.LookAt(eye, target, up, handedness);
            if (!DM.All(DM.IsFinite(view.c3))) throw new ArgumentOutOfRangeException(nameof(eye));
            return view;
        }

        /// <summary>Camera-to-world pose. Inverse of LookAt, with the eye as translation.</summary>
        public static float4x4 LookAtTransform(float3 eye, float3 target, float3 up, Handedness handedness = Handedness.Left)
            => (float4x4)double4x4.LookAtTransform(eye, target, up, handedness);

        /// <summary>Vertical field of view in radians. Aspect is width divided by height.</summary>
        public static float4x4 Perspective(float verticalFov, float aspect, float near, float far,
            Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
            => Projection(double4x4.Perspective(verticalFov, aspect, near, far, handedness, depthRange));

        public static float4x4 PerspectiveOffCenter(float left, float right, float bottom, float top,
            float near, float far, Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
            => Projection(double4x4.PerspectiveOffCenter(left, right, bottom, top, near, far, handedness, depthRange));

        public static float4x4 Orthographic(float width, float height, float near, float far,
            Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
            => Projection(double4x4.Orthographic(width, height, near, far, handedness, depthRange));

        public static float4x4 OrthographicOffCenter(float left, float right, float bottom, float top,
            float near, float far, Handedness handedness = Handedness.Left, DepthRange depthRange = DepthRange.ZeroToOne)
            => Projection(double4x4.OrthographicOffCenter(left, right, bottom, top, near, far, handedness, depthRange));

        private static float4x4 Projection(double4x4 matrix)
        {
            var m = (float4x4)matrix;
            double4x4.CheckProjection(m.m00, m.m11, m.m22, m.m23, m.m33 == 0f);
            return m;
        }
    }

    public static partial class DM
    {
        public static bool TryProjectPoint(double4x4 m, double3 p, out double3 projected)
        {
            double4 h = Mul(m, new double4(p, 1d));
            if (h.w != 0 && All(IsFinite(h)))
            {
                double3 result = h.xyz / h.w;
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

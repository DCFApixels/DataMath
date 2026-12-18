using System;

namespace DCFApixels.DataMath
{
    // Angles in radians. Rotation matrices act on column vectors.
    public partial struct double3x3
    {
        public static double3x3 RotateX(double radians)
        {
            double s = Math.Sin(radians), c = Math.Cos(radians);
            return new double3x3(1, 0, 0, 0, c, -s, 0, s, c);
        }

        public static double3x3 RotateY(double radians)
        {
            double s = Math.Sin(radians), c = Math.Cos(radians);
            return new double3x3(c, 0, s, 0, 1, 0, -s, 0, c);
        }

        public static double3x3 RotateZ(double radians)
        {
            double s = Math.Sin(radians), c = Math.Cos(radians);
            return new double3x3(c, -s, 0, s, c, 0, 0, 0, 1);
        }

        /// <summary>Normalizes the axis. A zero or non-finite axis or angle yields identity.</summary>
        public static double3x3 AxisAngle(double3 axis, double radians)
        {
            double largest = DM.CMax(DM.Abs(axis));
            if (largest == 0 || !DM.All(DM.IsFinite(axis)) || !DM.IsFinite(radians)) return identity;
            var u = DM.Normalize(axis / largest);
            double c = Math.Cos(radians);
            double3 v = u * Math.Sin(radians);
            return DM.OuterProduct(u, u) * (1 - c) +
                   new double3x3(c, -v.z, v.y, v.z, c, -v.x, -v.y, v.x, c);
        }

        public static double3x3 Euler(double x, double y, double z, AxisOrder order = AxisOrder.ZXY)
            => Euler(new double3(x, y, z), order);

        public static double3x3 Euler(double3 radians, AxisOrder order = AxisOrder.ZXY)
        {
            var x = RotateX(radians.x);
            var y = RotateY(radians.y);
            var z = RotateZ(radians.z);
            // XYZ applies X first, so the product is Z * Y * X.
            return order switch
            {
                AxisOrder.XYZ => DM.Mul(z, DM.Mul(y, x)),
                AxisOrder.XZY => DM.Mul(y, DM.Mul(z, x)),
                AxisOrder.YXZ => DM.Mul(z, DM.Mul(x, y)),
                AxisOrder.YZX => DM.Mul(x, DM.Mul(z, y)),
                AxisOrder.ZXY => DM.Mul(y, DM.Mul(x, z)),
                AxisOrder.ZYX => DM.Mul(x, DM.Mul(y, z)),
                _ => throw new ArgumentOutOfRangeException(nameof(order))
            };
        }

        /// <summary>Local-to-world orientation with local +Z along forward. Up must not be parallel.</summary>
        public static double3x3 LookRotation(double3 forward, double3 up)
            => double4x4.ViewBasis(forward, up, Handedness.Left, nameof(forward));
        public static double3x3 LookRotation(double3 forward) => LookRotation(forward, double3.up);
    }

    public partial struct float3x3
    {
        public static float3x3 RotateX(float radians) => (float3x3)double3x3.RotateX(radians);
        public static float3x3 RotateY(float radians) => (float3x3)double3x3.RotateY(radians);
        public static float3x3 RotateZ(float radians) => (float3x3)double3x3.RotateZ(radians);
        public static float3x3 AxisAngle(float3 axis, float radians) => (float3x3)double3x3.AxisAngle(axis, radians);
        public static float3x3 Euler(float x, float y, float z, AxisOrder order = AxisOrder.ZXY)
            => Euler(new float3(x, y, z), order);
        public static float3x3 Euler(float3 radians, AxisOrder order = AxisOrder.ZXY)
            => new float3x3(DM.FromEuler(radians, order));
        public static float3x3 LookRotation(float3 forward, float3 up) => (float3x3)double3x3.LookRotation(forward, up);
        public static float3x3 LookRotation(float3 forward) => LookRotation(forward, float3.up);
    }

    public partial struct float2x2
    {
        public static float2x2 Scale(float scale) => Scale(new float2(scale));
        public static float2x2 Scale(float2 scale) => DM.Diagonal(scale);
    }

    public partial struct float2x3
    {
        public static float2x3 Scale(float scale) => Scale(new float2(scale));
        public static float2x3 Scale(float2 scale) => new float2x3(float2x2.Scale(scale), float2.zero);
        public static float2x3 Translate(float2 offset) => new float2x3(float2x2.identity, offset);
        public static float2x3 Rotate(float radians) => new float2x3(float2x2.Rotate(radians), float2.zero);
    }

    public partial struct float3x3
    {
        public static float3x3 Scale(float scale) => Scale(new float3(scale));
        public static float3x3 Scale(float3 scale) => DM.Diagonal(scale);
        public static float3x3 Translate(float2 offset) => new float3x3(float3.right, float3.up, new float3(offset, 1));
        public static float3x3 Scale(float2 scale) => Scale(new float3(scale, 1));
    }

    public partial struct float3x4
    {
        public static float3x4 Scale(float scale) => Scale(new float3(scale));
        public static float3x4 Scale(float3 scale) => new float3x4(float3x3.Scale(scale), float3.zero);
        public static float3x4 Translate(float3 offset) => new float3x4(float3x3.identity, offset);
        public static float3x4 RotateX(float radians)
            => new float3x4(float3x3.RotateX(radians), float3.zero);
        public static float3x4 RotateY(float radians)
            => new float3x4(float3x3.RotateY(radians), float3.zero);
        public static float3x4 RotateZ(float radians)
            => new float3x4(float3x3.RotateZ(radians), float3.zero);
        public static float3x4 AxisAngle(float3 axis, float radians)
            => new float3x4(float3x3.AxisAngle(axis, radians), float3.zero);
        public static float3x4 Euler(float3 radians, AxisOrder order = AxisOrder.ZXY)
            => new float3x4(float3x3.Euler(radians, order), float3.zero);
        public static float3x4 Euler(float x, float y, float z, AxisOrder order = AxisOrder.ZXY)
            => new float3x4(float3x3.Euler(x, y, z, order), float3.zero);
        public static float3x4 LookRotation(float3 forward)
            => new float3x4(float3x3.LookRotation(forward), float3.zero);
        public static float3x4 LookRotation(float3 forward, float3 up)
            => new float3x4(float3x3.LookRotation(forward, up), float3.zero);
    }

    public partial struct float4x4
    {
        public static float4x4 Scale(float scale) => Scale(new float3(scale));
        public static float4x4 Scale(float3 scale) => new float4x4(float3x3.Scale(scale), float3.zero);
        public static float4x4 Translate(float3 offset) => new float4x4(float3x3.identity, offset);
        public static float4x4 RotateX(float radians)
            => new float4x4(float3x3.RotateX(radians), float3.zero);
        public static float4x4 RotateY(float radians)
            => new float4x4(float3x3.RotateY(radians), float3.zero);
        public static float4x4 RotateZ(float radians)
            => new float4x4(float3x3.RotateZ(radians), float3.zero);
        public static float4x4 AxisAngle(float3 axis, float radians)
            => new float4x4(float3x3.AxisAngle(axis, radians), float3.zero);
        public static float4x4 Euler(float3 radians, AxisOrder order = AxisOrder.ZXY)
            => new float4x4(float3x3.Euler(radians, order), float3.zero);
        public static float4x4 Euler(float x, float y, float z, AxisOrder order = AxisOrder.ZXY)
            => new float4x4(float3x3.Euler(x, y, z, order), float3.zero);
        public static float4x4 LookRotation(float3 forward)
            => new float4x4(float3x3.LookRotation(forward), float3.zero);
        public static float4x4 LookRotation(float3 forward, float3 up)
            => new float4x4(float3x3.LookRotation(forward, up), float3.zero);
    }

    public partial struct double2x2
    {
        public static double2x2 Scale(double scale) => Scale(new double2(scale));
        public static double2x2 Scale(double2 scale) => DM.Diagonal(scale);
    }

    public partial struct double2x3
    {
        public static double2x3 Scale(double scale) => Scale(new double2(scale));
        public static double2x3 Scale(double2 scale) => new double2x3(double2x2.Scale(scale), double2.zero);
        public static double2x3 Translate(double2 offset) => new double2x3(double2x2.identity, offset);
        public static double2x3 Rotate(double radians) => new double2x3(double2x2.Rotate(radians), double2.zero);
    }

    public partial struct double3x3
    {
        public static double3x3 Scale(double scale) => Scale(new double3(scale));
        public static double3x3 Scale(double3 scale) => DM.Diagonal(scale);
        public static double3x3 Translate(double2 offset) => new double3x3(double3.right, double3.up, new double3(offset, 1));
        public static double3x3 Scale(double2 scale) => Scale(new double3(scale, 1));
    }

    public partial struct double3x4
    {
        public static double3x4 Scale(double scale) => Scale(new double3(scale));
        public static double3x4 Scale(double3 scale) => new double3x4(double3x3.Scale(scale), double3.zero);
        public static double3x4 Translate(double3 offset) => new double3x4(double3x3.identity, offset);
        public static double3x4 RotateX(double radians)
            => new double3x4(double3x3.RotateX(radians), double3.zero);
        public static double3x4 RotateY(double radians)
            => new double3x4(double3x3.RotateY(radians), double3.zero);
        public static double3x4 RotateZ(double radians)
            => new double3x4(double3x3.RotateZ(radians), double3.zero);
        public static double3x4 AxisAngle(double3 axis, double radians)
            => new double3x4(double3x3.AxisAngle(axis, radians), double3.zero);
        public static double3x4 Euler(double3 radians, AxisOrder order = AxisOrder.ZXY)
            => new double3x4(double3x3.Euler(radians, order), double3.zero);
        public static double3x4 Euler(double x, double y, double z, AxisOrder order = AxisOrder.ZXY)
            => new double3x4(double3x3.Euler(x, y, z, order), double3.zero);
        public static double3x4 LookRotation(double3 forward)
            => new double3x4(double3x3.LookRotation(forward), double3.zero);
        public static double3x4 LookRotation(double3 forward, double3 up)
            => new double3x4(double3x3.LookRotation(forward, up), double3.zero);
    }

    public partial struct double4x4
    {
        public static double4x4 Scale(double scale) => Scale(new double3(scale));
        public static double4x4 Scale(double3 scale) => new double4x4(double3x3.Scale(scale), double3.zero);
        public static double4x4 Translate(double3 offset) => new double4x4(double3x3.identity, offset);
        public static double4x4 RotateX(double radians)
            => new double4x4(double3x3.RotateX(radians), double3.zero);
        public static double4x4 RotateY(double radians)
            => new double4x4(double3x3.RotateY(radians), double3.zero);
        public static double4x4 RotateZ(double radians)
            => new double4x4(double3x3.RotateZ(radians), double3.zero);
        public static double4x4 AxisAngle(double3 axis, double radians)
            => new double4x4(double3x3.AxisAngle(axis, radians), double3.zero);
        public static double4x4 Euler(double3 radians, AxisOrder order = AxisOrder.ZXY)
            => new double4x4(double3x3.Euler(radians, order), double3.zero);
        public static double4x4 Euler(double x, double y, double z, AxisOrder order = AxisOrder.ZXY)
            => new double4x4(double3x3.Euler(x, y, z, order), double3.zero);
        public static double4x4 LookRotation(double3 forward)
            => new double4x4(double3x3.LookRotation(forward), double3.zero);
        public static double4x4 LookRotation(double3 forward, double3 up)
            => new double4x4(double3x3.LookRotation(forward, up), double3.zero);
    }
}

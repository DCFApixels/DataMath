namespace DCFApixels.DataMath
{
    public partial struct double2x2
    {
        /// <summary>Copies only the upper-left 2x2 block.</summary>
        public double2x2(double2x3 m) : this(m.c0, m.c1) { }
        /// <summary>Copies only the upper-left 2x2 block.</summary>
        public double2x2(double3x3 m) : this(m.c0.xy, m.c1.xy) { }

        public static double2x2 Rotate(double radians)
        {
            double c = DM.Cos(radians), s = DM.Sin(radians);
            return new double2x2(c, -s, s, c);
        }
    }

    public partial struct double2x3
    {
        public double2x3(double2x2 linear) : this(linear, double2.zero) { }
        public double2x3(double2x2 linear, double2 translation) : this(linear.c0, linear.c1, translation) { }
        public static double2x3 TRS(double2 translation, double radians, double2 scale)
        {
            var rotation = double2x2.Rotate(radians);
            return new double2x3(rotation.c0 * scale.x, rotation.c1 * scale.y, translation);
        }
    }

    public partial struct double3x3
    {
        /// <summary>Embeds a 2D linear transform with zero translation and homogeneous Z equal to one.</summary>
        public double3x3(double2x2 linear) : this(new double2x3(linear)) { }
        /// <summary>Copies only the upper-left 3x3 block, preserving scale and shear.</summary>
        public double3x3(double3x4 m) : this(m.c0, m.c1, m.c2) { }
        /// <summary>Copies only the upper-left 3x3 block, preserving scale and shear.</summary>
        public double3x3(double4x4 m) : this(m.upper3x3) { }
    }

    public partial struct double3x4
    {
        public double3x4(double3x3 linear) : this(linear, double3.zero) { }
        public double3x4(double3x3 linear, double3 translation)
            : this(linear.c0, linear.c1, linear.c2, translation) { }
        public static double3x4 TRS(double3 translation, double3x3 rotation, double3 scale)
            => new double3x4(rotation.c0 * scale.x, rotation.c1 * scale.y, rotation.c2 * scale.z, translation);
    }

    public partial struct double4x4
    {
        public double4x4(double3x3 linear) : this(linear, double3.zero) { }

        public double4x4(double3x4 affine)
            : this(new double4(affine.c0, 0d), new double4(affine.c1, 0d),
                   new double4(affine.c2, 0d), new double4(affine.c3, 1d)) { }

        public double4x4(double3x3 linear, double3 translation) : this(new double3x4(linear, translation)) { }
        public static double4x4 TRS(double3 translation, double3x3 rotation, double3 scale)
            => new double4x4(double3x4.TRS(translation, rotation, scale));
    }

    public static partial class DM
    {
        public static double2 TransformVector(double2x3 m, double2 v) => m.c0 * v.x + m.c1 * v.y;
        public static double2 TransformPoint(double2x3 m, double2 p) => TransformVector(m, p) + m.c2;
        public static double3 TransformVector(double3x4 m, double3 v) => m.c0 * v.x + m.c1 * v.y + m.c2 * v.z;
        public static double3 TransformPoint(double3x4 m, double3 p) => TransformVector(m, p) + m.c3;
        public static double3 TransformVector(double4x4 m, double3 v) => m.c0.xyz * v.x + m.c1.xyz * v.y + m.c2.xyz * v.z;
        public static double3 TransformPoint(double4x4 m, double3 p) => TransformVector(m, p) + m.c3.xyz;
    }
}

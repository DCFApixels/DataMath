#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
using DCFApixels.DataMath.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    [DebuggerTypeProxy(typeof(DebuggerProxy))]
    [Serializable]
    public partial struct bool3 :
        IEquatable<bool3>,
        IVector3Impl<bool>,
        IColor,
        IEnumerableVector<bool, bool3>
    {
        #region Consts
        public const int Count = 3;

        ///<summary>(0, 0, 0)</summary>
        public static readonly bool3 zero = new bool3(0, 0, 0);
        ///<summary>(1, 1, 1)</summary>
        public static readonly bool3 one = new bool3(1, 1, 1);

        ///<summary>(-1, 0, 0)</summary>
        public static readonly bool3 left = new bool3(-1, 0, 0);
        ///<summary>(1, 0, 0)</summary>
        public static readonly bool3 right = new bool3(1, 0, 0);
        ///<summary>(0, -1, 0)</summary>
        public static readonly bool3 down = new bool3(0, -1, 0);
        ///<summary>(0, 1, 0)</summary>
        public static readonly bool3 up = new bool3(0, 1, 0);
        ///<summary>(0, 0, -1)</summary>
        public static readonly bool3 back = new bool3(0, 0, -1);
        ///<summary>(0, 0, 1)</summary>
        public static readonly bool3 forward = new bool3(0, 0, 1);
        #endregion

        [MarshalAs(UnmanagedType.U1)] public bool x;
        [MarshalAs(UnmanagedType.U1)] public bool y;
        [MarshalAs(UnmanagedType.U1)] public bool z;

        #region IColor
        public float r { [IN(LINE)] get => x ? 1f : 0f; [IN(LINE)] set => x = value > 0f; }
        public float g { [IN(LINE)] get => y ? 1f : 0f; [IN(LINE)] set => y = value > 0f; }
        public float b { [IN(LINE)] get => z ? 1f : 0f; [IN(LINE)] set => z = value > 0f; }
        public float a { [IN(LINE)] get => 1f; [IN(LINE)] set { } }
        #endregion

        #region IVector
        [EditorBrowsable(EditorBrowsableState.Never)] bool IVector1<bool>.x { [IN(LINE)] get { return x; } [IN(LINE)] set { x = value; } }
        [EditorBrowsable(EditorBrowsableState.Never)] bool IVector2<bool>.y { [IN(LINE)] get { return y; } [IN(LINE)] set { y = value; } }
        [EditorBrowsable(EditorBrowsableState.Never)] bool IVector3<bool>.z { [IN(LINE)] get { return z; } [IN(LINE)] set { z = value; } }
        [EditorBrowsable(EditorBrowsableState.Never)] int IVectorN.Count { [IN(LINE)] get { return Count; } }

        public unsafe bool this[int index]
        {
            [IN(LINE)]
            get
            {
#if DEBUG || !DCFADATAMATH_DISABLE_SANITIZE_CHECKS
                if ((uint)index >= Count) { Throw.IndexOutOfRange(Count); }
#endif
                fixed (bool3* array = &this) { return ((bool*)array)[index]; }
            }
            [IN(LINE)]
            set
            {
#if DEBUG || !DCFADATAMATH_DISABLE_SANITIZE_CHECKS
                if ((uint)index >= Count) { Throw.IndexOutOfRange(Count); }
#endif
                fixed (bool* array = &x) { array[index] = value; }
            }
        }

        object IVectorN.GetComponentRaw(int index) { return this[index]; }
        void IVectorN.SetComponentRaw(int index, object raw) { if (raw is bool cmp) { this[index] = cmp; } }
        [IN(LINE)] Type IVectorN.GetComponentType() { return typeof(bool); }
        #endregion

        #region Constructors
        [IN(LINE)] public bool3((bool x, bool y, bool z) a) { x = a.x; y = a.y; z = a.z; }
        [IN(LINE)] public bool3((bool x, bool y) a, bool z) { this.x = a.x; this.y = a.y; this.z = z; }
        [IN(LINE)] public bool3(bool x, (bool x, bool y) a) { this.x = x; this.y = a.x; this.z = a.y; }

        [IN(LINE)] public bool3(bool x, int y, int z) { this.x = x; this.y = y != 0; this.z = z != 0; }
        [IN(LINE)] public bool3(int x, bool y, int z) { this.x = x != 0; this.y = y; this.z = z != 0; }
        [IN(LINE)] public bool3(bool x, bool y, int z) { this.x = x; this.y = y; this.z = z != 0; }
        [IN(LINE)] public bool3(int x, int y, bool z) { this.x = x != 0; this.y = y != 0; this.z = z; }
        [IN(LINE)] public bool3(bool x, int y, bool z) { this.x = x; this.y = y != 0; this.z = z; }
        [IN(LINE)] public bool3(int x, bool y, bool z) { this.x = x != 0; this.y = y; this.z = z; }

        [IN(LINE)] public bool3(bool x, bool y, bool z) { this.x = x; this.y = y; this.z = z; }
        [IN(LINE)] public bool3(bool2 a, bool z) { this.x = a.x; this.y = a.y; this.z = z; }
        [IN(LINE)] public bool3(bool x, bool2 a) { this.x = x; this.y = a.x; this.z = a.y; }

        [IN(LINE)] public bool3(bool v) { x = v; y = v; z = v; }
        [IN(LINE)] public bool3(bool3 v) { x = v.x; y = v.y; z = v.z; }
        [IN(LINE)] public bool3(float v) { x = v != 0; y = v != 0; z = v != 0; }
        [IN(LINE)] public bool3(float3 v) { x = v.x != 0; y = v.y != 0; z = v.z != 0; }
        [IN(LINE)] public bool3(double v) { x = v != 0; y = v != 0; z = v != 0; }
        [IN(LINE)] public bool3(double3 v) { x = v.x != 0; y = v.y != 0; z = v.z != 0; }
        [IN(LINE)] public bool3(int v) { x = v != 0; y = v != 0; z = v != 0; }
        [IN(LINE)] public bool3(int3 v) { x = v.x != 0; y = v.y != 0; z = v.z != 0; }
        [IN(LINE)] public bool3(uint v) { x = v != 0; y = v != 0; z = v != 0; }
        [IN(LINE)] public bool3(uint3 v) { x = v.x != 0; y = v.y != 0; z = v.z != 0; }
        [IN(LINE)] public bool3(int x, int y, int z) { this.x = x != 0; this.y = y != 0; this.z = z != 0; }

        [IN(LINE)]
        public bool3(ReadOnlySpan<bool> values)
        {
            if (values.Length < Count) { Throw.ArgumentOutOfRange(nameof(values)); }
            x = values[0]; y = values[1]; z = values[2];
        }
        [IN(LINE)] public void Deconstruct(out bool x, out bool y, out bool z) { x = this.x; y = this.y; z = this.z; }
        #endregion

        #region operators

        #region Bits
        [IN(LINE)] public static bool3 operator !(bool3 a) { return new bool3(!a.x, !a.y, !a.z); }

        [IN(LINE)] public static bool3 operator |(bool3 a, bool3 b) { return new bool3(a.x | b.x, a.y | b.y, a.z | b.z); }
        [IN(LINE)] public static bool3 operator |(bool3 a, bool b) { return new bool3(a.x | b, a.y | b, a.z | b); }
        [IN(LINE)] public static bool3 operator |(bool a, bool3 b) { return new bool3(a | b.x, a | b.y, a | b.z); }

        [IN(LINE)] public static bool3 operator &(bool3 a, bool3 b) { return new bool3(a.x & b.x, a.y & b.y, a.z & b.z); }
        [IN(LINE)] public static bool3 operator &(bool3 a, bool b) { return new bool3(a.x & b, a.y & b, a.z & b); }
        [IN(LINE)] public static bool3 operator &(bool a, bool3 b) { return new bool3(a & b.x, a & b.y, a & b.z); }

        [IN(LINE)] public static bool3 operator ^(bool3 a, bool3 b) { return new bool3(a.x ^ b.x, a.y ^ b.y, a.z ^ b.z); }
        [IN(LINE)] public static bool3 operator ^(bool3 a, bool b) { return new bool3(a.x ^ b, a.y ^ b, a.z ^ b); }
        [IN(LINE)] public static bool3 operator ^(bool a, bool3 b) { return new bool3(a ^ b.x, a ^ b.y, a ^ b.z); }
        #endregion

        #region Boolean
        [IN(LINE)] public static bool3 operator ==(bool3 a, bool3 b) { return new bool3(a.x == b.x, a.y == b.y, a.z == b.z); }
        [IN(LINE)] public static bool3 operator ==(bool3 a, bool b) { return new bool3(a.x == b, a.y == b, a.z == b); }
        [IN(LINE)] public static bool3 operator ==(bool a, bool3 b) { return new bool3(a == b.x, a == b.y, a == b.z); }

        [IN(LINE)] public static bool3 operator !=(bool3 a, bool3 b) { return new bool3(a.x != b.x, a.y != b.y, a.z != b.z); }
        [IN(LINE)] public static bool3 operator !=(bool3 a, bool b) { return new bool3(a.x != b, a.y != b, a.z != b); }
        [IN(LINE)] public static bool3 operator !=(bool a, bool3 b) { return new bool3(a != b.x, a != b.y, a != b.z); }

        [IN(LINE)] public static bool operator true(bool3 a) { return DM.All(a); }
        [IN(LINE)] public static bool operator false(bool3 a) { return !DM.All(a); }
        //[IN(LINE)] public static explicit operator bool(bool3 a) { return DM.All(a); }
        #endregion

        #endregion

        #region Swizzles

        #region Swizzle2
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 xx { [IN(LINE)] get => new bool2(x, x); [IN(LINE)] set { x = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 xy { [IN(LINE)] get => new bool2(x, y); [IN(LINE)] set { x = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 xz { [IN(LINE)] get => new bool2(x, z); [IN(LINE)] set { x = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 x_ { [IN(LINE)] get => new bool2(x, 0); [IN(LINE)] set { x = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 yx { [IN(LINE)] get => new bool2(y, x); [IN(LINE)] set { y = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 yy { [IN(LINE)] get => new bool2(y, y); [IN(LINE)] set { y = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 yz { [IN(LINE)] get => new bool2(y, z); [IN(LINE)] set { y = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 y_ { [IN(LINE)] get => new bool2(y, 0); [IN(LINE)] set { y = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 zx { [IN(LINE)] get => new bool2(z, x); [IN(LINE)] set { z = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 zy { [IN(LINE)] get => new bool2(z, y); [IN(LINE)] set { z = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 zz { [IN(LINE)] get => new bool2(z, z); [IN(LINE)] set { z = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 z_ { [IN(LINE)] get => new bool2(z, 0); [IN(LINE)] set { z = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 _x { [IN(LINE)] get => new bool2(0, x); [IN(LINE)] set { x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 _y { [IN(LINE)] get => new bool2(0, y); [IN(LINE)] set { y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool2 _z { [IN(LINE)] get => new bool2(0, z); [IN(LINE)] set { z = value.y; } }
        #endregion

        #region Swizzle3
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xxx { [IN(LINE)] get => new bool3(x, x, x); [IN(LINE)] set { x = value.x; x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xxy { [IN(LINE)] get => new bool3(x, x, y); [IN(LINE)] set { x = value.x; x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xxz { [IN(LINE)] get => new bool3(x, x, z); [IN(LINE)] set { x = value.x; x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xx_ { [IN(LINE)] get => new bool3(x, x, 0); [IN(LINE)] set { x = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xyx { [IN(LINE)] get => new bool3(x, y, x); [IN(LINE)] set { x = value.x; y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xyy { [IN(LINE)] get => new bool3(x, y, y); [IN(LINE)] set { x = value.x; y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xyz { [IN(LINE)] get => new bool3(x, y, z); [IN(LINE)] set { x = value.x; y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xy_ { [IN(LINE)] get => new bool3(x, y, 0); [IN(LINE)] set { x = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xzx { [IN(LINE)] get => new bool3(x, z, x); [IN(LINE)] set { x = value.x; z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xzy { [IN(LINE)] get => new bool3(x, z, y); [IN(LINE)] set { x = value.x; z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xzz { [IN(LINE)] get => new bool3(x, z, z); [IN(LINE)] set { x = value.x; z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 xz_ { [IN(LINE)] get => new bool3(x, z, 0); [IN(LINE)] set { x = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 x_x { [IN(LINE)] get => new bool3(x, 0, x); [IN(LINE)] set { x = value.x; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 x_y { [IN(LINE)] get => new bool3(x, 0, y); [IN(LINE)] set { x = value.x; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 x_z { [IN(LINE)] get => new bool3(x, 0, z); [IN(LINE)] set { x = value.x; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 x__ { [IN(LINE)] get => new bool3(x, 0, 0); [IN(LINE)] set { x = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yxx { [IN(LINE)] get => new bool3(y, x, x); [IN(LINE)] set { y = value.x; x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yxy { [IN(LINE)] get => new bool3(y, x, y); [IN(LINE)] set { y = value.x; x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yxz { [IN(LINE)] get => new bool3(y, x, z); [IN(LINE)] set { y = value.x; x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yx_ { [IN(LINE)] get => new bool3(y, x, 0); [IN(LINE)] set { y = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yyx { [IN(LINE)] get => new bool3(y, y, x); [IN(LINE)] set { y = value.x; y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yyy { [IN(LINE)] get => new bool3(y, y, y); [IN(LINE)] set { y = value.x; y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yyz { [IN(LINE)] get => new bool3(y, y, z); [IN(LINE)] set { y = value.x; y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yy_ { [IN(LINE)] get => new bool3(y, y, 0); [IN(LINE)] set { y = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yzx { [IN(LINE)] get => new bool3(y, z, x); [IN(LINE)] set { y = value.x; z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yzy { [IN(LINE)] get => new bool3(y, z, y); [IN(LINE)] set { y = value.x; z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yzz { [IN(LINE)] get => new bool3(y, z, z); [IN(LINE)] set { y = value.x; z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 yz_ { [IN(LINE)] get => new bool3(y, z, 0); [IN(LINE)] set { y = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 y_x { [IN(LINE)] get => new bool3(y, 0, x); [IN(LINE)] set { y = value.x; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 y_y { [IN(LINE)] get => new bool3(y, 0, y); [IN(LINE)] set { y = value.x; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 y_z { [IN(LINE)] get => new bool3(y, 0, z); [IN(LINE)] set { y = value.x; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 y__ { [IN(LINE)] get => new bool3(y, 0, 0); [IN(LINE)] set { y = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zxx { [IN(LINE)] get => new bool3(z, x, x); [IN(LINE)] set { z = value.x; x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zxy { [IN(LINE)] get => new bool3(z, x, y); [IN(LINE)] set { z = value.x; x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zxz { [IN(LINE)] get => new bool3(z, x, z); [IN(LINE)] set { z = value.x; x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zx_ { [IN(LINE)] get => new bool3(z, x, 0); [IN(LINE)] set { z = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zyx { [IN(LINE)] get => new bool3(z, y, x); [IN(LINE)] set { z = value.x; y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zyy { [IN(LINE)] get => new bool3(z, y, y); [IN(LINE)] set { z = value.x; y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zyz { [IN(LINE)] get => new bool3(z, y, z); [IN(LINE)] set { z = value.x; y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zy_ { [IN(LINE)] get => new bool3(z, y, 0); [IN(LINE)] set { z = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zzx { [IN(LINE)] get => new bool3(z, z, x); [IN(LINE)] set { z = value.x; z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zzy { [IN(LINE)] get => new bool3(z, z, y); [IN(LINE)] set { z = value.x; z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zzz { [IN(LINE)] get => new bool3(z, z, z); [IN(LINE)] set { z = value.x; z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 zz_ { [IN(LINE)] get => new bool3(z, z, 0); [IN(LINE)] set { z = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 z_x { [IN(LINE)] get => new bool3(z, 0, x); [IN(LINE)] set { z = value.x; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 z_y { [IN(LINE)] get => new bool3(z, 0, y); [IN(LINE)] set { z = value.x; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 z_z { [IN(LINE)] get => new bool3(z, 0, z); [IN(LINE)] set { z = value.x; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 z__ { [IN(LINE)] get => new bool3(z, 0, 0); [IN(LINE)] set { z = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _xx { [IN(LINE)] get => new bool3(0, x, x); [IN(LINE)] set { x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _xy { [IN(LINE)] get => new bool3(0, x, y); [IN(LINE)] set { x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _xz { [IN(LINE)] get => new bool3(0, x, z); [IN(LINE)] set { x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _x_ { [IN(LINE)] get => new bool3(0, x, 0); [IN(LINE)] set { x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _yx { [IN(LINE)] get => new bool3(0, y, x); [IN(LINE)] set { y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _yy { [IN(LINE)] get => new bool3(0, y, y); [IN(LINE)] set { y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _yz { [IN(LINE)] get => new bool3(0, y, z); [IN(LINE)] set { y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _y_ { [IN(LINE)] get => new bool3(0, y, 0); [IN(LINE)] set { y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _zx { [IN(LINE)] get => new bool3(0, z, x); [IN(LINE)] set { z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _zy { [IN(LINE)] get => new bool3(0, z, y); [IN(LINE)] set { z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _zz { [IN(LINE)] get => new bool3(0, z, z); [IN(LINE)] set { z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 _z_ { [IN(LINE)] get => new bool3(0, z, 0); [IN(LINE)] set { z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 __x { [IN(LINE)] get => new bool3(0, 0, x); [IN(LINE)] set { x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 __y { [IN(LINE)] get => new bool3(0, 0, y); [IN(LINE)] set { y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool3 __z { [IN(LINE)] get => new bool3(0, 0, z); [IN(LINE)] set { z = value.z; } }
        #endregion

        #region Swizzle4
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxxx { [IN(LINE)] get => new bool4(x, x, x, x); [IN(LINE)] set { x = value.x; x = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxxy { [IN(LINE)] get => new bool4(x, x, x, y); [IN(LINE)] set { x = value.x; x = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxxz { [IN(LINE)] get => new bool4(x, x, x, z); [IN(LINE)] set { x = value.x; x = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxx_ { [IN(LINE)] get => new bool4(x, x, x, 0); [IN(LINE)] set { x = value.x; x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxyx { [IN(LINE)] get => new bool4(x, x, y, x); [IN(LINE)] set { x = value.x; x = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxyy { [IN(LINE)] get => new bool4(x, x, y, y); [IN(LINE)] set { x = value.x; x = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxyz { [IN(LINE)] get => new bool4(x, x, y, z); [IN(LINE)] set { x = value.x; x = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxy_ { [IN(LINE)] get => new bool4(x, x, y, 0); [IN(LINE)] set { x = value.x; x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxzx { [IN(LINE)] get => new bool4(x, x, z, x); [IN(LINE)] set { x = value.x; x = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxzy { [IN(LINE)] get => new bool4(x, x, z, y); [IN(LINE)] set { x = value.x; x = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxzz { [IN(LINE)] get => new bool4(x, x, z, z); [IN(LINE)] set { x = value.x; x = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xxz_ { [IN(LINE)] get => new bool4(x, x, z, 0); [IN(LINE)] set { x = value.x; x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xx_x { [IN(LINE)] get => new bool4(x, x, 0, x); [IN(LINE)] set { x = value.x; x = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xx_y { [IN(LINE)] get => new bool4(x, x, 0, y); [IN(LINE)] set { x = value.x; x = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xx_z { [IN(LINE)] get => new bool4(x, x, 0, z); [IN(LINE)] set { x = value.x; x = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xx__ { [IN(LINE)] get => new bool4(x, x, 0, 0); [IN(LINE)] set { x = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyxx { [IN(LINE)] get => new bool4(x, y, x, x); [IN(LINE)] set { x = value.x; y = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyxy { [IN(LINE)] get => new bool4(x, y, x, y); [IN(LINE)] set { x = value.x; y = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyxz { [IN(LINE)] get => new bool4(x, y, x, z); [IN(LINE)] set { x = value.x; y = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyx_ { [IN(LINE)] get => new bool4(x, y, x, 0); [IN(LINE)] set { x = value.x; y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyyx { [IN(LINE)] get => new bool4(x, y, y, x); [IN(LINE)] set { x = value.x; y = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyyy { [IN(LINE)] get => new bool4(x, y, y, y); [IN(LINE)] set { x = value.x; y = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyyz { [IN(LINE)] get => new bool4(x, y, y, z); [IN(LINE)] set { x = value.x; y = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyy_ { [IN(LINE)] get => new bool4(x, y, y, 0); [IN(LINE)] set { x = value.x; y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyzx { [IN(LINE)] get => new bool4(x, y, z, x); [IN(LINE)] set { x = value.x; y = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyzy { [IN(LINE)] get => new bool4(x, y, z, y); [IN(LINE)] set { x = value.x; y = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyzz { [IN(LINE)] get => new bool4(x, y, z, z); [IN(LINE)] set { x = value.x; y = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xyz_ { [IN(LINE)] get => new bool4(x, y, z, 0); [IN(LINE)] set { x = value.x; y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xy_x { [IN(LINE)] get => new bool4(x, y, 0, x); [IN(LINE)] set { x = value.x; y = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xy_y { [IN(LINE)] get => new bool4(x, y, 0, y); [IN(LINE)] set { x = value.x; y = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xy_z { [IN(LINE)] get => new bool4(x, y, 0, z); [IN(LINE)] set { x = value.x; y = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xy__ { [IN(LINE)] get => new bool4(x, y, 0, 0); [IN(LINE)] set { x = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzxx { [IN(LINE)] get => new bool4(x, z, x, x); [IN(LINE)] set { x = value.x; z = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzxy { [IN(LINE)] get => new bool4(x, z, x, y); [IN(LINE)] set { x = value.x; z = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzxz { [IN(LINE)] get => new bool4(x, z, x, z); [IN(LINE)] set { x = value.x; z = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzx_ { [IN(LINE)] get => new bool4(x, z, x, 0); [IN(LINE)] set { x = value.x; z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzyx { [IN(LINE)] get => new bool4(x, z, y, x); [IN(LINE)] set { x = value.x; z = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzyy { [IN(LINE)] get => new bool4(x, z, y, y); [IN(LINE)] set { x = value.x; z = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzyz { [IN(LINE)] get => new bool4(x, z, y, z); [IN(LINE)] set { x = value.x; z = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzy_ { [IN(LINE)] get => new bool4(x, z, y, 0); [IN(LINE)] set { x = value.x; z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzzx { [IN(LINE)] get => new bool4(x, z, z, x); [IN(LINE)] set { x = value.x; z = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzzy { [IN(LINE)] get => new bool4(x, z, z, y); [IN(LINE)] set { x = value.x; z = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzzz { [IN(LINE)] get => new bool4(x, z, z, z); [IN(LINE)] set { x = value.x; z = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xzz_ { [IN(LINE)] get => new bool4(x, z, z, 0); [IN(LINE)] set { x = value.x; z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xz_x { [IN(LINE)] get => new bool4(x, z, 0, x); [IN(LINE)] set { x = value.x; z = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xz_y { [IN(LINE)] get => new bool4(x, z, 0, y); [IN(LINE)] set { x = value.x; z = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xz_z { [IN(LINE)] get => new bool4(x, z, 0, z); [IN(LINE)] set { x = value.x; z = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 xz__ { [IN(LINE)] get => new bool4(x, z, 0, 0); [IN(LINE)] set { x = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_xx { [IN(LINE)] get => new bool4(x, 0, x, x); [IN(LINE)] set { x = value.x; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_xy { [IN(LINE)] get => new bool4(x, 0, x, y); [IN(LINE)] set { x = value.x; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_xz { [IN(LINE)] get => new bool4(x, 0, x, z); [IN(LINE)] set { x = value.x; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_x_ { [IN(LINE)] get => new bool4(x, 0, x, 0); [IN(LINE)] set { x = value.x; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_yx { [IN(LINE)] get => new bool4(x, 0, y, x); [IN(LINE)] set { x = value.x; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_yy { [IN(LINE)] get => new bool4(x, 0, y, y); [IN(LINE)] set { x = value.x; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_yz { [IN(LINE)] get => new bool4(x, 0, y, z); [IN(LINE)] set { x = value.x; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_y_ { [IN(LINE)] get => new bool4(x, 0, y, 0); [IN(LINE)] set { x = value.x; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_zx { [IN(LINE)] get => new bool4(x, 0, z, x); [IN(LINE)] set { x = value.x; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_zy { [IN(LINE)] get => new bool4(x, 0, z, y); [IN(LINE)] set { x = value.x; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_zz { [IN(LINE)] get => new bool4(x, 0, z, z); [IN(LINE)] set { x = value.x; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x_z_ { [IN(LINE)] get => new bool4(x, 0, z, 0); [IN(LINE)] set { x = value.x; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x__x { [IN(LINE)] get => new bool4(x, 0, 0, x); [IN(LINE)] set { x = value.x; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x__y { [IN(LINE)] get => new bool4(x, 0, 0, y); [IN(LINE)] set { x = value.x; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x__z { [IN(LINE)] get => new bool4(x, 0, 0, z); [IN(LINE)] set { x = value.x; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 x___ { [IN(LINE)] get => new bool4(x, 0, 0, 0); [IN(LINE)] set { x = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxxx { [IN(LINE)] get => new bool4(y, x, x, x); [IN(LINE)] set { y = value.x; x = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxxy { [IN(LINE)] get => new bool4(y, x, x, y); [IN(LINE)] set { y = value.x; x = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxxz { [IN(LINE)] get => new bool4(y, x, x, z); [IN(LINE)] set { y = value.x; x = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxx_ { [IN(LINE)] get => new bool4(y, x, x, 0); [IN(LINE)] set { y = value.x; x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxyx { [IN(LINE)] get => new bool4(y, x, y, x); [IN(LINE)] set { y = value.x; x = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxyy { [IN(LINE)] get => new bool4(y, x, y, y); [IN(LINE)] set { y = value.x; x = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxyz { [IN(LINE)] get => new bool4(y, x, y, z); [IN(LINE)] set { y = value.x; x = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxy_ { [IN(LINE)] get => new bool4(y, x, y, 0); [IN(LINE)] set { y = value.x; x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxzx { [IN(LINE)] get => new bool4(y, x, z, x); [IN(LINE)] set { y = value.x; x = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxzy { [IN(LINE)] get => new bool4(y, x, z, y); [IN(LINE)] set { y = value.x; x = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxzz { [IN(LINE)] get => new bool4(y, x, z, z); [IN(LINE)] set { y = value.x; x = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yxz_ { [IN(LINE)] get => new bool4(y, x, z, 0); [IN(LINE)] set { y = value.x; x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yx_x { [IN(LINE)] get => new bool4(y, x, 0, x); [IN(LINE)] set { y = value.x; x = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yx_y { [IN(LINE)] get => new bool4(y, x, 0, y); [IN(LINE)] set { y = value.x; x = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yx_z { [IN(LINE)] get => new bool4(y, x, 0, z); [IN(LINE)] set { y = value.x; x = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yx__ { [IN(LINE)] get => new bool4(y, x, 0, 0); [IN(LINE)] set { y = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyxx { [IN(LINE)] get => new bool4(y, y, x, x); [IN(LINE)] set { y = value.x; y = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyxy { [IN(LINE)] get => new bool4(y, y, x, y); [IN(LINE)] set { y = value.x; y = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyxz { [IN(LINE)] get => new bool4(y, y, x, z); [IN(LINE)] set { y = value.x; y = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyx_ { [IN(LINE)] get => new bool4(y, y, x, 0); [IN(LINE)] set { y = value.x; y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyyx { [IN(LINE)] get => new bool4(y, y, y, x); [IN(LINE)] set { y = value.x; y = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyyy { [IN(LINE)] get => new bool4(y, y, y, y); [IN(LINE)] set { y = value.x; y = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyyz { [IN(LINE)] get => new bool4(y, y, y, z); [IN(LINE)] set { y = value.x; y = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyy_ { [IN(LINE)] get => new bool4(y, y, y, 0); [IN(LINE)] set { y = value.x; y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyzx { [IN(LINE)] get => new bool4(y, y, z, x); [IN(LINE)] set { y = value.x; y = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyzy { [IN(LINE)] get => new bool4(y, y, z, y); [IN(LINE)] set { y = value.x; y = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyzz { [IN(LINE)] get => new bool4(y, y, z, z); [IN(LINE)] set { y = value.x; y = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yyz_ { [IN(LINE)] get => new bool4(y, y, z, 0); [IN(LINE)] set { y = value.x; y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yy_x { [IN(LINE)] get => new bool4(y, y, 0, x); [IN(LINE)] set { y = value.x; y = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yy_y { [IN(LINE)] get => new bool4(y, y, 0, y); [IN(LINE)] set { y = value.x; y = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yy_z { [IN(LINE)] get => new bool4(y, y, 0, z); [IN(LINE)] set { y = value.x; y = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yy__ { [IN(LINE)] get => new bool4(y, y, 0, 0); [IN(LINE)] set { y = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzxx { [IN(LINE)] get => new bool4(y, z, x, x); [IN(LINE)] set { y = value.x; z = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzxy { [IN(LINE)] get => new bool4(y, z, x, y); [IN(LINE)] set { y = value.x; z = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzxz { [IN(LINE)] get => new bool4(y, z, x, z); [IN(LINE)] set { y = value.x; z = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzx_ { [IN(LINE)] get => new bool4(y, z, x, 0); [IN(LINE)] set { y = value.x; z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzyx { [IN(LINE)] get => new bool4(y, z, y, x); [IN(LINE)] set { y = value.x; z = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzyy { [IN(LINE)] get => new bool4(y, z, y, y); [IN(LINE)] set { y = value.x; z = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzyz { [IN(LINE)] get => new bool4(y, z, y, z); [IN(LINE)] set { y = value.x; z = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzy_ { [IN(LINE)] get => new bool4(y, z, y, 0); [IN(LINE)] set { y = value.x; z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzzx { [IN(LINE)] get => new bool4(y, z, z, x); [IN(LINE)] set { y = value.x; z = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzzy { [IN(LINE)] get => new bool4(y, z, z, y); [IN(LINE)] set { y = value.x; z = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzzz { [IN(LINE)] get => new bool4(y, z, z, z); [IN(LINE)] set { y = value.x; z = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yzz_ { [IN(LINE)] get => new bool4(y, z, z, 0); [IN(LINE)] set { y = value.x; z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yz_x { [IN(LINE)] get => new bool4(y, z, 0, x); [IN(LINE)] set { y = value.x; z = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yz_y { [IN(LINE)] get => new bool4(y, z, 0, y); [IN(LINE)] set { y = value.x; z = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yz_z { [IN(LINE)] get => new bool4(y, z, 0, z); [IN(LINE)] set { y = value.x; z = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 yz__ { [IN(LINE)] get => new bool4(y, z, 0, 0); [IN(LINE)] set { y = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_xx { [IN(LINE)] get => new bool4(y, 0, x, x); [IN(LINE)] set { y = value.x; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_xy { [IN(LINE)] get => new bool4(y, 0, x, y); [IN(LINE)] set { y = value.x; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_xz { [IN(LINE)] get => new bool4(y, 0, x, z); [IN(LINE)] set { y = value.x; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_x_ { [IN(LINE)] get => new bool4(y, 0, x, 0); [IN(LINE)] set { y = value.x; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_yx { [IN(LINE)] get => new bool4(y, 0, y, x); [IN(LINE)] set { y = value.x; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_yy { [IN(LINE)] get => new bool4(y, 0, y, y); [IN(LINE)] set { y = value.x; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_yz { [IN(LINE)] get => new bool4(y, 0, y, z); [IN(LINE)] set { y = value.x; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_y_ { [IN(LINE)] get => new bool4(y, 0, y, 0); [IN(LINE)] set { y = value.x; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_zx { [IN(LINE)] get => new bool4(y, 0, z, x); [IN(LINE)] set { y = value.x; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_zy { [IN(LINE)] get => new bool4(y, 0, z, y); [IN(LINE)] set { y = value.x; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_zz { [IN(LINE)] get => new bool4(y, 0, z, z); [IN(LINE)] set { y = value.x; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y_z_ { [IN(LINE)] get => new bool4(y, 0, z, 0); [IN(LINE)] set { y = value.x; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y__x { [IN(LINE)] get => new bool4(y, 0, 0, x); [IN(LINE)] set { y = value.x; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y__y { [IN(LINE)] get => new bool4(y, 0, 0, y); [IN(LINE)] set { y = value.x; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y__z { [IN(LINE)] get => new bool4(y, 0, 0, z); [IN(LINE)] set { y = value.x; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 y___ { [IN(LINE)] get => new bool4(y, 0, 0, 0); [IN(LINE)] set { y = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxxx { [IN(LINE)] get => new bool4(z, x, x, x); [IN(LINE)] set { z = value.x; x = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxxy { [IN(LINE)] get => new bool4(z, x, x, y); [IN(LINE)] set { z = value.x; x = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxxz { [IN(LINE)] get => new bool4(z, x, x, z); [IN(LINE)] set { z = value.x; x = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxx_ { [IN(LINE)] get => new bool4(z, x, x, 0); [IN(LINE)] set { z = value.x; x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxyx { [IN(LINE)] get => new bool4(z, x, y, x); [IN(LINE)] set { z = value.x; x = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxyy { [IN(LINE)] get => new bool4(z, x, y, y); [IN(LINE)] set { z = value.x; x = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxyz { [IN(LINE)] get => new bool4(z, x, y, z); [IN(LINE)] set { z = value.x; x = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxy_ { [IN(LINE)] get => new bool4(z, x, y, 0); [IN(LINE)] set { z = value.x; x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxzx { [IN(LINE)] get => new bool4(z, x, z, x); [IN(LINE)] set { z = value.x; x = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxzy { [IN(LINE)] get => new bool4(z, x, z, y); [IN(LINE)] set { z = value.x; x = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxzz { [IN(LINE)] get => new bool4(z, x, z, z); [IN(LINE)] set { z = value.x; x = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zxz_ { [IN(LINE)] get => new bool4(z, x, z, 0); [IN(LINE)] set { z = value.x; x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zx_x { [IN(LINE)] get => new bool4(z, x, 0, x); [IN(LINE)] set { z = value.x; x = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zx_y { [IN(LINE)] get => new bool4(z, x, 0, y); [IN(LINE)] set { z = value.x; x = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zx_z { [IN(LINE)] get => new bool4(z, x, 0, z); [IN(LINE)] set { z = value.x; x = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zx__ { [IN(LINE)] get => new bool4(z, x, 0, 0); [IN(LINE)] set { z = value.x; x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyxx { [IN(LINE)] get => new bool4(z, y, x, x); [IN(LINE)] set { z = value.x; y = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyxy { [IN(LINE)] get => new bool4(z, y, x, y); [IN(LINE)] set { z = value.x; y = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyxz { [IN(LINE)] get => new bool4(z, y, x, z); [IN(LINE)] set { z = value.x; y = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyx_ { [IN(LINE)] get => new bool4(z, y, x, 0); [IN(LINE)] set { z = value.x; y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyyx { [IN(LINE)] get => new bool4(z, y, y, x); [IN(LINE)] set { z = value.x; y = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyyy { [IN(LINE)] get => new bool4(z, y, y, y); [IN(LINE)] set { z = value.x; y = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyyz { [IN(LINE)] get => new bool4(z, y, y, z); [IN(LINE)] set { z = value.x; y = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyy_ { [IN(LINE)] get => new bool4(z, y, y, 0); [IN(LINE)] set { z = value.x; y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyzx { [IN(LINE)] get => new bool4(z, y, z, x); [IN(LINE)] set { z = value.x; y = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyzy { [IN(LINE)] get => new bool4(z, y, z, y); [IN(LINE)] set { z = value.x; y = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyzz { [IN(LINE)] get => new bool4(z, y, z, z); [IN(LINE)] set { z = value.x; y = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zyz_ { [IN(LINE)] get => new bool4(z, y, z, 0); [IN(LINE)] set { z = value.x; y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zy_x { [IN(LINE)] get => new bool4(z, y, 0, x); [IN(LINE)] set { z = value.x; y = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zy_y { [IN(LINE)] get => new bool4(z, y, 0, y); [IN(LINE)] set { z = value.x; y = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zy_z { [IN(LINE)] get => new bool4(z, y, 0, z); [IN(LINE)] set { z = value.x; y = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zy__ { [IN(LINE)] get => new bool4(z, y, 0, 0); [IN(LINE)] set { z = value.x; y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzxx { [IN(LINE)] get => new bool4(z, z, x, x); [IN(LINE)] set { z = value.x; z = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzxy { [IN(LINE)] get => new bool4(z, z, x, y); [IN(LINE)] set { z = value.x; z = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzxz { [IN(LINE)] get => new bool4(z, z, x, z); [IN(LINE)] set { z = value.x; z = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzx_ { [IN(LINE)] get => new bool4(z, z, x, 0); [IN(LINE)] set { z = value.x; z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzyx { [IN(LINE)] get => new bool4(z, z, y, x); [IN(LINE)] set { z = value.x; z = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzyy { [IN(LINE)] get => new bool4(z, z, y, y); [IN(LINE)] set { z = value.x; z = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzyz { [IN(LINE)] get => new bool4(z, z, y, z); [IN(LINE)] set { z = value.x; z = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzy_ { [IN(LINE)] get => new bool4(z, z, y, 0); [IN(LINE)] set { z = value.x; z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzzx { [IN(LINE)] get => new bool4(z, z, z, x); [IN(LINE)] set { z = value.x; z = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzzy { [IN(LINE)] get => new bool4(z, z, z, y); [IN(LINE)] set { z = value.x; z = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzzz { [IN(LINE)] get => new bool4(z, z, z, z); [IN(LINE)] set { z = value.x; z = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zzz_ { [IN(LINE)] get => new bool4(z, z, z, 0); [IN(LINE)] set { z = value.x; z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zz_x { [IN(LINE)] get => new bool4(z, z, 0, x); [IN(LINE)] set { z = value.x; z = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zz_y { [IN(LINE)] get => new bool4(z, z, 0, y); [IN(LINE)] set { z = value.x; z = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zz_z { [IN(LINE)] get => new bool4(z, z, 0, z); [IN(LINE)] set { z = value.x; z = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 zz__ { [IN(LINE)] get => new bool4(z, z, 0, 0); [IN(LINE)] set { z = value.x; z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_xx { [IN(LINE)] get => new bool4(z, 0, x, x); [IN(LINE)] set { z = value.x; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_xy { [IN(LINE)] get => new bool4(z, 0, x, y); [IN(LINE)] set { z = value.x; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_xz { [IN(LINE)] get => new bool4(z, 0, x, z); [IN(LINE)] set { z = value.x; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_x_ { [IN(LINE)] get => new bool4(z, 0, x, 0); [IN(LINE)] set { z = value.x; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_yx { [IN(LINE)] get => new bool4(z, 0, y, x); [IN(LINE)] set { z = value.x; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_yy { [IN(LINE)] get => new bool4(z, 0, y, y); [IN(LINE)] set { z = value.x; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_yz { [IN(LINE)] get => new bool4(z, 0, y, z); [IN(LINE)] set { z = value.x; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_y_ { [IN(LINE)] get => new bool4(z, 0, y, 0); [IN(LINE)] set { z = value.x; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_zx { [IN(LINE)] get => new bool4(z, 0, z, x); [IN(LINE)] set { z = value.x; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_zy { [IN(LINE)] get => new bool4(z, 0, z, y); [IN(LINE)] set { z = value.x; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_zz { [IN(LINE)] get => new bool4(z, 0, z, z); [IN(LINE)] set { z = value.x; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z_z_ { [IN(LINE)] get => new bool4(z, 0, z, 0); [IN(LINE)] set { z = value.x; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z__x { [IN(LINE)] get => new bool4(z, 0, 0, x); [IN(LINE)] set { z = value.x; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z__y { [IN(LINE)] get => new bool4(z, 0, 0, y); [IN(LINE)] set { z = value.x; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z__z { [IN(LINE)] get => new bool4(z, 0, 0, z); [IN(LINE)] set { z = value.x; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 z___ { [IN(LINE)] get => new bool4(z, 0, 0, 0); [IN(LINE)] set { z = value.x; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xxx { [IN(LINE)] get => new bool4(0, x, x, x); [IN(LINE)] set { x = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xxy { [IN(LINE)] get => new bool4(0, x, x, y); [IN(LINE)] set { x = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xxz { [IN(LINE)] get => new bool4(0, x, x, z); [IN(LINE)] set { x = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xx_ { [IN(LINE)] get => new bool4(0, x, x, 0); [IN(LINE)] set { x = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xyx { [IN(LINE)] get => new bool4(0, x, y, x); [IN(LINE)] set { x = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xyy { [IN(LINE)] get => new bool4(0, x, y, y); [IN(LINE)] set { x = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xyz { [IN(LINE)] get => new bool4(0, x, y, z); [IN(LINE)] set { x = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xy_ { [IN(LINE)] get => new bool4(0, x, y, 0); [IN(LINE)] set { x = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xzx { [IN(LINE)] get => new bool4(0, x, z, x); [IN(LINE)] set { x = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xzy { [IN(LINE)] get => new bool4(0, x, z, y); [IN(LINE)] set { x = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xzz { [IN(LINE)] get => new bool4(0, x, z, z); [IN(LINE)] set { x = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _xz_ { [IN(LINE)] get => new bool4(0, x, z, 0); [IN(LINE)] set { x = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _x_x { [IN(LINE)] get => new bool4(0, x, 0, x); [IN(LINE)] set { x = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _x_y { [IN(LINE)] get => new bool4(0, x, 0, y); [IN(LINE)] set { x = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _x_z { [IN(LINE)] get => new bool4(0, x, 0, z); [IN(LINE)] set { x = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _x__ { [IN(LINE)] get => new bool4(0, x, 0, 0); [IN(LINE)] set { x = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yxx { [IN(LINE)] get => new bool4(0, y, x, x); [IN(LINE)] set { y = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yxy { [IN(LINE)] get => new bool4(0, y, x, y); [IN(LINE)] set { y = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yxz { [IN(LINE)] get => new bool4(0, y, x, z); [IN(LINE)] set { y = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yx_ { [IN(LINE)] get => new bool4(0, y, x, 0); [IN(LINE)] set { y = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yyx { [IN(LINE)] get => new bool4(0, y, y, x); [IN(LINE)] set { y = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yyy { [IN(LINE)] get => new bool4(0, y, y, y); [IN(LINE)] set { y = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yyz { [IN(LINE)] get => new bool4(0, y, y, z); [IN(LINE)] set { y = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yy_ { [IN(LINE)] get => new bool4(0, y, y, 0); [IN(LINE)] set { y = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yzx { [IN(LINE)] get => new bool4(0, y, z, x); [IN(LINE)] set { y = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yzy { [IN(LINE)] get => new bool4(0, y, z, y); [IN(LINE)] set { y = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yzz { [IN(LINE)] get => new bool4(0, y, z, z); [IN(LINE)] set { y = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _yz_ { [IN(LINE)] get => new bool4(0, y, z, 0); [IN(LINE)] set { y = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _y_x { [IN(LINE)] get => new bool4(0, y, 0, x); [IN(LINE)] set { y = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _y_y { [IN(LINE)] get => new bool4(0, y, 0, y); [IN(LINE)] set { y = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _y_z { [IN(LINE)] get => new bool4(0, y, 0, z); [IN(LINE)] set { y = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _y__ { [IN(LINE)] get => new bool4(0, y, 0, 0); [IN(LINE)] set { y = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zxx { [IN(LINE)] get => new bool4(0, z, x, x); [IN(LINE)] set { z = value.y; x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zxy { [IN(LINE)] get => new bool4(0, z, x, y); [IN(LINE)] set { z = value.y; x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zxz { [IN(LINE)] get => new bool4(0, z, x, z); [IN(LINE)] set { z = value.y; x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zx_ { [IN(LINE)] get => new bool4(0, z, x, 0); [IN(LINE)] set { z = value.y; x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zyx { [IN(LINE)] get => new bool4(0, z, y, x); [IN(LINE)] set { z = value.y; y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zyy { [IN(LINE)] get => new bool4(0, z, y, y); [IN(LINE)] set { z = value.y; y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zyz { [IN(LINE)] get => new bool4(0, z, y, z); [IN(LINE)] set { z = value.y; y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zy_ { [IN(LINE)] get => new bool4(0, z, y, 0); [IN(LINE)] set { z = value.y; y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zzx { [IN(LINE)] get => new bool4(0, z, z, x); [IN(LINE)] set { z = value.y; z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zzy { [IN(LINE)] get => new bool4(0, z, z, y); [IN(LINE)] set { z = value.y; z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zzz { [IN(LINE)] get => new bool4(0, z, z, z); [IN(LINE)] set { z = value.y; z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _zz_ { [IN(LINE)] get => new bool4(0, z, z, 0); [IN(LINE)] set { z = value.y; z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _z_x { [IN(LINE)] get => new bool4(0, z, 0, x); [IN(LINE)] set { z = value.y; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _z_y { [IN(LINE)] get => new bool4(0, z, 0, y); [IN(LINE)] set { z = value.y; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _z_z { [IN(LINE)] get => new bool4(0, z, 0, z); [IN(LINE)] set { z = value.y; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 _z__ { [IN(LINE)] get => new bool4(0, z, 0, 0); [IN(LINE)] set { z = value.y; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __xx { [IN(LINE)] get => new bool4(0, 0, x, x); [IN(LINE)] set { x = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __xy { [IN(LINE)] get => new bool4(0, 0, x, y); [IN(LINE)] set { x = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __xz { [IN(LINE)] get => new bool4(0, 0, x, z); [IN(LINE)] set { x = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __x_ { [IN(LINE)] get => new bool4(0, 0, x, 0); [IN(LINE)] set { x = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __yx { [IN(LINE)] get => new bool4(0, 0, y, x); [IN(LINE)] set { y = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __yy { [IN(LINE)] get => new bool4(0, 0, y, y); [IN(LINE)] set { y = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __yz { [IN(LINE)] get => new bool4(0, 0, y, z); [IN(LINE)] set { y = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __y_ { [IN(LINE)] get => new bool4(0, 0, y, 0); [IN(LINE)] set { y = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __zx { [IN(LINE)] get => new bool4(0, 0, z, x); [IN(LINE)] set { z = value.z; x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __zy { [IN(LINE)] get => new bool4(0, 0, z, y); [IN(LINE)] set { z = value.z; y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __zz { [IN(LINE)] get => new bool4(0, 0, z, z); [IN(LINE)] set { z = value.z; z = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 __z_ { [IN(LINE)] get => new bool4(0, 0, z, 0); [IN(LINE)] set { z = value.z; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 ___x { [IN(LINE)] get => new bool4(0, 0, 0, x); [IN(LINE)] set { x = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 ___y { [IN(LINE)] get => new bool4(0, 0, 0, y); [IN(LINE)] set { y = value.w; } }
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool4 ___z { [IN(LINE)] get => new bool4(0, 0, 0, z); [IN(LINE)] set { z = value.w; } }
        #endregion

        #endregion


        #region Other
        [IN(LINE)]
        public void CopyTo(Span<bool> destination)
        {
            if (!TryCopyTo(destination)) Throw.ArgumentDestinationTooShort(nameof(destination));
        }
        [IN(LINE)]
        public bool TryCopyTo(Span<bool> destination)
        {
            if (destination.Length < Count) return false;
            destination[0] = x; destination[1] = y; destination[2] = z;
            return true;
        }
        [IN(LINE)] public override int GetHashCode() { return DM.Hash(this); }
        public override bool Equals(object o) { return o is bool3 target && Equals(target); }
        [IN(LINE)] public bool Equals(bool3 a) { return x == a.x && y == a.y && z == a.z; }
        public override string ToString() { return $"bool3({x}, {y}, {z})"; }

        internal class DebuggerProxy
        {
            public bool x, y, z;
            public DebuggerProxy(bool3 v) { x = v.x; y = v.y; z = v.z; }
        }
        #endregion

        #region Enumerator
        public VectorEnumerator<bool, bool3> GetEnumerator() { return new VectorEnumerator<bool, bool3>(this); }
        VectorEnumerator<bool, bool3> IEnumerableVector<bool, bool3>.GetEnumerator() { return new VectorEnumerator<bool, bool3>(this); }
        IEnumerator<bool> IEnumerable<bool>.GetEnumerator() { return new VectorEnumerator<bool, bool3>(this); }
        IEnumerator IEnumerable.GetEnumerator() { return new VectorEnumerator<bool, bool3>(this); }
        #endregion
    }
}
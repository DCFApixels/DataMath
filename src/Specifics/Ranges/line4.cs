#pragma warning disable CS8981
#if DISABLE_DEBUG
#undef DEBUG
#endif
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif
using System;
using System.Diagnostics;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    /// <summary>Four-dimensional float line segment stored as two endpoints; preferred type for clamp, lerp, remap, and range-value APIs.</summary>
#if ENABLE_IL2CPP
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
    [DebuggerTypeProxy(typeof(DebuggerProxy))]
    [Serializable]
    public unsafe partial struct line4 :
        IEquatable<line4>,
        IFormattable,
        IRange4Impl<float, float4>
    {
        public float4 a;
        public float4 b;

        #region IRangeN
        public float4 src
        {
            [IN(LINE)]
            get { return a; }
            [IN(LINE)]
            set
            {
                var direction = b - a;
                a = value;
                b = value + direction;
            }
        }
        public float4 dir
        {
            [IN(LINE)]
            get { return b - a; }
            [IN(LINE)]
            set { b = a + value; }
        }
        float4 IRangeN<float, float4>.a { [IN(LINE)] get { return a; } [IN(LINE)] set { a = value; } }
        float4 IRangeN<float, float4>.b { [IN(LINE)] get { return b; } [IN(LINE)] set { b = value; } }
        public float4 min
        {
            [IN(LINE)]
            get { return DM.Min(a, b); }
            [IN(LINE)]
            set
            {
                var reversed = a > b;
                a = DM.Select(value, a, reversed);
                b = DM.Select(b, value, reversed);
            }
        }
        public float4 max
        {
            [IN(LINE)]
            get { return DM.Max(a, b); }
            [IN(LINE)]
            set
            {
                var reversed = a > b;
                a = DM.Select(a, value, reversed);
                b = DM.Select(value, b, reversed);
            }
        }
        public float4 center
        {
            [IN(LINE)]
            get { return a * 0.5f + b * 0.5f; }
            [IN(LINE)]
            set
            {
                var halfSize = b * 0.5f - a * 0.5f;
                a = value - halfSize;
                b = value + halfSize;
            }
        }
        bool IRangeN.IsVectorN { [IN(LINE)] get { return true; } }
        object IRangeN.GetSrcRaw() { return src; }
        object IRangeN.GetDirRaw() { return dir; }
        void IRangeN.SetSrcRaw(object raw) { src = (float4)raw; }
        void IRangeN.SetDirRaw(object raw) { dir = (float4)raw; }
        [IN(LINE)] Type IRangeN.GetComponentType() { return typeof(float4); }
        #endregion

        #region Constructors
        [IN(LINE)] public line4(float4 a, float4 b) { this.a = a; this.b = b; }
        [IN(LINE)] public line4(ray4 a) { this.a = a.a; this.b = a.b; }
        #endregion

        #region operators
        [IN(LINE)] public static bool operator ==(line4 a, line4 b) { return DM.All(a.a == b.a) && DM.All(a.b == b.b); }
        [IN(LINE)] public static bool operator !=(line4 a, line4 b) { return !(a == b); }

        [IN(LINE)] public static line4 operator -(line4 range, float v) { return new line4(range.a - v, range.b - v); }
        [IN(LINE)] public static line4 operator +(line4 range, float v) { return new line4(range.a + v, range.b + v); }
        [IN(LINE)] public static line4 operator /(line4 range, float v) { return new line4(range.a / v, range.b / v); }
        [IN(LINE)] public static line4 operator *(line4 range, float v) { return new line4(range.a * v, range.b * v); }

        [IN(LINE)] public static implicit operator ray4(line4 a) { return new ray4(a); }
        #endregion

        #region Other
        [IN(LINE)] public override int GetHashCode() { return unchecked((DM.Hash(a) * 397) ^ DM.Hash(b)); }
        public override bool Equals(object o) { return o is line4 target && Equals(target); }
        [IN(LINE)] public bool Equals(line4 a) { return this.a.Equals(a.a) && b.Equals(a.b); }
        [IN(LINE)] public override string ToString() { return $"{nameof(line4)}({a}, {b})"; }
        [IN(LINE)]
        public string ToString(string format, IFormatProvider formatProvider)
        {
            return $"{nameof(line4)}({a.ToString(format, formatProvider)}, {b.ToString(format, formatProvider)})";
        }
        internal class DebuggerProxy
        {
            public float4 a, b;
            public DebuggerProxy(line4 v) { a = v.a; b = v.b; }
        }
        #endregion
    }
}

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
    /// <summary>One-dimensional integer range stored as start point plus displacement; use intline1 for endpoint/range-value APIs.</summary>
#if ENABLE_IL2CPP
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
    [DebuggerTypeProxy(typeof(DebuggerProxy))]
    [Serializable]
    public unsafe partial struct intray1 :
        IEquatable<intray1>,
        IFormattable,
        IRange1Impl<int>
    {
        #region Consts
        public static readonly intray1 zero = new intray1(0, 0);
        public static readonly intray1 one = new intray1(0, 1);
        #endregion

        public int src;
        public int dir;

        #region IRangeN
        public int a
        {
            [IN(LINE)]
            get { return src; }
            [IN(LINE)]
            set { int endPoint = b; src = value; dir = endPoint - src; }
        }
        public int b
        {
            [IN(LINE)]
            get { return src + dir; }
            [IN(LINE)]
            set { dir = value - src; }
        }
        public int min
        {
            [IN(LINE)]
            get { return DM.Min(a, b); }
            [IN(LINE)]
            set { var line = new intline1(this); line.min = value; this = new intray1(line); }
        }
        public int max
        {
            [IN(LINE)]
            get { return DM.Max(a, b); }
            [IN(LINE)]
            set { var line = new intline1(this); line.max = value; this = new intray1(line); }
        }
        public float center
        {
            [IN(LINE)]
            get { return src + dir * 0.5f; }
        }
        int IRangeN<int, int>.src { [IN(LINE)] get { return src; } [IN(LINE)] set { src = value; } }
        int IRangeN<int, int>.dir { [IN(LINE)] get { return dir; } [IN(LINE)] set { dir = value; } }
        bool IRangeN.IsVectorN { [IN(LINE)] get { return false; } }
        object IRangeN.GetSrcRaw() { return src; }
        object IRangeN.GetDirRaw() { return dir; }
        void IRangeN.SetSrcRaw(object raw) { src = (int)raw; }
        void IRangeN.SetDirRaw(object raw) { dir = (int)raw; }
        [IN(LINE)] Type IRangeN.GetComponentType() { return typeof(int); }
        #endregion

        #region Constructors
        [IN(LINE)] public intray1(int src, int dir) { this.src = src; this.dir = dir; }
        [IN(LINE)] public intray1(ray1 ray) { src = (int)ray.src; dir = (int)ray.dir; }
        [IN(LINE)] public intray1(intline1 a) { src = a.src; dir = a.dir; }
        #endregion

        #region operators
        [IN(LINE)] public static bool operator ==(intray1 a, intray1 b) { return a.Equals(b); }
        [IN(LINE)] public static bool operator !=(intray1 a, intray1 b) { return !a.Equals(b); }

        [IN(LINE)] public static intray1 operator -(intray1 range, int v) { return new intray1(range.src - v, range.dir); }
        [IN(LINE)] public static intray1 operator +(intray1 range, int v) { return new intray1(range.src + v, range.dir); }
        [IN(LINE)] public static intray1 operator /(intray1 range, int v) { return new intray1(range.src / v, range.dir / v); }
        [IN(LINE)] public static intray1 operator *(intray1 range, int v) { return new intray1(range.src * v, range.dir * v); }
        [IN(LINE)] public static implicit operator intline1(intray1 a) { return new intline1(a); }
        #endregion

        #region Other
        [IN(LINE)] public override int GetHashCode() { return unchecked((DM.Hash(src) * 397) ^ DM.Hash(dir)); }
        public override bool Equals(object o) { return o is intray1 target && Equals(target); }
        [IN(LINE)] public bool Equals(intray1 a) { return src == a.src && dir == a.dir; }
        [IN(LINE)] public override string ToString() { return $"{nameof(intray1)}({src}, {dir})"; }
        [IN(LINE)]
        public string ToString(string format, IFormatProvider formatProvider)
        {
            return $"{nameof(intray1)}({src.ToString(format, formatProvider)}, {dir.ToString(format, formatProvider)})";
        }
        internal class DebuggerProxy
        {
            public int src, dir;
            public DebuggerProxy(intray1 v) { src = v.src; dir = v.dir; }
        }
        #endregion
    }
}

#pragma warning disable CS8981
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    public partial struct bool3
    {
        #region Convert operators
        [IN(LINE)] public static implicit operator bool3(Axis v) => new bool3(v);
        [IN(LINE)] public static implicit operator bool3((bool, bool, bool) v) => new bool3(v);

        [IN(LINE)] public static implicit operator bool3(bool v) => new bool3(v);
        //[IN(LINE)] public static implicit operator bool3(bool3 v) => new bool3(v);
        [IN(LINE)] public static implicit operator bool3(int v) => new bool3(v);
        [IN(LINE)] public static implicit operator bool3(int3 v) => new bool3(v);
        [IN(LINE)] public static explicit operator bool3(uint v) => new bool3(v);
        [IN(LINE)] public static explicit operator bool3(uint3 v) => new bool3(v);
        [IN(LINE)] public static explicit operator bool3(float v) => new bool3(v);
        [IN(LINE)] public static explicit operator bool3(float3 v) => new bool3(v);
        [IN(LINE)] public static explicit operator bool3(double v) => new bool3(v);
        [IN(LINE)] public static explicit operator bool3(double3 v) => new bool3(v);
        #endregion

        public bool3(Axis v)
        {
            switch (v)
            {
                case Axis.X: x = true; y = false; z = false; break;
                case Axis.Y: x = false; y = true; z = false; break;
                case Axis.Z: x = false; y = false; z = true; break;
                default: x = false; y = false; z = false; break;
            }
        }

        // An underscore or a missing source component contributes zero.
        [IN(LINE)]
        internal bool SwizzleComponent(int selector)
        {
            int index = (selector & 7) - 1;
            return (uint)index < Count ? this[index] : default;
        }

        public bool3(bool v, Swizzle swizzle) : this()
        {
            int swizzleRaw = (int)swizzle;
            x = (swizzleRaw & 7) == 1 ? v : default; swizzleRaw >>= 3;
            y = (swizzleRaw & 7) == 1 ? v : default; swizzleRaw >>= 3;
            z = (swizzleRaw & 7) == 1 ? v : default;
        }
        public bool3(bool2 v, Swizzle swizzle) : this()
        {
            int swizzleRaw = (int)swizzle;
            x = v.SwizzleComponent(swizzleRaw); swizzleRaw >>= 3;
            y = v.SwizzleComponent(swizzleRaw); swizzleRaw >>= 3;
            z = v.SwizzleComponent(swizzleRaw);
        }
        public bool3(bool3 v, Swizzle swizzle) : this()
        {
            int swizzleRaw = (int)swizzle;
            x = v.SwizzleComponent(swizzleRaw); swizzleRaw >>= 3;
            y = v.SwizzleComponent(swizzleRaw); swizzleRaw >>= 3;
            z = v.SwizzleComponent(swizzleRaw);
        }
        public bool3(bool4 v, Swizzle swizzle) : this()
        {
            int swizzleRaw = (int)swizzle;
            x = v.SwizzleComponent(swizzleRaw); swizzleRaw >>= 3;
            y = v.SwizzleComponent(swizzleRaw); swizzleRaw >>= 3;
            z = v.SwizzleComponent(swizzleRaw);
        }
    }

    public static partial class DM
    {
        [IN(LINE)] public static bool3 Bool3((bool, bool, bool) v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(bool v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(bool3 v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(int v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(int3 v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(uint v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(uint3 v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(float v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(float3 v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(double v) => new bool3(v);
        [IN(LINE)] public static bool3 Bool3(double3 v) => new bool3(v);
    }

    public static partial class DMBasic
    {

    }
}

using DCFApixels.DataMath.Core;
using System;
using System.Collections.Generic;

namespace DCFApixels.DataMath.Core
{
    [System.Serializable]
    public struct Weighted<T> : IWeighted
    {
        public T Value;
        public float Weight;
        float IWeighted.Weight => Weight;
    }
    public interface IWeighted
    {
        public float Weight { get; }
    }
}

namespace DCFApixels.DataMath
{
    #region Enums
    public enum AADirection
    {
        Left,
        Right,
        Down,
        Up,
        Back,
        Forward,
        Before,
        After,
    }
    [Flags]
    public enum AADirectionFlags
    {
        None = 0,
        Left = 1 << 0,
        Right = 1 << 1,
        Down = 1 << 2,
        Up = 1 << 3,
        Back = 1 << 4,
        Forward = 1 << 5,
        Before = 1 << 6,
        After = 1 << 7,
        All = Left | Right | Down | Up | Back | Forward | Before | After,
    }
    public enum Axis { X, Y, Z, W, }
    [Flags]
    public enum AxisFlags
    {
        None = 0,
        X = 1 << 0,
        Y = 1 << 1,
        Z = 1 << 2,
        W = 1 << 3,
        All = X | Y | Z | W,
    }
    public enum AxisOrder
    {
        XYZW,
        YXZW,
        XZYW,
        ZXYW,
        YZXW,
        ZYXW,

        XYWZ,
        YXWZ,
        XWYZ,
        WXYZ,
        YWXZ,
        WYXZ,

        XZWY,
        ZXWY,
        XWZY,
        WXZY,
        ZWXY,
        WZXY,

        YZWX,
        ZYWX,
        YWZX,
        WYZX,
        ZWYX,
        WZYX,

        XYZ = XYZW,
        XZY = XZYW,
        YXZ = YXZW,
        YZX = YZXW,
        ZXY = ZXYW,
        ZYX = ZYXW,

        XY = XYZW,
        YX = YXZW,

        X = XYZW,
    }
    public enum RotationOrder : byte
    {
        XYZ,
        XZY,
        YXZ,
        YZX,
        ZXY,
        ZYX,
        Default = ZXY,
    };
    #endregion

    #region Enum_ctors
    public readonly ref struct Axis_ctor
    {
        public readonly Axis Value;
        public Axis_ctor(Axis a) { Value = a; }
        public Axis_ctor(AxisFlags a, Axis defaultValue = Axis.X)
        {
            switch (a)
            {
                case AxisFlags.X: Value = Axis.X; return;
                case AxisFlags.Y: Value = Axis.Y; return;
                case AxisFlags.Z: Value = Axis.Z; return;
                case AxisFlags.W: Value = Axis.W; return;
                default: Value = defaultValue; return;
            }
        }
        public static implicit operator Axis(Axis_ctor a) { return a.Value; }
        public static Axis operator ~(Axis_ctor a) { return ~a.Value; }
        public static Axis operator &(Axis_ctor a, Axis_ctor b) { return a.Value & b.Value; }
        public static Axis operator |(Axis_ctor a, Axis_ctor b) { return a.Value | b.Value; }
    }
    public readonly ref struct AxisFlags_ctor
    {
        public readonly AxisFlags Value;
        public AxisFlags_ctor(AxisFlags a) { Value = a; }
        public AxisFlags_ctor(Axis a, AxisFlags defaultValue = AxisFlags.None)
        {
            switch (a)
            {
                case Axis.X: Value = AxisFlags.X; return;
                case Axis.Y: Value = AxisFlags.Y; return;
                case Axis.Z: Value = AxisFlags.Z; return;
                case Axis.W: Value = AxisFlags.W; return;
                default: Value = defaultValue; return;
            }
        }
        public static implicit operator AxisFlags(AxisFlags_ctor a) { return a.Value; }
        public static AxisFlags operator ~(AxisFlags_ctor a) { return ~a.Value; }
        public static AxisFlags operator &(AxisFlags_ctor a, AxisFlags_ctor b) { return a.Value & b.Value; }
        public static AxisFlags operator |(AxisFlags_ctor a, AxisFlags_ctor b) { return a.Value | b.Value; }
    }

    public readonly ref struct AADirection_ctor
    {
        public readonly AADirection Value;
        public AADirection_ctor(AADirection a) { Value = a; }
        public AADirection_ctor(AADirectionFlags a, AADirection defaultValue = AADirection.Right)
        {
            switch (a)
            {
                case AADirectionFlags.Left: Value = AADirection.Left; return;
                case AADirectionFlags.Right: Value = AADirection.Right; return;
                case AADirectionFlags.Down: Value = AADirection.Down; return;
                case AADirectionFlags.Up: Value = AADirection.Up; return;
                case AADirectionFlags.Back: Value = AADirection.Back; return;
                case AADirectionFlags.Forward: Value = AADirection.Forward; return;
                case AADirectionFlags.Before: Value = AADirection.Before; return;
                case AADirectionFlags.After: Value = AADirection.After; return;
                default: Value = defaultValue; return;
            }
        }
        public AADirection_ctor(Axis a, AADirection defaultValue = AADirection.Right)
        {
            switch (a)
            {
                case Axis.X: Value = AADirection.Right; return;
                case Axis.Y: Value = AADirection.Up; return;
                case Axis.Z: Value = AADirection.Forward; return;
                case Axis.W: Value = AADirection.After; return;
                default: Value = defaultValue; return;
            }
        }
        public static implicit operator AADirection(AADirection_ctor a) { return a.Value; }
        public static AADirection operator ~(AADirection_ctor a) { return ~a.Value; }
        public static AADirection operator &(AADirection_ctor a, AADirection_ctor b) { return a.Value & b.Value; }
        public static AADirection operator |(AADirection_ctor a, AADirection_ctor b) { return a.Value | b.Value; }
    }
    public readonly ref struct AADirectionFlags_ctor
    {
        public readonly AADirectionFlags Value;
        public AADirectionFlags_ctor(AADirectionFlags a) { Value = a; }
        public AADirectionFlags_ctor(AADirection a, AADirectionFlags defaultValue = AADirectionFlags.None)
        {
            switch (a)
            {
                case AADirection.Left: Value = AADirectionFlags.Left; return;
                case AADirection.Right: Value = AADirectionFlags.Right; return;
                case AADirection.Down: Value = AADirectionFlags.Down; return;
                case AADirection.Up: Value = AADirectionFlags.Up; return;
                case AADirection.Back: Value = AADirectionFlags.Back; return;
                case AADirection.Forward: Value = AADirectionFlags.Forward; return;
                case AADirection.Before: Value = AADirectionFlags.Before; return;
                case AADirection.After: Value = AADirectionFlags.After; return;
                default: Value = defaultValue; return;
            }
        }
        public static implicit operator AADirectionFlags(AADirectionFlags_ctor a) { return a.Value; }
        public static AADirectionFlags operator ~(AADirectionFlags_ctor a) { return ~a.Value; }
        public static AADirectionFlags operator &(AADirectionFlags_ctor a, AADirectionFlags_ctor b) { return a.Value & b.Value; }
        public static AADirectionFlags operator |(AADirectionFlags_ctor a, AADirectionFlags_ctor b) { return a.Value | b.Value; }
    }
    #endregion

    /// <summary>Projects a unit direction onto the requested axes. Missing axes contribute zero.</summary>
    public static class AADirectionExt
    {
        public static int ToInt1(this AADirection self) { return new int2(self).x; }
        public static int2 ToInt2(this AADirection self) { return new int2(self); }
        public static int3 ToInt3(this AADirection self) { return new int3(self); }
        public static int4 ToInt4(this AADirection self) { return new int4(self); }
    }

    public static partial class DM
    {
        private const AADirectionFlags NegativeDirections = AADirectionFlags.Left | AADirectionFlags.Down |
            AADirectionFlags.Back | AADirectionFlags.Before;
        private const AADirectionFlags PositiveDirections = AADirectionFlags.All ^ NegativeDirections;

        public static int Sign(AADirection a)
        {
            switch (a)
            {
                case AADirection.Left:
                case AADirection.Down:
                case AADirection.Back:
                case AADirection.Before:
                    return -1;
                case AADirection.Right:
                case AADirection.Up:
                case AADirection.Forward:
                case AADirection.After:
                    return 1;
                default: return 0;
            }
        }
        public static AADirection Abs(AADirection a)
        {
            switch (a)
            {
                case AADirection.Left: return AADirection.Right;
                case AADirection.Down: return AADirection.Up;
                case AADirection.Back: return AADirection.Forward;
                case AADirection.Before: return AADirection.After;
                default: return a;
            }
        }
        public static AADirectionFlags Abs(AADirectionFlags a)
        {
            return (a & PositiveDirections) | (AADirectionFlags)((int)(a & NegativeDirections) << 1);
        }
        public static AADirection Negation(AADirection a)
        {
            switch (a)
            {
                case AADirection.Left: return AADirection.Right;
                case AADirection.Right: return AADirection.Left;
                case AADirection.Down: return AADirection.Up;
                case AADirection.Up: return AADirection.Down;
                case AADirection.Back: return AADirection.Forward;
                case AADirection.Forward: return AADirection.Back;
                case AADirection.Before: return AADirection.After;
                case AADirection.After: return AADirection.Before;
                default: return a;
            }
        }
        public static AADirectionFlags Negation(AADirectionFlags a)
        {
            return (AADirectionFlags)(((int)(a & NegativeDirections) << 1) | ((int)(a & PositiveDirections) >> 1));
        }

        // Each possible mask owns one contiguous slice. No locking or per-mask objects.
        private static class FlagLookup
        {
            internal static readonly AADirection[] Directions = new AADirection[256 * 8];
            internal static readonly Axis[] Axes = new Axis[16 * 4];

            static FlagLookup()
            {
                for (int mask = 1; mask < 256; mask++)
                {
                    int pos = mask * 8;
                    for (int i = 0; i < 8; i++)
                        if ((mask & (1 << i)) != 0) Directions[pos++] = (AADirection)i;
                }
                for (int mask = 1; mask < 16; mask++)
                {
                    int pos = mask * 4;
                    for (int i = 0; i < 4; i++)
                        if ((mask & (1 << i)) != 0) Axes[pos++] = (Axis)i;
                }
            }
        }

        public static ReadOnlySpan<AADirection> Decompose(AADirectionFlags flags)
        {
            int mask = (int)(flags & AADirectionFlags.All);
            return new ReadOnlySpan<AADirection>(FlagLookup.Directions, mask * 8, DMBits.Count((uint)mask));
        }
        public static ReadOnlySpan<Axis> Decompose(AxisFlags flags)
        {
            int mask = (int)(flags & AxisFlags.All);
            return new ReadOnlySpan<Axis>(FlagLookup.Axes, mask * 4, DMBits.Count((uint)mask));
        }

        private static int SampleIndex(int count, float value)
        {
            if (count == 0) throw new ArgumentException("Cannot sample an empty collection.");
            if (!(value > 0f)) return 0;
            return value >= 1f ? count - 1 : (int)((double)count * value);
        }

        public static T GetRandom<T>(this IList<T> array, float value)
        {
            return array[SampleIndex(array.Count, value)];
        }
        public static ref T GetRandom<T>(this T[] array, float value)
        {
            return ref array[SampleIndex(array.Length, value)];
        }
        public static ref readonly T GetRandom<T>(this ReadOnlySpan<T> array, float value)
        {
            return ref array[SampleIndex(array.Length, value)];
        }

        // Positive, finite weights own half-open intervals. A sample of 1 selects
        // the last positive weight. With no usable weights use the uniform rule.
        private static int WeightedIndex<T>(ReadOnlySpan<T> span, IList<T> list, float value) where T : IWeighted
        {
            int count = list == null ? span.Length : list.Count;
            double total = 0;
            int last = -1;
            for (int i = 0; i < count; i++)
            {
                float weight = list == null ? span[i].Weight : list[i].Weight;
                if (!(weight > 0f) || float.IsInfinity(weight)) continue;
                total += weight;
                last = i;
            }
            if (last < 0) return SampleIndex(count, value);
            if (value >= 1f) return last;

            double target = value > 0f ? value * total : 0;
            double sum = 0;
            for (int i = 0; i < last; i++)
            {
                float weight = list == null ? span[i].Weight : list[i].Weight;
                if (!(weight > 0f) || float.IsInfinity(weight)) continue;
                sum += weight;
                if (target < sum) return i;
            }
            return last;
        }
        public static T GetRandomWeighted<T>(this IList<T> array, float value) where T : IWeighted
        {
            return array[WeightedIndex(default, array, value)];
        }
        public static ref T GetRandomWeighted<T>(this T[] array, float value) where T : IWeighted
        {
            return ref array[WeightedIndex<T>(array, null, value)];
        }
        public static ref readonly T GetRandomWeighted<T>(this ReadOnlySpan<T> array, float value) where T : IWeighted
        {
            return ref array[WeightedIndex(array, null, value)];
        }
    }

    public static partial class DMGrid
    {
        public static readonly int2[] NeighborOffsetsCross = new int2[]
        {
            int2.left, int2.right, int2.down, int2.up,
        };
        public static readonly int2[] NeighborOffsetsCube = new int2[]
        {
            int2.left + int2.down,
            int2.down,
            int2.right + int2.down,
            int2.left,
            int2.right,
            int2.left + int2.up,
            int2.up,
            int2.right + int2.up,
        };
        public static ref T Get<T>(this T[] array, int pos, int size, AxisOrder order = AxisOrder.X) { return ref array[ToIndex(pos, size, order)]; }
        public static ref T Get<T>(this T[] array, int2 pos, int2 size, AxisOrder order = AxisOrder.XY) { return ref array[ToIndex(pos, size, order)]; }
        public static ref T Get<T>(this T[] array, int3 pos, int3 size, AxisOrder order = AxisOrder.XYZ) { return ref array[ToIndex(pos, size, order)]; }
        public static ref T Get<T>(this T[] array, int4 pos, int4 size, AxisOrder order = AxisOrder.XYZW) { return ref array[ToIndex(pos, size, order)]; }
        public static int ToIndex(int pos, int size, AxisOrder order = AxisOrder.X) { return pos; }
        public static int ToIndex(int2 pos, int2 size, AxisOrder order = AxisOrder.XY)
        {
            switch (order)
            {
                case AxisOrder.XY: return pos.x + pos.y * size.x;
                case AxisOrder.YX: return pos.y + pos.x * size.y;
                default: throw new System.ArgumentException($"Неизвестный порядок осей: {order}", nameof(order));
            }
        }
        public static int ToIndex(int3 pos, int3 size, AxisOrder order = AxisOrder.XYZ)
        {
            switch (order)
            {
                case AxisOrder.XYZ: return pos.x + pos.y * size.x + pos.z * size.x * size.y;
                case AxisOrder.XZY: return pos.x + pos.z * size.x + pos.y * size.x * size.z;
                case AxisOrder.YXZ: return pos.y + pos.x * size.y + pos.z * size.y * size.x;
                case AxisOrder.YZX: return pos.y + pos.z * size.y + pos.x * size.y * size.z;
                case AxisOrder.ZXY: return pos.z + pos.x * size.z + pos.y * size.z * size.x;
                case AxisOrder.ZYX: return pos.z + pos.y * size.z + pos.x * size.z * size.y;
                default: throw new System.ArgumentException($"Неизвестный порядок осей: {order}", nameof(order));
            }
        }
        private static int4 Axes(AxisOrder order)
        {
            switch (order)
            {
                case AxisOrder.XYZW: return new int4(0, 1, 2, 3);
                case AxisOrder.YXZW: return new int4(1, 0, 2, 3);
                case AxisOrder.XZYW: return new int4(0, 2, 1, 3);
                case AxisOrder.ZXYW: return new int4(2, 0, 1, 3);
                case AxisOrder.YZXW: return new int4(1, 2, 0, 3);
                case AxisOrder.ZYXW: return new int4(2, 1, 0, 3);
                case AxisOrder.XYWZ: return new int4(0, 1, 3, 2);
                case AxisOrder.YXWZ: return new int4(1, 0, 3, 2);
                case AxisOrder.XWYZ: return new int4(0, 3, 1, 2);
                case AxisOrder.WXYZ: return new int4(3, 0, 1, 2);
                case AxisOrder.YWXZ: return new int4(1, 3, 0, 2);
                case AxisOrder.WYXZ: return new int4(3, 1, 0, 2);
                case AxisOrder.XZWY: return new int4(0, 2, 3, 1);
                case AxisOrder.ZXWY: return new int4(2, 0, 3, 1);
                case AxisOrder.XWZY: return new int4(0, 3, 2, 1);
                case AxisOrder.WXZY: return new int4(3, 0, 2, 1);
                case AxisOrder.ZWXY: return new int4(2, 3, 0, 1);
                case AxisOrder.WZXY: return new int4(3, 2, 0, 1);
                case AxisOrder.YZWX: return new int4(1, 2, 3, 0);
                case AxisOrder.ZYWX: return new int4(2, 1, 3, 0);
                case AxisOrder.YWZX: return new int4(1, 3, 2, 0);
                case AxisOrder.WYZX: return new int4(3, 1, 2, 0);
                case AxisOrder.ZWYX: return new int4(2, 3, 1, 0);
                case AxisOrder.WZYX: return new int4(3, 2, 1, 0);
                default: throw new ArgumentOutOfRangeException(nameof(order));
            }
        }

        public static int ToIndex(int4 pos, int4 size, AxisOrder order = AxisOrder.XYZW)
        {
            int4 a = Axes(order);
            return pos[a.x] + size[a.x] * (pos[a.y] + size[a.y] * (pos[a.z] + size[a.z] * pos[a.w]));
        }

        public static int4 FromIndex(int index, int4 size, AxisOrder order = AxisOrder.XYZW)
        {
            int4 a = Axes(order);
            int4 result = default;
            result[a.x] = index % size[a.x];
            index /= size[a.x];
            result[a.y] = index % size[a.y];
            index /= size[a.y];
            result[a.z] = index % size[a.z];
            result[a.w] = index / size[a.z];
            return result;
        }

        public static int FromIndex(int index, int size, AxisOrder order = AxisOrder.X) { return index; }
        public static int2 FromIndex(int index, int2 size, AxisOrder order = AxisOrder.XY)
        {
            int2 result;
            switch (order)
            {
                case AxisOrder.XY:
                    result.x = index % size.x;
                    index /= size.x;
                    result.y = index;
                    break;

                case AxisOrder.YX:
                    result.y = index % size.y;
                    index /= size.y;
                    result.x = index;
                    break;

                default:
                    throw new System.ArgumentException($"Неизвестный порядок осей: {order}", nameof(order));
            }

            return result;
        }
        public static int3 FromIndex(int index, int3 size, AxisOrder order = AxisOrder.XYZ)
        {
            int3 result;
            switch (order)
            {
                case AxisOrder.XYZ:
                    result.x = index % size.x;
                    index /= size.x;
                    result.y = index % size.y;
                    index /= size.y;
                    result.z = index;
                    break;

                case AxisOrder.XZY:
                    result.x = index % size.x;
                    index /= size.x;
                    result.z = index % size.z;
                    index /= size.z;
                    result.y = index;
                    break;

                case AxisOrder.YXZ:
                    result.y = index % size.y;
                    index /= size.y;
                    result.x = index % size.x;
                    index /= size.x;
                    result.z = index;
                    break;

                case AxisOrder.YZX:
                    result.y = index % size.y;
                    index /= size.y;
                    result.z = index % size.z;
                    index /= size.z;
                    result.x = index;
                    break;

                case AxisOrder.ZXY:
                    result.z = index % size.z;
                    index /= size.z;
                    result.x = index % size.x;
                    index /= size.x;
                    result.y = index;
                    break;

                case AxisOrder.ZYX:
                    result.z = index % size.z;
                    index /= size.z;
                    result.y = index % size.y;
                    index /= size.y;
                    result.x = index;
                    break;

                default:
                    throw new System.ArgumentException($"Неизвестный порядок осей: {order}", nameof(order));
            }

            return result;
        }
        public static bool Contains(int pos, int gridSize) { return DM.All(pos >= 0) && DM.All(pos < gridSize); }
        public static bool Contains(int2 pos, int2 gridSize) { return DM.All(pos >= 0) && DM.All(pos < gridSize); }
        public static bool Contains(int3 pos, int3 gridSize) { return DM.All(pos >= 0) && DM.All(pos < gridSize); }
        public static bool Contains(int4 pos, int4 gridSize) { return DM.All(pos >= 0) && DM.All(pos < gridSize); }

        public static bool Contains(int pos, int size, int gridSize) { return DM.All(pos >= 0) && DM.All(size >= 0) && DM.All(size <= gridSize) && DM.All(pos <= gridSize - size); }
        public static bool Contains(int2 pos, int2 size, int2 gridSize) { return DM.All(pos >= 0) && DM.All(size >= 0) && DM.All(size <= gridSize) && DM.All(pos <= gridSize - size); }
        public static bool Contains(int3 pos, int3 size, int3 gridSize) { return DM.All(pos >= 0) && DM.All(size >= 0) && DM.All(size <= gridSize) && DM.All(pos <= gridSize - size); }
        public static bool Contains(int4 pos, int4 size, int4 gridSize) { return DM.All(pos >= 0) && DM.All(size >= 0) && DM.All(size <= gridSize) && DM.All(pos <= gridSize - size); }

        public static bool Overlaps(int pos, int size, int gridSize) { return DM.All(size > 0) && DM.All(gridSize > 0) && DM.All(pos > -size) && DM.All(pos < gridSize); }
        public static bool Overlaps(int2 pos, int2 size, int2 gridSize) { return DM.All(size > 0) && DM.All(gridSize > 0) && DM.All(pos > -size) && DM.All(pos < gridSize); }
        public static bool Overlaps(int3 pos, int3 size, int3 gridSize) { return DM.All(size > 0) && DM.All(gridSize > 0) && DM.All(pos > -size) && DM.All(pos < gridSize); }
        public static bool Overlaps(int4 pos, int4 size, int4 gridSize) { return DM.All(size > 0) && DM.All(gridSize > 0) && DM.All(pos > -size) && DM.All(pos < gridSize); }

        public static int Clamp(int pos, int gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize, 1) - 1); }
        public static int2 Clamp(int2 pos, int2 gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize, 1) - 1); }
        public static int3 Clamp(int3 pos, int3 gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize, 1) - 1); }
        public static int4 Clamp(int4 pos, int4 gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize, 1) - 1); }

        public static int Clamp(int pos, int size, int gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize - size, 0)); }
        public static int2 Clamp(int2 pos, int2 size, int2 gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize - size, 0)); }
        public static int3 Clamp(int3 pos, int3 size, int3 gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize - size, 0)); }
        public static int4 Clamp(int4 pos, int4 size, int4 gridSize) { return DM.Clamp(pos, 0, DM.Max(gridSize - size, 0)); }


        public static int ClampOverlaps(int pos, int size, int gridSize) { return DM.Clamp(pos, -size + 1, gridSize - 1); }
        public static int2 ClampOverlaps(int2 pos, int2 size, int2 gridSize) { return DM.Clamp(pos, -size + 1, gridSize - 1); }
        public static int3 ClampOverlaps(int3 pos, int3 size, int3 gridSize) { return DM.Clamp(pos, -size + 1, gridSize - 1); }
        public static int4 ClampOverlaps(int4 pos, int4 size, int4 gridSize) { return DM.Clamp(pos, -size + 1, gridSize - 1); }

        public static int LinearSize(int gridSize) => gridSize;
        public static int LinearSize(int2 gridSize) => checked(gridSize.x * gridSize.y);
        public static int LinearSize(int3 gridSize) => checked(gridSize.x * gridSize.y * gridSize.z);
        public static int LinearSize(int4 gridSize) => checked(gridSize.x * gridSize.y * gridSize.z * gridSize.w);

        // Kept for callers using the original spelling.
        public static int LineralSize(int gridSize) => LinearSize(gridSize);
        public static int LineralSize(int2 gridSize) => LinearSize(gridSize);
        public static int LineralSize(int3 gridSize) => LinearSize(gridSize);
        public static int LineralSize(int4 gridSize) => LinearSize(gridSize);

        public static bool IsIndexValid(int index, int gridSize) => index >= 0 && index < gridSize;
        public static bool IsIndexValid(int index, int2 gridSize) =>
            index >= 0 && gridSize.x > 0 && index / gridSize.x < gridSize.y;
        public static bool IsIndexValid(int index, int3 gridSize) =>
            index >= 0 && gridSize.x > 0 && gridSize.y > 0 && index / gridSize.x / gridSize.y < gridSize.z;
        public static bool IsIndexValid(int index, int4 gridSize) =>
            index >= 0 && gridSize.x > 0 && gridSize.y > 0 && gridSize.z > 0 && index / gridSize.x / gridSize.y / gridSize.z < gridSize.w;

        public static int RemapIndex(int2 subGridMin, int2 subGridSize, int subIndex, int2 size, AxisOrder order = AxisOrder.XY)
        {
            return ToIndex(subGridMin + FromIndex(subIndex, subGridSize, order), size, order);
        }
        public static int RemapIndex(int3 subGridMin, int3 subGridSize, int subIndex, int3 size, AxisOrder order = AxisOrder.XYZ)
        {
            return ToIndex(subGridMin + FromIndex(subIndex, subGridSize, order), size, order);
        }
        public static int RemapIndex(int4 subGridMin, int4 subGridSize, int subIndex, int4 size, AxisOrder order = AxisOrder.XYZW)
        {
            return ToIndex(subGridMin + FromIndex(subIndex, subGridSize, order), size, order);
        }
    }
}

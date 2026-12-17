using System;
using System.Collections.Generic;
using DCFApixels.DataMath;
using DCFApixels.DataMath.Core;

public static class GridTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Grid " + name);
            count++;
        }

        for (int mask = 0; mask <= 255; mask++)
        {
            var flags = (AADirectionFlags)mask;
            int expected = 0;
            foreach (var direction in DM.Decompose(flags)) expected |= 1 << (int)direction;
            Check(expected == mask, "decompose directions");
            Check(DM.Negation(DM.Negation(flags)) == flags, "negation");
            Check((int)DM.Abs(flags) == ((mask & 170) | ((mask & 85) << 1)), "absolute directions");
            int axes = 0;
            foreach (var axis in DM.Decompose((AxisFlags)mask)) axes |= 1 << (int)axis;
            Check(axes == (mask & 15), "decompose axes");
        }
        Check((new AxisFlags_ctor(AxisFlags.X | AxisFlags.Z) & new AxisFlags_ctor(AxisFlags.Y | AxisFlags.Z)) == AxisFlags.Z, "axis mask");
        Check((new AADirectionFlags_ctor(AADirection.Left) & new AADirectionFlags_ctor(AADirection.Right)) == AADirectionFlags.None, "direction mask");
        Check(AADirection.After.ToInt4().Equals(int4.after) && AADirection.After.ToInt3().Equals(int3.zero), "dimension");
        Check(DMGrid.Clamp(new int2(-2, 6), new int2(3, 6)).Equals(new int2(0, 5)), "last valid cell");
        Check(!DMGrid.Overlaps(0, 0, 4) && !DMGrid.Overlaps(-4, 4, 4) && DMGrid.Overlaps(-3, 4, 4), "open end");
        Check(!DMGrid.Contains(1, -1, 10) && DMGrid.Overlaps(int.MaxValue - 1, 3, int.MaxValue), "extent bounds");
        Check(!DMGrid.IsIndexValid(-1, new int3(3)) && !DMGrid.IsIndexValid(27, new int3(3)), "invalid index");
        Check(DMGrid.IsIndexValid(int.MaxValue, new int2(65536)), "large capacity");
        Check(!DMGrid.IsIndexValid(0, new int4(1, 2, 0, 4)), "empty grid");

        var size4 = new int4(2, 3, 4, 5);
        int capacity = DMGrid.LinearSize(size4);
        Check(capacity == 120, "4D capacity");
        string[] orders = { "XYZW","YXZW","XZYW","ZXYW","YZXW","ZYXW",
            "XYWZ","YXWZ","XWYZ","WXYZ","YWXZ","WYXZ",
            "XZWY","ZXWY","XWZY","WXZY","ZWXY","WZXY",
            "YZWX","ZYWX","YWZX","WYZX","ZWYX","WZYX" };
        foreach (string name in orders)
        {
            var order = (AxisOrder)Enum.Parse(typeof(AxisOrder), name);
            for (int i = 0; i < capacity; i++)
            {
                var position = DMGrid.FromIndex(i, size4, order);
                int index = 0;
                for (int j = 3; j >= 0; j--)
                {
                    int axis = "XYZW".IndexOf(name[j]);
                    index = index * size4[axis] + position[axis];
                }
                Check(index == i && DMGrid.Contains(position, size4) && DMGrid.ToIndex(position, size4, order) == i, name);
            }
        }

        Check(new AAEuler(new float3(-1, 359, 361)).Bits == AAEulerEnum._00_00_00, "wrap degrees");
        var size = new int3(2, 3, 5);
        for (int x = 0; x < 4; x++)
        for (int y = 0; y < 4; y++)
        for (int z = 0; z < 4; z++)
        {
            var rotation = new AAEuler((AAAngle)x, (AAAngle)y, (AAAngle)z);
            Check((rotation + !rotation).Bits == 0 && (rotation - rotation).Bits == 0, "quarter turns");
            Check(new AAEuler(rotation.ToEuler()) == rotation, "Euler encoding");
            var targetSize = rotation.RotateSize(size);
            var seen = new bool[DMGrid.LinearSize(size)];
            for (int i = 0; i < seen.Length; i++)
            {
                int3 position = DMGrid.FromIndex(i, size);
                int3 target = rotation.RotatePoint(position, size);
                int index = rotation.RemapI(i, size);
                Check(DMGrid.Contains(target, targetSize) && index == DMGrid.ToIndex(target, targetSize), "rotated cell");
                Check(!seen[index] && rotation.InverseRotatePoint(target, size).Equals(position), "rotation permutation");
                seen[index] = true;
            }
        }

        var items = new[] { new Weighted<int> { Value = 0 }, new Weighted<int> { Value = 1, Weight = 2 },
            new Weighted<int> { Value = 2, Weight = float.NaN }, new Weighted<int> { Value = 3, Weight = 2 },
            new Weighted<int> { Value = 4, Weight = -1 } };
        IList<Weighted<int>> list = items;
        ReadOnlySpan<Weighted<int>> span = items;
        foreach (float sample in new[] { -1f, 0f, 0.2f, 0.5f, 0.8f, 1f, 2f })
        {
            int expected = sample < 0.5f ? 1 : 3;
            Check(items.GetRandomWeighted(sample).Value == expected && list.GetRandomWeighted(sample).Value == expected
                && span.GetRandomWeighted(sample).Value == expected, "weighted boundaries");
        }
        items[1].Weight = items[3].Weight = 0;
        Check(items.GetRandomWeighted(1f).Value == 4 && items.GetRandom(1f).Value == 4, "uniform fallback");
        return count;
    }
}

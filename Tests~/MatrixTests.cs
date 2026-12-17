using System;
using DCFApixels.DataMath;

public static class MatrixTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string test)
        {
            if (!ok) throw new Exception("Matrix " + test);
            count++;
        }

        var a = new float2x3(1f, 2f, 3f, 4f, 5f, 6f);
        var columns = new float2x3(new float2(1, 4), new float2(2, 5), new float2(3, 6));
        Check(a.Equals(columns) && a.GetHashCode() == columns.GetHashCode(), "column constructor and hash");
        Check(a.Equals(float2x3.FromRows(new float3(1, 2, 3), new float3(4, 5, 6))), "FromRows");
        Check(a.c1.Equals(new float2(2, 5)) && a[2].Equals(a.c2) && a.m12 == 6f, "column and cell access");
        var changed = a;
        changed.SetRow(0, new float3(7, 8, 9));
        changed.SetColumn(2, new float2(10, 11));
        changed[0] = new float2(12, 13);
        changed[1, 1] = -1f;
        changed.m02 = 15f;
        Check(changed.Equals(new float2x3(12f, 8f, 15f, 13f, -1f, 11f)), "indexed writes");
        Check(!a.Equals(changed) && a.Equals(columns), "value semantics");

        var b = new float3x2(7f, 8f, 9f, 10f, 11f, 12f);
        Check(DM.Mul(a, b).Equals(new float2x2(58f, 64f, 139f, 154f)), "rectangular product");
        Check(DM.Mul(float2x2.identity, a).Equals(a) && DM.Mul(a, float3x3.identity).Equals(a), "identity");
        Check((a * a).Equals(new float2x3(1f, 4f, 9f, 16f, 25f, 36f)), "component product");
        Check(DM.All((a + 1f - a) == new float2x3(1f)) && DM.All((2f * a / 2f) == a), "scalar arithmetic");
        var mask = a > 3f;
        Check(!DM.All(mask) && DM.Any(mask) && DM.All(!mask | mask) && !DM.Any(!mask & mask), "mask");
        Check(DM.Select(float2x3.zero, a, mask).Equals(new float2x3(0f, 0f, 0f, 4f, 5f, 6f)), "Select");
        Check(((double2x3)(int2x3)a).Equals(new double2x3(1d, 2d, 3d, 4d, 5d, 6d)), "numeric casts");

        Span<float> values = stackalloc float[] { 1, 2, 3, 4, 5, 6, 99 };
        Check(new float2x3(values).Equals(a), "row-major input");
        values.Fill(99f);
        Check(!a.TryCopyTo(values.Slice(0, 5)) && values[0] == 99f && values[4] == 99f, "short destination");
        try { a.CopyTo(values.Slice(0, 5)); throw new Exception("Expected short destination rejection"); }
        catch (ArgumentException) { count++; }
        try { _ = new float2x3(values.Slice(0, 5)); throw new Exception("Expected short input rejection"); }
        catch (ArgumentException) { count++; }
        Check(a.TryCopyTo(values) && values[6] == 99f, "copy length");
        for (int i = 0; i < 6; i++) Check(values[i] == i + 1, "row-major copy " + i);

        void RejectIndex(Action access)
        {
            try { access(); throw new Exception("Expected invalid matrix index rejection"); }
            catch (IndexOutOfRangeException) { count++; }
        }
        foreach (int row in new[] { -1, float2x3.Rows })
        {
            RejectIndex(() => _ = a[row, 0]);
            RejectIndex(() => a[row, 1] = 1f);
            RejectIndex(() => a.GetRow(row));
            RejectIndex(() => a.SetRow(row, default));
        }
        foreach (int column in new[] { -1, float2x3.Columns })
        {
            RejectIndex(() => _ = a[column]);
            RejectIndex(() => a[column] = default);
            RejectIndex(() => _ = a[1, column]);
            RejectIndex(() => a[0, column] = 2f);
        }
        Check(a.Equals(columns), "invalid writes leave data intact");

        CheckFamily<bool>("bool", Check);
        CheckFamily<int>("int", Check);
        CheckFamily<uint>("uint", Check);
        CheckFamily<float>("float", Check);
        CheckFamily<double>("double", Check);
        return count;
    }

    // Resolve the exact overloads. Implicit numeric conversions must not hide a missing generated type.
    private static object Call(string method, params object[] args)
    {
        var types = Array.ConvertAll(args, value => value.GetType());
        var operation = typeof(DM).GetMethod(method, types);
        if (operation == null) throw new Exception($"Missing DM.{method} for {types[0].Name}");
        return operation.Invoke(null, args);
    }

    private static void CheckFamily<T>(string prefix, Action<bool, string> check)
    {
        Type Shape(int rows, int columns) => typeof(DM).Assembly.GetType(
            typeof(DM).Namespace + "." + prefix + rows + (columns == 1 ? "" : "x" + columns), true);
        object Scalar(int value) => typeof(T) == typeof(bool) ? (object)(value % 3 == 0) : Convert.ChangeType(value, typeof(T));
        int Entry(int i, int j) => 5 * i + j + 1;
        object Create(int rows, int columns, Func<int, int, int> entry)
        {
            var cells = new object[rows * columns];
            for (int i = 0; i < rows; i++)
            for (int j = 0; j < columns; j++)
                cells[i * columns + j] = Scalar(entry(i, j));
            return Activator.CreateInstance(Shape(rows, columns), cells);
        }

        for (int r = 2; r <= 4; r++)
        for (int c = 2; c <= 4; c++)
        {
            object matrix = Create(r, c, Entry);
            var type = matrix.GetType();
            var cell = type.GetProperty("Item", new[] { typeof(int), typeof(int) });
            check((int)type.GetField("Rows").GetValue(null) == r && (int)type.GetField("Columns").GetValue(null) == c
                && (int)type.GetField("Count").GetValue(null) == r * c, type.Name + " dimensions");
            for (int i = 0; i < r; i++)
            {
                object row = type.GetMethod("GetRow").Invoke(matrix, new object[] { i });
                check(row.Equals(Create(c, 1, (k, _) => Entry(i, k))), type.Name + " row " + i);
                for (int j = 0; j < c; j++)
                {
                    object expected = Scalar(Entry(i, j));
                    check(expected.Equals(cell.GetValue(matrix, new object[] { i, j }))
                        && expected.Equals(type.GetProperty($"m{i}{j}").GetValue(matrix)), $"{type.Name} cell {i},{j}");
                }
            }
            for (int j = 0; j < c; j++)
            {
                object column = type.GetMethod("GetColumn").Invoke(matrix, new object[] { j });
                check(column.Equals(Create(r, 1, (k, _) => Entry(k, j)))
                    && column.Equals(type.GetField("c" + j).GetValue(matrix)), type.Name + " column " + j);
            }
            check(Call("Transpose", matrix).Equals(Create(c, r, (i, j) => Entry(j, i))), type.Name + " transpose");
            if (typeof(T) == typeof(bool)) continue;

            object Binary(string op, object rhs) => type.GetMethod(op, new[] { type, type }).Invoke(null, new[] { matrix, rhs });
            check(Binary("op_Multiply", matrix).Equals(Create(r, c, (i, j) => Entry(i, j) * Entry(i, j))),
                type.Name + " component product");
            object threshold = Create(r, c, (_, _) => 3);
            object mask = Binary("op_GreaterThan", threshold);
            check((bool)Call("Any", mask) && !(bool)Call("All", mask), type.Name + " reductions");
            check(Call("Select", threshold, matrix, mask).Equals(Create(r, c, (i, j) => Math.Max(Entry(i, j), 3))),
                type.Name + " masked selection");

            // The integer oracle stays exact even for float. A column uses Entry(k, 0), a row Entry(0, k).
            int Product(int i, int j, int length)
            {
                int sum = 0;
                for (int k = 0; k < length; k++) sum += Entry(i, k) * Entry(k, j);
                return sum;
            }
            object right = Call("Mul", matrix, Create(c, 1, Entry));
            object left = Call("Mul", Create(r, 1, (i, _) => Entry(0, i)), matrix);
            check(right.Equals(Create(r, 1, (i, _) => Product(i, 0, c))), type.Name + " * vector");
            check(left.Equals(Create(c, 1, (j, _) => Product(0, j, r))), "vector * " + type.Name);
            for (int n = 2; n <= 4; n++)
            {
                object result = Call("Mul", matrix, Create(c, n, Entry));
                check(result.Equals(Create(r, n, (i, j) => Product(i, j, c))), $"{type.Name} * {prefix}{c}x{n}");
            }
        }
    }
}

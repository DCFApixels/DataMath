using System;
using System.Globalization;
using DCFApixels.DataMath;

public static class MatrixApiTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix API " + name);
            count++;
        }

        // These literal calls used to compete with conversions to other matrix types.
        Check(new double3x3(2).Equals(new double3x3(2d)), "integer literal to double");
        Check(new float2x4(3u).Equals(new float2x4(3f)), "unsigned literal to float");
        Check(new int3x2(-4.75).Equals(new int3x2(-4)), "fraction truncation");
        Check(new uint4x3(true).Equals(new uint4x3(1u)), "true to one");
        Check(DM.All(new bool4x2(-1)) && !DM.Any(new bool4x2(0f)), "nonzero to true");

        var a = new float2x3(-1.25f, 2, 3, 4, 5, 6);
        var copy = new float2x3(a);
        copy.m12 = 7;
        Check(a.m12 == 6 && DM.Hash(a) != DM.Hash(copy), "independent copy and last cell");
        Check(DM.HashWide(a).x == DM.HashWide(copy).x && DM.HashWide(a).y != DM.HashWide(copy).y,
            "changing a row affects only its lane");
        var custom = new NumberFormatInfo { NumberDecimalSeparator = "~", NegativeSign = "neg" };
        const string formatted = "float2x3(neg1~25, 2~00, 3~00; 4~00, 5~00, 6~00)";
        Check(a.ToString("F2", custom) == formatted && string.Format(custom, "{0:F2}", a) == formatted,
            "custom provider and composite formatting");
        Check(new uint2x2(10, 11, 12, 13).ToString("X2") == "uint2x2(0A, 0B; 0C, 0D)", "hex format");

        var f = new float2x2(-0f, 1, float.NaN, 2);
        var g = new float2x2(+0f, 1, DM.AsFloat(0x7fc00001u), 2);
        Check(f.Equals(g) && !(f == g).m10 && DM.Hash(f) == DM.Hash(g) &&
            DM.UHash(f) == DM.UHash(g) && DM.HashWide(f).Equals(DM.HashWide(g)), "float NaNs and signed zero");
        var d = new double2x2(double.NaN, 0d, 1d, -0d);
        var e = new double2x2(DM.AsDouble(0x7ff8000000000001ul), -0d, 1d, 0d);
        Check(d.Equals(e) && DM.Hash(d) == DM.Hash(e) && DM.UHash(d) == DM.UHash(e) &&
            DM.HashWide(d).Equals(DM.HashWide(e)), "double NaNs and signed zero");

        CheckFamily<bool>("bool", Check);
        CheckFamily<int>("int", Check);
        CheckFamily<uint>("uint", Check);
        CheckFamily<float>("float", Check);
        CheckFamily<double>("double", Check);
        return count;
    }

    private static void CheckFamily<T>(string prefix, Action<bool, string> check) where T : unmanaged
    {
        for (int rows = 2; rows <= 4; rows++)
        for (int columns = 2; columns <= 4; columns++)
        {
            string name = $"{prefix}{rows}x{columns}";
            var type = typeof(DM).Assembly.GetType(typeof(DM).Namespace + "." + name, true);
            var cells = new object[rows * columns];
            for (int i = 0; i < cells.Length; i++)
                cells[i] = typeof(T) == typeof(bool) ? (object)(i % 3 == 0) : Convert.ChangeType(i + 1, typeof(T));
            var matrix = Activator.CreateInstance(type, cells);

            // Reflection may widen a primitive argument. Check the actual parameter type, too.
            foreach (object value in new object[] { true, 2, 3u, 4f, 5d, matrix })
            {
                var source = value.GetType();
                var ctor = type.GetConstructor(new[] { source });
                check(ctor != null && ctor.GetParameters()[0].ParameterType == source, name + " constructor " + source.Name);
                var result = ctor.Invoke(new[] { value });
                if (source == type)
                {
                    check(matrix.Equals(result), name + " copy");
                    continue;
                }
                var expected = Convert.ChangeType(value, typeof(T));
                var filled = (IMatrix<T>)result;
                for (int i = 0; i < rows; i++)
                for (int j = 0; j < columns; j++)
                    check(expected.Equals(filled[i, j]), $"{name} fill {source.Name} at {i},{j}");
            }

            object Call(string method, object arg) =>
                typeof(DM).GetMethod(method, new[] { arg.GetType() }).Invoke(null, new[] { arg });
            int hash = 0;
            for (int j = 0; j < columns; j++)
                hash = unchecked(hash * 397 ^ type.GetField("c" + j).GetValue(matrix).GetHashCode());
            check((int)Call("Hash", matrix) == hash && matrix.GetHashCode() == hash, name + " column hash");
            check((uint)Call("UHash", matrix) == unchecked((uint)hash), name + " unsigned hash");
            var wide = (IVectorN<uint>)Call("HashWide", matrix);
            check(wide.GetType().Name == "uint" + rows, name + " wide result");
            for (int i = 0; i < rows; i++)
            {
                var row = type.GetProperty("r" + i).GetValue(matrix);
                check(wide[i] == (uint)Call("UHash", row), name + " row hash " + i);
            }

            string Expected(string format)
            {
                var lines = new string[rows];
                var values = new string[columns];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        object value = cells[i * columns + j];
                        values[j] = format == null ? value.ToString() : ((IFormattable)value).ToString(format, null);
                    }
                    lines[i] = string.Join(", ", values);
                }
                return name + "(" + string.Join("; ", lines) + ")";
            }
            check(matrix.ToString() == Expected(null), name + " default string");
            check((matrix is IFormattable) == (typeof(T) != typeof(bool)), name + " formattable");
            if (typeof(T) == typeof(bool)) continue;
            var formattable = (IFormattable)matrix;
            check(formattable.ToString(null, null) == matrix.ToString(), name + " null format");
            var simple = type.GetMethod("ToString", new[] { typeof(string) });
            check(simple != null && (string)simple.Invoke(matrix, new object[] { "F1" }) == Expected("F1") &&
                formattable.ToString("F1", null) == Expected("F1"), name + " numeric format");
        }
    }
}

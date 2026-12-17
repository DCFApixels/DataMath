using System;
using DCFApixels.DataMath;

public static class MatrixViewTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("MatrixView " + name);
            count++;
        }

        Span<float> storage = stackalloc float[35 + 42 + 30 + 1];
        storage.Fill(-99f);
        var a = new MatrixView<float>(storage, 5, 7);
        var b = new MatrixView<float>(storage.Slice(35), 7, 6);
        var result = new MatrixView<float>(storage.Slice(35 + 42), 5, 6);
        Check(a.Rows == 5 && a.Columns == 7 && a.Values.Length == 35, "bounded view");
        var alias = a;
        ref float element = ref alias[1, 3];
        element = 17;
        Check(storage[10] == 17 && a.GetRow(1)[3] == 17 && a.GetRow(1).Length == 7, "shared row-major storage");

        for (int i = 0; i < a.Values.Length; i++) a.Values[i] = i - 7;
        for (int i = 0; i < b.Values.Length; i++) b.Values[i] = i % 8 - 5;
        DM.Mul(a, b, result);
        for (int row = 0; row < result.Rows; row++)
        for (int column = 0; column < result.Columns; column++)
        {
            int expected = 0;
            for (int k = 0; k < 7; k++) expected += (row * 7 + k - 7) * ((k * 6 + column) % 8 - 5);
            Check(result[row, column] == expected, "5x7 times 7x6");
        }
        Check(storage[storage.Length - 1] == -99f, "trailing space untouched");

        var transposed = new MatrixView<float>(stackalloc float[35], 7, 5);
        DM.Transpose(a, transposed);
        for (int i = 0; i < transposed.Values.Length; i++)
            Check(transposed.Values[i] == (i % 5) * 7 + i / 5 - 7, "rectangular transpose");
        var mask = new MatrixView<bool>(new[] { true, false, true, true, false, false }, 2, 3);
        var maskT = new MatrixView<bool>(stackalloc bool[6], 3, 2);
        DM.Transpose(mask, maskT);
        Check(maskT.Values.SequenceEqual(new[] { true, true, false, false, true, false }), "bool transpose");

        var rowVector = new MatrixView<double>(new[] { 1d, 2d, 3d, 4d, 1e-11 }, 1, 5);
        var columnVector = new MatrixView<double>(rowVector.Values, 5, 1);
        var scalar = new MatrixView<double>(stackalloc double[1], 1, 1);
        DM.Mul(rowVector, columnVector, scalar);
        Check(scalar[0, 0] == 30d, "overlapping inputs, dot product");
        var outer = new MatrixView<double>(stackalloc double[25], 5, 5);
        DM.Mul(columnVector, rowVector, outer);
        Check(outer[4, 2] == 1e-11 * 3d && outer[0, 3] == 4d, "outer product");
        var signed = new MatrixView<int>(new[] { int.MaxValue, 1, -2, 0 }, 2, 2);
        var intResult = new MatrixView<int>(stackalloc int[4], 2, 2);
        DM.Mul(signed, signed, intResult);
        Check(intResult[0, 0] == -1 && intResult[1, 0] == 2, "signed wrap");
        var unsigned = new MatrixView<uint>(new[] { uint.MaxValue }, 1, 1);
        var uintResult = new MatrixView<uint>(stackalloc uint[1], 1, 1);
        DM.Mul(unsigned, unsigned, uintResult);
        Check(uintResult[0, 0] == 1, "unsigned wrap");

        try { new MatrixView<float>(storage, 0, 3); throw new Exception("Zero rows accepted"); }
        catch (ArgumentOutOfRangeException ex) { Check(ex.ParamName == "rows", "zero dimension"); }
        try { new MatrixView<float>(storage, 3, -1); throw new Exception("Negative columns accepted"); }
        catch (ArgumentOutOfRangeException ex) { Check(ex.ParamName == "columns", "negative dimension"); }
        try { new MatrixView<float>(storage, 65536, 65536); throw new Exception("Size overflow accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "values", "size overflow"); }
        try { new MatrixView<float>(storage.Slice(0, 3), 2, 2); throw new Exception("Short buffer accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "values", "short buffer"); }
        try { a[0, 7] = 0; throw new Exception("Column wrapped to next row"); }
        catch (IndexOutOfRangeException) { count++; }
        try { _ = a[1, -1]; throw new Exception("Column wrapped to previous row"); }
        catch (IndexOutOfRangeException) { count++; }
        try { a.GetRow(5); throw new Exception("Invalid row accepted"); }
        catch (IndexOutOfRangeException) { count++; }
        try { DM.Transpose(default(MatrixView<int>), default); throw new Exception("Default view accepted"); }
        catch (ArgumentException) { count++; }

        storage.Fill(123f);
        var overlapA = new MatrixView<float>(storage.Slice(1), 5, 6);
        var overlapB = new MatrixView<float>(storage.Slice(76), 5, 6);
        try { DM.Mul(a, b, overlapA); throw new Exception("Overlap with A accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "destination", "overlap A"); }
        try { DM.Mul(a, b, overlapB); throw new Exception("Overlap with B accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "destination", "overlap B"); }
        try { DM.Mul(a, a, result); throw new Exception("Inner dimension mismatch accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "b", "inner dimensions"); }
        var wrongShape = new MatrixView<float>(result.Values, 6, 5);
        try { DM.Mul(a, b, wrongShape); throw new Exception("Wrong output shape accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "destination", "output shape"); }
        var overlapT = new MatrixView<float>(storage.Slice(1), 7, 5);
        try { DM.Transpose(a, overlapT); throw new Exception("Overlapping transpose accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "destination", "transpose overlap"); }
        try { DM.Transpose(a, b); throw new Exception("Wrong transpose shape accepted"); }
        catch (ArgumentException ex) { Check(ex.ParamName == "destination", "transpose shape"); }
        foreach (var value in storage) Check(value == 123f, "validation before any write");
        return count;
    }
}

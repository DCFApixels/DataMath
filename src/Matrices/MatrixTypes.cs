using System;
using System.Text;

namespace DCFApixels.DataMath
{
    /// <summary>Row-first indexing. Bulk reads and writes are in row-major order.</summary>
    public interface IMatrix<T> where T : unmanaged
    {
        int Rows { get; }
        int Columns { get; }
        T this[int row, int column] { get; set; }
        void CopyTo(Span<T> destination);
        bool TryCopyTo(Span<T> destination);
    }

    internal static class MatrixFormatting
    {
        internal static string Format<TMatrix, T>(TMatrix matrix, string name, string format, IFormatProvider provider)
            where TMatrix : unmanaged, IMatrix<T>
            where T : unmanaged, IFormattable
        {
            var text = new StringBuilder(name.Length + matrix.Rows * matrix.Columns * 6);
            text.Append(name).Append('(');
            for (int row = 0; row < matrix.Rows; row++)
            {
                if (row != 0) text.Append("; ");
                for (int column = 0; column < matrix.Columns; column++)
                {
                    if (column != 0) text.Append(", ");
                    text.Append(matrix[row, column].ToString(format, provider));
                }
            }
            return text.Append(')').ToString();
        }
    }

    // Keep the serialized fields explicit. CodeGen~ supplies the repetitive members.
    // In RxC each of the C columns has R components.
    [Serializable] public partial struct bool2x2 { public bool2 c0, c1; }
    [Serializable] public partial struct bool2x3 { public bool2 c0, c1, c2; }
    [Serializable] public partial struct bool2x4 { public bool2 c0, c1, c2, c3; }
    [Serializable] public partial struct bool3x2 { public bool3 c0, c1; }
    [Serializable] public partial struct bool3x3 { public bool3 c0, c1, c2; }
    [Serializable] public partial struct bool3x4 { public bool3 c0, c1, c2, c3; }
    [Serializable] public partial struct bool4x2 { public bool4 c0, c1; }
    [Serializable] public partial struct bool4x3 { public bool4 c0, c1, c2; }
    [Serializable] public partial struct bool4x4 { public bool4 c0, c1, c2, c3; }

    [Serializable] public partial struct int2x2 { public int2 c0, c1; }
    [Serializable] public partial struct int2x3 { public int2 c0, c1, c2; }
    [Serializable] public partial struct int2x4 { public int2 c0, c1, c2, c3; }
    [Serializable] public partial struct int3x2 { public int3 c0, c1; }
    [Serializable] public partial struct int3x3 { public int3 c0, c1, c2; }
    [Serializable] public partial struct int3x4 { public int3 c0, c1, c2, c3; }
    [Serializable] public partial struct int4x2 { public int4 c0, c1; }
    [Serializable] public partial struct int4x3 { public int4 c0, c1, c2; }
    [Serializable] public partial struct int4x4 { public int4 c0, c1, c2, c3; }

    [Serializable] public partial struct uint2x2 { public uint2 c0, c1; }
    [Serializable] public partial struct uint2x3 { public uint2 c0, c1, c2; }
    [Serializable] public partial struct uint2x4 { public uint2 c0, c1, c2, c3; }
    [Serializable] public partial struct uint3x2 { public uint3 c0, c1; }
    [Serializable] public partial struct uint3x3 { public uint3 c0, c1, c2; }
    [Serializable] public partial struct uint3x4 { public uint3 c0, c1, c2, c3; }
    [Serializable] public partial struct uint4x2 { public uint4 c0, c1; }
    [Serializable] public partial struct uint4x3 { public uint4 c0, c1, c2; }
    [Serializable] public partial struct uint4x4 { public uint4 c0, c1, c2, c3; }

    [Serializable] public partial struct float2x2 { public float2 c0, c1; }
    [Serializable] public partial struct float2x3 { public float2 c0, c1, c2; }
    [Serializable] public partial struct float2x4 { public float2 c0, c1, c2, c3; }
    [Serializable] public partial struct float3x2 { public float3 c0, c1; }
    [Serializable] public partial struct float3x3 { public float3 c0, c1, c2; }
    [Serializable] public partial struct float3x4 { public float3 c0, c1, c2, c3; }
    [Serializable] public partial struct float4x2 { public float4 c0, c1; }
    [Serializable] public partial struct float4x3 { public float4 c0, c1, c2; }
    [Serializable] public partial struct float4x4 { public float4 c0, c1, c2, c3; }

    [Serializable] public partial struct double2x2 { public double2 c0, c1; }
    [Serializable] public partial struct double2x3 { public double2 c0, c1, c2; }
    [Serializable] public partial struct double2x4 { public double2 c0, c1, c2, c3; }
    [Serializable] public partial struct double3x2 { public double3 c0, c1; }
    [Serializable] public partial struct double3x3 { public double3 c0, c1, c2; }
    [Serializable] public partial struct double3x4 { public double3 c0, c1, c2, c3; }
    [Serializable] public partial struct double4x2 { public double4 c0, c1; }
    [Serializable] public partial struct double4x3 { public double4 c0, c1, c2; }
    [Serializable] public partial struct double4x4 { public double4 c0, c1, c2, c3; }
}

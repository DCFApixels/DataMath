using System;
using DCFApixels.DataMath.Internal;
using static DCFApixels.DataMath.InlineConsts;
using IN = System.Runtime.CompilerServices.MethodImplAttribute;

namespace DCFApixels.DataMath
{
    /// <summary>
    /// A writable row-major matrix over caller-owned memory. Copies share the same elements.
    /// Both dimensions must be positive. The default view is uninitialized.
    /// </summary>
    public readonly ref struct MatrixView<T> where T : unmanaged
    {
        private readonly Span<T> _values;
        public int Rows { get; }
        public int Columns { get; }
        public Span<T> Values => _values;

        /// <summary>Uses the first rows * columns elements of values, without copying them.</summary>
        public MatrixView(Span<T> values, int rows, int columns)
        {
            if (rows <= 0) Throw.ArgumentOutOfRange(nameof(rows));
            if (columns <= 0) Throw.ArgumentOutOfRange(nameof(columns));
            long count = (long)rows * columns;
            if (count > values.Length)
                throw new ArgumentException("The buffer is too short for the matrix dimensions.", nameof(values));

            _values = values.Slice(0, (int)count);
            Rows = rows;
            Columns = columns;
        }

        public ref T this[int row, int column]
        {
            [IN(LINE)]
            get
            {
                if ((uint)row >= (uint)Rows) Throw.IndexOutOfRange(Rows);
                if ((uint)column >= (uint)Columns) Throw.IndexOutOfRange(Columns);
                return ref _values[row * Columns + column];
            }
        }

        [IN(LINE)]
        public Span<T> GetRow(int row)
        {
            if ((uint)row >= (uint)Rows) Throw.IndexOutOfRange(Rows);
            return _values.Slice(row * Columns, Columns);
        }
    }

    public static partial class DM
    {
        /// <summary>Transposes an M x N matrix into a non-overlapping N x M buffer.</summary>
        public static void Transpose<T>(MatrixView<T> input, MatrixView<T> destination) where T : unmanaged
        {
            ValidateMatrixDestination(destination, input.Columns, input.Rows, input.Values);
            for (int row = 0; row < input.Rows; row++)
            {
                var source = input.GetRow(row);
                for (int column = 0; column < source.Length; column++)
                    destination[column, row] = source[column];
            }
        }

        /// <summary>Multiplies M x K by K x N into a disjoint M x N buffer.</summary>
        public static void Mul(MatrixView<float> a, MatrixView<float> b, MatrixView<float> destination)
            => MultiplyMatrices<float, FloatProduct>(a, b, destination);

        /// <summary>Multiplies M x K by K x N into a disjoint M x N buffer.</summary>
        public static void Mul(MatrixView<double> a, MatrixView<double> b, MatrixView<double> destination)
            => MultiplyMatrices<double, DoubleProduct>(a, b, destination);

        /// <summary>Multiplies M x K by K x N into a disjoint M x N buffer with unchecked integer arithmetic.</summary>
        public static void Mul(MatrixView<int> a, MatrixView<int> b, MatrixView<int> destination)
            => MultiplyMatrices<int, IntProduct>(a, b, destination);

        /// <summary>Multiplies M x K by K x N into a disjoint M x N buffer with unchecked integer arithmetic.</summary>
        public static void Mul(MatrixView<uint> a, MatrixView<uint> b, MatrixView<uint> destination)
            => MultiplyMatrices<uint, UIntProduct>(a, b, destination);

        private static void ValidateMatrixDestination<T>(MatrixView<T> destination, int rows, int columns,
            Span<T> first, Span<T> second = default) where T : unmanaged
        {
            if (rows == 0 || columns == 0 || destination.Rows != rows || destination.Columns != columns)
                throw new ArgumentException("The destination has the wrong matrix dimensions.", nameof(destination));
            if (destination.Values.Overlaps(first) || destination.Values.Overlaps(second))
                throw new ArgumentException("The destination must not overlap the inputs.", nameof(destination));
        }

        private static void MultiplyMatrices<T, TProduct>(MatrixView<T> a, MatrixView<T> b, MatrixView<T> destination)
            where T : unmanaged
            where TProduct : struct, IMatrixProduct<T>
        {
            if (a.Columns != b.Rows)
                throw new ArgumentException("The inner matrix dimensions must match.", nameof(b));
            ValidateMatrixDestination(destination, a.Rows, b.Columns, a.Values, b.Values);

            var product = default(TProduct);
            for (int row = 0; row < a.Rows; row++)
            {
                var left = a.GetRow(row);
                var result = destination.GetRow(row);
                result.Clear();
                for (int k = 0; k < left.Length; k++)
                {
                    T factor = left[k];
                    var right = b.GetRow(k);
                    for (int column = 0; column < result.Length; column++)
                        result[column] = product.AddProduct(result[column], factor, right[column]);
                }
            }
        }

        // Value-type dispatch keeps the row loop shared on C# 9 without delegates or boxing.
        private interface IMatrixProduct<T>
        {
            T AddProduct(T sum, T x, T y);
        }
        private readonly struct FloatProduct : IMatrixProduct<float>
        {
            [IN(LINE)] public float AddProduct(float sum, float x, float y) => sum + x * y;
        }
        private readonly struct DoubleProduct : IMatrixProduct<double>
        {
            [IN(LINE)] public double AddProduct(double sum, double x, double y) => sum + x * y;
        }
        private readonly struct IntProduct : IMatrixProduct<int>
        {
            [IN(LINE)] public int AddProduct(int sum, int x, int y) => unchecked(sum + x * y);
        }
        private readonly struct UIntProduct : IMatrixProduct<uint>
        {
            [IN(LINE)] public uint AddProduct(uint sum, uint x, uint y) => unchecked(sum + x * y);
        }
    }
}

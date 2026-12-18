using System;
using DCFApixels.DataMath;

public static class MatrixSvdTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string label)
        {
            if (!ok) throw new Exception("Matrix SVD " + label);
            count++;
        }

        CheckShapes(new float[] { 1, 2, -3, 4, 0, 5, 2, 3, 1, -1, 4, 1, 5, 1, -2, 2 }, Check);
        var rankDeficient = new float[16];
        CheckShapes(rankDeficient, Check);
        Array.Fill(rankDeficient, 1f);
        CheckShapes(rankDeficient, Check);

        // Rank two: the third row is the sum of the first two.
        var a = new double3x4(1, 2, 3, 4, 1, 0, 1, 0, 2, 2, 4, 4);
        DM.Svd(a, out var u, out var s, out var v);
        Check(s.z < 1e-12 && s.y > 0, "rank two");
        var p = DM.PseudoInverse(a);
        var ap = DM.Mul(a, p);
        var pa = DM.Mul(p, a);
        Check(DM.Approximately(DM.Mul(ap, a), a), "A P A = A");
        Check(DM.Approximately(DM.Mul(pa, p), p), "P A P = P");
        Check(DM.Approximately(ap, DM.Transpose(ap)), "A P symmetric");
        Check(DM.Approximately(pa, DM.Transpose(pa)), "P A symmetric");
        Check(DM.Approximately(DM.PseudoInverse(DM.Transpose(a)), DM.Transpose(p)), "transpose");
        Check(DM.IsOrthogonal(u) && DM.IsIdentity(DM.Mul(DM.Transpose(v), v)), "null space completion");
        Check(DM.Approximately(DM.Mul(DM.Mul(u, DM.Diagonal(s)), DM.Transpose(v)), a), "rank two reconstruction");

        var dependent = new double4x4(4, 4, 8, 12, -6, 2, -4, -2, 2, 2, 4, 6, -15, 7, -8, -1);
        Check(DM.TrySvd(dependent, out var l, out var singular, out var r) && singular.z < 1e-12 &&
            DM.IsOrthogonal(l) && DM.IsOrthogonal(r) &&
            DM.Approximately(DM.Mul(DM.ScaleColumns(l, singular), DM.Transpose(r)), dependent),
            "dependent columns converge even at subnormal residuals");
        var independent = DM.Diagonal(new double2(1, double.Epsilon));
        Check(DM.TrySvd(independent, out _, out var mixed, out _) && mixed.y == double.Epsilon,
            "independent subnormal column survives");
        var oblique = new double2x2(1, 1e-308, 0, 1e-308);
        Check(DM.TrySvd(oblique, out _, out mixed, out _) && mixed.y == 1e-308 &&
            DM.IsIdentity(DM.Mul(oblique, DM.PseudoInverse(oblique, 0))),
            "oblique subnormal column retains its independent component");

        // Repeated singular values and a reflection leave singular vectors non-unique.
        var reflected = DM.Diagonal(new double4(0, -2, 2, 3));
        DM.Svd(reflected, out var u4, out var s4, out var v4);
        Check(DM.Distance(s4, new double4(3, 2, 2, 0)) < 1e-12, "sorted repeated singular values");
        Check(DM.IsOrthogonal(u4) && DM.IsOrthogonal(v4), "repeated spectrum bases");
        Check(DM.Approximately(DM.Mul(DM.Mul(u4, DM.Diagonal(s4)), DM.Transpose(v4)), reflected), "repeated spectrum");

        // The relative cutoff applies to the inverse, not to the singular values themselves.
        var thin = DM.Diagonal(new double2(4, 1e-12));
        Check(DM.TrySvd(thin, out _, out var spectrum, out _) && Math.Abs(spectrum.y / 1e-12 - 1) < 1e-12,
            "small singular value preserved");
        Check(DM.Approximately(DM.PseudoInverse(thin), DM.Diagonal(new double2(0.25, 0))), "default double cutoff");
        Check(DM.IsIdentity(DM.Mul(thin, DM.PseudoInverse(thin, 1e-14))), "explicit smaller cutoff");
        var thinF = DM.Diagonal(new float2(2f, 1e-5f));
        Check(DM.Approximately(DM.PseudoInverse(thinF), DM.Diagonal(new float2(0.5f, 0))), "default float cutoff");
        Check(DM.IsIdentity(DM.Mul(thinF, DM.PseudoInverse(thinF, 0f))), "zero cutoff");

        foreach (double scale in new[] { 1e-270, 1e270 })
        {
            var m = new double2x2(1, 2, 3, -1) * scale;
            DM.Svd(m, out var left, out var values, out var right);
            var restored = DM.Mul(DM.Mul(left, DM.Diagonal(values / scale)), DM.Transpose(right));
            Check(DM.Approximately(restored, m / scale), "relative reconstruction");
            Check(DM.IsIdentity(DM.Mul(m, DM.PseudoInverse(m))), "inverse at extreme scale");
        }

        foreach (double tolerance in new[] { -1d, 1d, double.NaN, double.PositiveInfinity })
            Check(!DM.TryPseudoInverse(a, out var failed, tolerance) && failed.Equals(double4x3.zero), "invalid cutoff");
        var bad = float2x4.zero;
        bad.m13 = float.NaN;
        Check(!DM.TrySvd(bad, out var uf, out var sf, out var vf) && uf.Equals(float2x2.zero)
            && sf.Equals(float2.zero) && vf.Equals(float4x2.zero), "nonfinite input clears all factors");
        Check(!DM.TryPseudoInverse(bad, out var pf) && pf.Equals(float4x2.zero), "nonfinite inverse");
        Check(!DM.TrySvd(new float2x2(float.MaxValue), out _, out _, out _), "singular value overflow");
        var tiny = double2x2.identity * double.Epsilon;
        Check(!DM.TryPseudoInverse(tiny, out var overflow) && overflow.Equals(double2x2.zero), "inverse overflow");
        try { DM.Svd(bad, out _, out _, out _); throw new Exception("Invalid SVD accepted"); }
        catch (InvalidOperationException) { count++; }
        try { DM.PseudoInverse(tiny); throw new Exception("Overflowing inverse accepted"); }
        catch (InvalidOperationException) { count++; }

        CheckRotations(Check);
        CheckDenseCases(Check);
        return count;
    }

    private static void CheckDenseCases(Action<bool, string> check)
    {
        // Exercise all ranks with non-axis-aligned columns, including exact dependencies.
        var random = new System.Random(345982);
        for (int i = 0; i < 128; i++)
        {
            double4x4 a = default;
            for (int j = 0; j < 4; j++)
            for (int k = 0; k < 4; k++)
                a[j, k] = random.Next(-8, 9);
            if (i % 4 >= 1) a.c3 = a.c1 + a.c2;
            if (i % 4 >= 2) a.c0 = a.c3 - a.c1 * 2;
            if (i % 4 == 3) a = DM.OuterProduct(a.c0, a.c2);
            DM.Svd(a, out var u, out var s, out var v);
            check(DM.IsOrthogonal(u) && DM.IsOrthogonal(v), "random orthogonality " + i);
            check(DM.Approximately(a, DM.Mul(DM.ScaleColumns(u, s), DM.Transpose(v)), 1e-11),
                "random reconstruction " + i);
            var inverse = DM.PseudoInverse(a);
            check(DM.Approximately(DM.Mul(DM.Mul(a, inverse), a), a, 1e-10), "random pseudoinverse " + i);
        }
    }

    private static void CheckRotations(Action<bool, string> check)
    {
        // For a positive definite symmetric stretch H, the closest rotation to R H is R.
        var expected = double3x3.Euler(-0.4, 0.7, 1.5);
        var stretch = new double3x3(3, 1, 0, 1, 4, -1, 0, -1, 2);
        var linear = DM.Mul(expected, stretch);
        var compact = new double3x4(linear, new double3(1, 2, -7));
        check(!DM.TryDecomposeTRS(compact, out _, out _, out _), "strict TRS rejects shear");
        check(DM.Approximately(DM.ExtractRotation(linear), expected), "nearest rotation under shear");
        check(DM.Approximately(DM.ExtractRotation(compact), expected), "compact rotation");
        check(DM.Approximately(DM.ExtractRotation(new double4x4(compact)), expected), "homogeneous rotation");

        var single = (float3x4)compact;
        check(DM.TryExtractRotation(single.upper3x3, out var q) && DM.IsNormalized(q)
            && DM.Approximately(new float3x3(q), (float3x3)expected), "unit quaternion under shear");
        check(DM.Approximately(new float3x3(DM.ExtractRotation(single)), (float3x3)expected), "compact quaternion");
        check(DM.Approximately(new float3x3(DM.ExtractRotation(new float4x4(single))), (float3x3)expected),
            "homogeneous quaternion");

        // Reflection correction must flip the least stretched direction, here Y.
        var mirror = DM.Mul(expected, DM.Diagonal(new double3(2, -1, 3)));
        var rotation = DM.ExtractRotation(mirror);
        check(DM.Approximately(rotation, expected) && DM.Determinant(rotation) > 0, "reflection correction");
        var planar = DM.Mul(expected, DM.Diagonal(new double3(0, 2, 3)));
        check(DM.TryExtractRotation(planar, out var recovered) && DM.Approximately(recovered, expected), "rank two");
        var line = new double3x3(2d);
        check(!DM.TryExtractRotation(line, out var failed) && failed.Equals(double3x3.zero), "rank one");
        check(!DM.TryExtractRotation(float3x3.zero, out q) && q.Equals(default(quat)), "zero rotation input");
        var projective = new double4x4(compact);
        projective.m32 = 0.01;
        check(!DM.TryExtractRotation(projective, out _), "projective transform");
        single.m10 = float.PositiveInfinity;
        check(!DM.TryExtractRotation(single, out _), "nonfinite rotation");
        try { DM.ExtractRotation(line); throw new Exception("Rank one accepted"); }
        catch (InvalidOperationException) { check(true, "rank one throws"); }
    }

    private static void CheckShapes(float[] data, Action<bool, string> check)
    {
        // Reconstruct entries in double precision independently of the matrix product overloads.
        void Verify<T>(IMatrix<T> m, IMatrix<T> u, IVectorN<T> s, IMatrix<T> v, IMatrix<T> inverse) where T : unmanaged
        {
            string name = m.GetType().Name;
            double tolerance = typeof(T) == typeof(float) ? 1e-5 : 1e-12;
            int k = Math.Min(m.Rows, m.Columns);
            check(u.Rows == m.Rows && u.Columns == k && v.Rows == m.Columns && v.Columns == k && s.Count == k
                && inverse.Rows == m.Columns && inverse.Columns == m.Rows, name + " shapes");

            double Value(T x) => Convert.ToDouble(x);
            double Dot(IMatrix<T> q, int i, int j)
            {
                double sum = 0;
                for (int row = 0; row < q.Rows; row++) sum += Value(q[row, i]) * Value(q[row, j]);
                return sum;
            }

            for (int i = 0; i < k; i++)
            {
                check(Value(s[i]) >= 0 && (i == 0 || Value(s[i - 1]) >= Value(s[i])), name + " spectrum");
                for (int j = 0; j <= i; j++)
                {
                    double target = i == j ? 1 : 0;
                    check(Math.Abs(Dot(u, i, j) - target) <= tolerance, name + " U");
                    check(Math.Abs(Dot(v, i, j) - target) <= tolerance, name + " V");
                }
            }
            for (int i = 0; i < m.Rows; i++)
            for (int j = 0; j < m.Columns; j++)
            {
                double entry = 0, reciprocal = 0;
                for (int h = 0; h < k; h++)
                {
                    double weight = Value(u[i, h]) * Value(v[j, h]);
                    double sigma = Value(s[h]);
                    entry += sigma * weight;
                    if (sigma > Value(s[0]) * tolerance) reciprocal += weight / sigma;
                }
                check(Math.Abs(entry - Value(m[i, j])) <= tolerance, name + " reconstruction");
                check(Math.Abs(reciprocal - Value(inverse[j, i])) <= tolerance, name + " inverse");
            }
        }

        var f22 = new float2x2(data);
        DM.Svd(f22, out var uf22, out var sf22, out var vf22);
        Verify(f22, uf22, sf22, vf22, DM.PseudoInverse(f22));
        var d22 = (double2x2)f22;
        DM.Svd(d22, out var ud22, out var sd22, out var vd22);
        Verify(d22, ud22, sd22, vd22, DM.PseudoInverse(d22));
        var f23 = new float2x3(data);
        DM.Svd(f23, out var uf23, out var sf23, out var vf23);
        Verify(f23, uf23, sf23, vf23, DM.PseudoInverse(f23));
        var d23 = (double2x3)f23;
        DM.Svd(d23, out var ud23, out var sd23, out var vd23);
        Verify(d23, ud23, sd23, vd23, DM.PseudoInverse(d23));
        var f24 = new float2x4(data);
        DM.Svd(f24, out var uf24, out var sf24, out var vf24);
        Verify(f24, uf24, sf24, vf24, DM.PseudoInverse(f24));
        var d24 = (double2x4)f24;
        DM.Svd(d24, out var ud24, out var sd24, out var vd24);
        Verify(d24, ud24, sd24, vd24, DM.PseudoInverse(d24));
        var f32 = new float3x2(data);
        DM.Svd(f32, out var uf32, out var sf32, out var vf32);
        Verify(f32, uf32, sf32, vf32, DM.PseudoInverse(f32));
        var d32 = (double3x2)f32;
        DM.Svd(d32, out var ud32, out var sd32, out var vd32);
        Verify(d32, ud32, sd32, vd32, DM.PseudoInverse(d32));
        var f33 = new float3x3(data);
        DM.Svd(f33, out var uf33, out var sf33, out var vf33);
        Verify(f33, uf33, sf33, vf33, DM.PseudoInverse(f33));
        var d33 = (double3x3)f33;
        DM.Svd(d33, out var ud33, out var sd33, out var vd33);
        Verify(d33, ud33, sd33, vd33, DM.PseudoInverse(d33));
        var f34 = new float3x4(data);
        DM.Svd(f34, out var uf34, out var sf34, out var vf34);
        Verify(f34, uf34, sf34, vf34, DM.PseudoInverse(f34));
        var d34 = (double3x4)f34;
        DM.Svd(d34, out var ud34, out var sd34, out var vd34);
        Verify(d34, ud34, sd34, vd34, DM.PseudoInverse(d34));
        var f42 = new float4x2(data);
        DM.Svd(f42, out var uf42, out var sf42, out var vf42);
        Verify(f42, uf42, sf42, vf42, DM.PseudoInverse(f42));
        var d42 = (double4x2)f42;
        DM.Svd(d42, out var ud42, out var sd42, out var vd42);
        Verify(d42, ud42, sd42, vd42, DM.PseudoInverse(d42));
        var f43 = new float4x3(data);
        DM.Svd(f43, out var uf43, out var sf43, out var vf43);
        Verify(f43, uf43, sf43, vf43, DM.PseudoInverse(f43));
        var d43 = (double4x3)f43;
        DM.Svd(d43, out var ud43, out var sd43, out var vd43);
        Verify(d43, ud43, sd43, vd43, DM.PseudoInverse(d43));
        var f44 = new float4x4(data);
        DM.Svd(f44, out var uf44, out var sf44, out var vf44);
        Verify(f44, uf44, sf44, vf44, DM.PseudoInverse(f44));
        var d44 = (double4x4)f44;
        DM.Svd(d44, out var ud44, out var sd44, out var vd44);
        Verify(d44, ud44, sd44, vd44, DM.PseudoInverse(d44));
    }
}

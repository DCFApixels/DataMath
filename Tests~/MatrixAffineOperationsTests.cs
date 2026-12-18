using System;
using DCFApixels.DataMath;

public static class MatrixAffineOperationsTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix affine operations " + name);
            count++;
        }

        // Include shear and a reflection. Reversing the transforms changes both the basis and translation.
        var parent2 = new float2x3(-2, 1, 5, 0, 4, 6);
        var child2 = new float2x3(0, -1, 2, 1, 0, -3);
        var world2 = DM.ComposeAffine(parent2, child2);
        var homogeneous2 = new float3x3(world2);
        var point2 = new float2(2, -5);
        Check(DM.TransformPoint(world2, point2).Equals(
            DM.TransformPoint(parent2, DM.TransformPoint(child2, point2))), "2D composition order");
        Check(homogeneous2.Equals(DM.Mul(new float3x3(parent2), new float3x3(child2))), "2D homogeneous product");
        Check(homogeneous2.r2.Equals(new float3(0, 0, 1)) && DM.CompactAffine(homogeneous2).Equals(world2),
            "2D expansion and contraction");
        var inverse2 = DM.InverseAffine(world2);
        Check(DM.IsIdentity(new float3x3(DM.ComposeAffine(inverse2, world2))), "2D left inverse");
        Check(DM.IsIdentity(new float3x3(DM.ComposeAffine(world2, inverse2))), "2D right inverse");
        Check(DM.InverseAffine(homogeneous2).Equals(new float3x3(inverse2)), "2D homogeneous inverse");

        var parent3 = new float3x4(-2, 1, 0, 3, 0, 4, -1, 1, 0, 0, 0.5f, -3);
        var child3 = new float3x4(0, 0, 1, 4, 1, 0, 0, 2, 0, 1, 0, -7);
        var world3 = DM.ComposeAffine(parent3, child3);
        var homogeneous3 = new float4x4(world3);
        var point3 = new float3(-3, 1, 5);
        Check(DM.TransformPoint(world3, point3).Equals(
            DM.TransformPoint(parent3, DM.TransformPoint(child3, point3))), "3D composition order");
        Check(homogeneous3.Equals(DM.Mul(new float4x4(parent3), new float4x4(child3))), "3D homogeneous product");
        Check(DM.CompactAffine(homogeneous3).Equals(world3), "3D expansion and contraction");
        var inverse3 = DM.InverseAffine(world3);
        Check(DM.IsIdentity(new float4x4(DM.ComposeAffine(inverse3, world3))), "3D left inverse");
        Check(DM.IsIdentity(new float4x4(DM.ComposeAffine(world3, inverse3))), "3D right inverse");
        Check(DM.InverseAffine(homogeneous3).Equals(new float4x4(inverse3)), "3D homogeneous inverse");

        var child2d = double2x3.TRS(new double2(0.17, -1.6), -0.41, new double2(2.3, 0.9));
        var world2d = DM.ComposeAffine((double2x3)parent2, child2d);
        var homogeneous2d = new double3x3(world2d);
        Check(DM.Approximately(homogeneous2d, DM.Mul(new double3x3(parent2), new double3x3(child2d))),
            "double 2D product");
        Check(DM.CompactAffine(homogeneous2d).Equals(world2d), "double 2D contraction");
        Check(DM.Approximately(new double3x3(DM.InverseAffine(world2d)), DM.Inverse(homogeneous2d)),
            "double 2D compact inverse");
        Check(DM.IsIdentity(DM.Mul(homogeneous2d, DM.InverseAffine(homogeneous2d))), "double 2D homogeneous inverse");

        var child3d = double3x4.TRS(new double3(0.41, 1.2, -0.87), double3x3.RotateY(-0.68), new double3(1.3, 2.1, 1));
        var world3d = DM.ComposeAffine((double3x4)parent3, child3d);
        var homogeneous3d = new double4x4(world3d);
        Check(DM.Approximately(homogeneous3d, DM.Mul(new double4x4(parent3), new double4x4(child3d))),
            "double 3D product");
        Check(DM.CompactAffine(homogeneous3d).Equals(world3d), "double 3D contraction");
        Check(DM.Approximately(new double4x4(DM.InverseAffine(world3d)), DM.Inverse(homogeneous3d)),
            "double 3D compact inverse");
        Check(DM.IsIdentity(DM.Mul(homogeneous3d, DM.InverseAffine(homogeneous3d))), "double 3D homogeneous inverse");

        var projective2 = homogeneous2;
        projective2.m20 = 1e-9f;
        Check(!DM.TryCompactAffine(projective2, out var bad2) && bad2.Equals(float2x3.zero), "projective 2D");
        Check(!DM.TryInverseAffine(projective2, out var badH2) && badH2.Equals(float3x3.zero), "projective 2D inverse");
        var projective3 = homogeneous3d;
        projective3.m33 = 2;
        Check(!DM.TryCompactAffine(projective3, out var bad3) && bad3.Equals(double3x4.zero), "non-unit w");
        Check(!DM.TryInverseAffine(projective3, out var badH3) && badH3.Equals(double4x4.zero), "non-unit w inverse");
        try { DM.CompactAffine(projective2); throw new Exception("Projected matrix accepted"); }
        catch (InvalidOperationException) { count++; }

        var singular = float3x4.Scale(new float3(3, 0, 5));
        Check(DM.CompactAffine(new float4x4(singular)).Equals(singular), "singular contraction");
        Check(!DM.TryInverseAffine(singular, out var failed3) && failed3.Equals(float3x4.zero), "singular 3D");
        Check(!DM.TryInverseAffine(new float4x4(singular), out var failed4) && failed4.Equals(float4x4.zero),
            "singular homogeneous 3D");
        var dependent = new double2x3(2, 3, 5, 4, 6, 1);
        Check(!DM.TryInverseAffine(dependent, out var failed2) && failed2.Equals(double2x3.zero), "singular 2D");
        try { DM.InverseAffine(dependent); throw new Exception("Singular affine inverse accepted"); }
        catch (InvalidOperationException) { count++; }

        var invalid = world3d;
        invalid.m13 = double.PositiveInfinity;
        Check(!DM.TryInverseAffine(invalid, out bad3) && bad3.Equals(double3x4.zero), "non-finite translation");
        Check(!DM.TryCompactAffine(new double4x4(invalid), out bad3) && bad3.Equals(double3x4.zero),
            "non-finite contraction");
        var invalidBasis = world2;
        invalidBasis.m01 = float.NaN;
        Check(!DM.TryInverseAffine(invalidBasis, out bad2) && bad2.Equals(float2x3.zero), "non-finite basis");

        var overflow = new float2x3(0.5f, 0, float.MaxValue, 0, 1, 0);
        Check(!DM.TryInverseAffine(overflow, out bad2) && bad2.Equals(float2x3.zero), "translation overflow");
        var recoverable = new double2x3(0.5, 1, double.MaxValue, 0, 1, double.MaxValue);
        Check(DM.TryInverseAffine(recoverable, out var recovered) &&
            recovered.c2.Equals(new double2(0, -double.MaxValue)), "cancellation of overflowing products");
        return count;
    }
}

using System;
using DCFApixels.DataMath;

public static class MatrixOrientationTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool condition, string message)
        {
            if (!condition) throw new Exception("Matrix orientation " + message);
            count++;
        }
        void Reject(Action action)
        {
            try { action(); }
            catch (ArgumentException) { count++; return; }
            throw new Exception("Expected invalid orientation to throw.");
        }

        var direction = new double3(1, -2, 3);
        var up = new double3(0, 5, -1);
        Check(double3x3.TryLookRotation(direction, up, out var basis) && DM.IsOrthogonal(basis)
            && DM.Distance(basis.c2, DM.Normalize(direction)) < 1e-14
            && DM.Dot(basis.c1, up) > 0 && DM.Determinant(basis) > 0, "aligned axes");
        Check(double3x4.TryLookRotation(direction, up, out var compact)
            && compact.Equals(new double3x4(basis, double3.zero)), "compact pose");
        Check(double4x4.TryLookRotation(direction, up, out var pose)
            && pose.Equals(new double4x4(compact)), "homogeneous pose");
        Check(double3x3.TryLookRotation(direction * 1e-300, up * 1e300, out var tiny)
            && DM.Approximately(tiny, basis), "rescale directions");
        Check(double3x3.TryLookRotation(direction, direction + up * 1e-10, out var close)
            && DM.IsOrthogonal(close), "nearly parallel directions");
        Check(!double3x3.TryLookRotation(direction, direction + up * 1e-14, out var parallel)
            && parallel.Equals(double3x3.zero), "parallel tolerance");

        var f = (float3)direction;
        Check(float3x3.TryLookRotation(f, out var f3) && f3.Equals(float3x3.LookRotation(f)), "default float up");
        Check(float3x4.TryLookRotation(f, out var f34)
            && f34.Equals(float3x4.LookRotationSafe(f)), "compact default float up");
        Check(float4x4.TryLookRotation(f, out var f4)
            && f4.Equals(float4x4.LookRotationSafe(f)), "homogeneous default float up");
        Check(float3x3.TryLookRotation(f * 1e30f, (float3)up * 1e-30f, out var large)
            && DM.Approximately(large, (float3x3)basis), "rescale float directions");

        foreach (var invalid in new[] { double3.zero, new double3(double.NaN), new double3(0, double.PositiveInfinity, 0) })
        {
            Check(!double3x3.TryLookRotation(invalid, out var a) && a.Equals(double3x3.zero), "invalid forward");
            Check(!double3x4.TryLookRotation(direction, invalid, out var b) && b.Equals(double3x4.zero), "invalid up");
            Check(!double4x4.TryLookRotation(invalid, out var c) && c.Equals(double4x4.zero), "invalid homogeneous");
            Check(DM.IsIdentity(double3x3.LookRotationSafe(invalid)), "fallback double basis");
            Check(double3x4.LookRotationSafe(direction, invalid).Equals(new double3x4(double3x3.identity, double3.zero)),
                "fallback compact pose");
            Check(DM.IsIdentity(double4x4.LookRotationSafe(invalid)), "fallback homogeneous");
            Check(!DM.TryOrthonormalBasis(invalid, out var t, out var b2)
                && t.Equals(double3.zero) && b2.Equals(double3.zero), "invalid normal");
        }

        Check(!float3x3.TryLookRotation(f, -f, out var inv3) && inv3.Equals(float3x3.zero), "antiparallel");
        Check(!float3x4.TryLookRotation(float3.up, out var inv34) && inv34.Equals(float3x4.zero), "default up parallel");
        Check(!float4x4.TryLookRotation(f, f, out var inv4) && inv4.Equals(float4x4.zero), "zero homogeneous result");
        Check(DM.IsIdentity(float3x3.LookRotationSafe(f, -f)), "fallback float basis");
        Check(float3x4.LookRotationSafe(float3.up).Equals(new float3x4(float3x3.identity, float3.zero)), "compact identity");
        Check(DM.IsIdentity(float4x4.LookRotationSafe(f, f)), "fallback float pose");

        foreach (var normal in new[] { double3.right, double3.up, double3.forward, -double3.up,
            -double3.forward, direction * 1e300, direction * 1e-300, new double3(1, 1, 1) })
        {
            DM.OrthonormalBasis(normal, out var tangent, out var bitangent);
            var unit = DM.Normalize(normal / DM.CMax(DM.Abs(normal)));
            Check(DM.IsOrthogonal(new double3x3(tangent, bitangent, unit)), "orthogonal tangent frame");
            Check(DM.Distance(DM.Cross(tangent, bitangent), unit) < 1e-14, "right-handed tangent frame");
        }
        DM.OrthonormalBasis(f, out var ft, out var fb);
        Check(DM.Distance(DM.Cross(ft, fb), DM.Normalize(f)) < 1e-6f, "float tangent frame");
        Check(!DM.TryOrthonormalBasis(float3.zero, out ft, out fb)
            && ft.Equals(float3.zero) && fb.Equals(float3.zero), "invalid float normal");
        Reject(() => DM.OrthonormalBasis(double3.zero, out _, out _));
        Reject(() => DM.OrthonormalBasis(new float3(float.NaN), out _, out _));

        var eye = new double3(-2, 1, 3);
        var target = eye + direction;
        foreach (var hand in new[] { Handedness.Left, Handedness.Right })
        {
            var view = double4x4.LookAt(eye, target, up, hand);
            var camera = double4x4.LookAtTransform(eye, target, up, hand);
            Check(camera.translation.Equals(eye) && DM.IsIdentity(DM.Mul(view, camera))
                && DM.IsIdentity(DM.Mul(camera, view)), "inverse camera pose");
            var axis = hand == Handedness.Left ? double3.forward : -double3.forward;
            Check(DM.Distance(DM.TransformVector(camera, axis), DM.Normalize(direction)) < 1e-14, "camera axis");
            var single = float4x4.LookAtTransform((float3)eye, (float3)target, (float3)up, hand);
            Check(DM.Approximately(DM.FastInverse(single), (float4x4)view), "float camera pose");
        }
        var far = double3.right * double.MaxValue;
        Check(double4x4.LookAtTransform(-far, far, double3.up).upper3x3.c2.Equals(double3.right), "overflow in offset");
        Reject(() => double4x4.LookAtTransform(eye, eye, up));
        Reject(() => float4x4.LookAtTransform(float3.zero, f, f));
        Reject(() => double4x4.LookAtTransform(eye, target, up, (Handedness)17));
        return count;
    }
}

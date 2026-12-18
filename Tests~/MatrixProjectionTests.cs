using System;
using DCFApixels.DataMath;

public static class MatrixProjectionTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Matrix projection " + name);
            count++;
        }
        void Map(double4x4 m, double3 p, double3 expected)
        {
            Check(DM.TryProjectPoint(m, p, out var q) && DM.Distance(q, expected) < 1e-12,
                $"point {p} expected {expected}, got {q}");
        }
        void Reject(Action f)
        {
            try { f(); }
            catch (ArgumentException) { count++; return; }
            throw new Exception("Invalid camera parameters accepted.");
        }

        foreach (Handedness hand in new[] { Handedness.Left, Handedness.Right })
        {
            double s = hand == Handedness.Left ? 1 : -1;
            var eye = new double3(2, 3, 4);
            var direction = new double3(3, 0, 4);
            var view = double4x4.LookAt(eye, eye + direction, new double3(3, 7, 4), hand);
            Map(view, eye, double3.zero);
            Map(view, eye + direction, new double3(0, 0, 5 * s));
            Map(view, eye + double3.up, double3.up);
            Map(view, eye + s * new double3(4, 0, -3), new double3(5, 0, 0));

            foreach (DepthRange depth in new[] { DepthRange.ZeroToOne, DepthRange.NegativeOneToOne })
            {
                double low = depth == DepthRange.ZeroToOne ? 0 : -1;
                var p = double4x4.Perspective(Math.PI / 2, 2, 2, 10, hand, depth);
                Map(p, new double3(-4, -2, 2 * s), new double3(-1, -1, low));
                Map(p, new double3(20, 10, 10 * s), new double3(1, 1, 1));
                // At distance 5 perspective depth is 3/4 of the way from near to far.
                Map(DM.Mul(p, view), eye + direction, new double3(0, 0, low + (1 - low) * 0.75));
                Check(!DM.TryProjectPoint(p, double3.zero, out var zero) && zero.Equals(double3.zero), "zero W");

                var o = double4x4.Orthographic(8, 4, -2, 10, hand, depth);
                Map(o, new double3(-4, -2, -2 * s), new double3(-1, -1, low));
                Map(o, new double3(4, 2, 10 * s), new double3(1, 1, 1));
                Map(o, new double3(0, 0, 4 * s), new double3(0, 0, (1 + low) * 0.5));

                var off = double4x4.PerspectiveOffCenter(-2, 6, -3, 1, 2, 10, hand, depth);
                Map(off, new double3(-2, -3, 2 * s), new double3(-1, -1, low));
                Map(off, new double3(30, 5, 10 * s), new double3(1, 1, 1));
                var box = double4x4.OrthographicOffCenter(-2, 6, -3, 1, 2, 10, hand, depth);
                Map(box, new double3(-2, -3, 2 * s), new double3(-1, -1, low));
                Map(box, new double3(6, 1, 10 * s), new double3(1, 1, 1));

                var f = float4x4.Perspective(DM.PI / 2, 2, 2, 10, hand, depth);
                var v = float4x4.LookAt((float3)eye, (float3)(eye + direction), float3.up, hand);
                Check(DM.TryProjectPoint(DM.Mul(f, v), (float3)(eye + direction), out var center)
                    && DM.Distance(center, new float3(0, 0, (float)(low + (1 - low) * 0.75))) < 1e-5f,
                    "float camera and perspective");
                Check(float4x4.Orthographic(8, 4, -2, 10, hand, depth).Equals((float4x4)o), "float orthographic");
                Check(float4x4.PerspectiveOffCenter(-2, 6, -3, 1, 2, 10, hand, depth).Equals((float4x4)off), "float frustum");
                Check(float4x4.OrthographicOffCenter(-2, 6, -3, 1, 2, 10, hand, depth).Equals((float4x4)box), "float box");
            }
        }

        var defaults = double4x4.Perspective(Math.PI / 2, 1, 1, 100);
        Map(defaults, double3.forward, double3.zero);
        Map(double4x4.LookAt(double3.zero, double3.forward * 1e-270, double3.up * 1e270), double3.up, double3.up);
        Check(!DM.TryProjectPoint(defaults, new double3(double.NaN), out _), "nonfinite input");
        Reject(() => float4x4.LookAt(float3.zero, float3.zero, float3.up));
        Reject(() => float4x4.LookAt(float3.zero, float3.forward, -float3.forward));
        Reject(() => double4x4.LookAt(double3.zero, double3.forward, new double3(double.NaN)));
        Reject(() => double4x4.Perspective(Math.PI, 1, 1, 100));
        Reject(() => double4x4.Perspective(0, 1, 1, 100));
        Reject(() => double4x4.Perspective(1, 0, 1, 100));
        Reject(() => float4x4.Perspective(1, float.Epsilon, 1, 100));
        Reject(() => float4x4.Perspective(1, 1, 0, 100));
        Reject(() => double4x4.Perspective(1, 1, 1, 2, (Handedness)99));
        Reject(() => double4x4.PerspectiveOffCenter(1, 1, -1, 1, 1, 2));
        Reject(() => double4x4.OrthographicOffCenter(-1, 1, 2, 1, 1, 2));
        Reject(() => double4x4.Orthographic(1, 1, 2, 1));
        Reject(() => double4x4.Orthographic(1, 1, 2, 2));
        Reject(() => double4x4.Orthographic(-1, 1, 1, 2));
        Reject(() => double4x4.Orthographic(1, 1, 1, double.PositiveInfinity));
        Reject(() => double4x4.Orthographic(1, 1, 1, 2, depthRange: (DepthRange)99));
        return count;
    }
}

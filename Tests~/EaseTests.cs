using System;
using DCFApixels.DataMath;
using DCFApixels.DataMath.Easing;

public static class EaseTests
{
    private enum ByteCode : byte { InSine = 2 }
    private enum ShortCode : short { OutSine = 2 }
    private enum LongCode : long { InOutSine = 4, Unknown = 0x100000004L }

    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Ease " + name);
            count++;
        }

        foreach (EaseType family in Enum.GetValues(typeof(EaseType)))
        {
            foreach (EaseInOutType mode in Enum.GetValues(typeof(EaseInOutType)))
            {
                var ease = (Ease)((uint)family | (uint)mode);
                float end = family == EaseType.None ? 0f : 1f;
                Check(ease.Evaluate(0f) == 0f && ease.Evaluate(1f) == end, ease + " endpoints");
                Check(ease.Evaluate(0f, 100f, 0.25f) == 0f && ease.Evaluate(1f, 100f, 0.25f) == end,
                    ease + " custom endpoints");
                Check(family.Evaluate(mode, 0.25f) == ease.Evaluate(0.25f) &&
                    family.Evaluate(mode, 0.75f, 2f, 0.4f) == ease.Evaluate(0.75f, 2f, 0.4f),
                    ease + " compose");
                if (mode == EaseInOutType.InOut || mode == EaseInOutType.OutIn)
                {
                    Check(Math.Abs(ease.Evaluate(0.5f) - end * 0.5f) < 1e-6f &&
                        Math.Abs(ease.Evaluate(0.5f, 100f, 0.25f) - end * 0.5f) < 1e-6f, ease + " join");
                }
            }
        }

        Check(DMEase.InOutBack(0.25f) == DMEase.InOutBack(0.25f, DMEase.DefaultEaseAmplitude),
            "default Back overshoot");
        Check(DMEase.InOutBack(0.25f, 0f) == DMEase.InOutCubic(0.25f), "zero Back overshoot");
        Check(DMEase.OutBack(0.8f) > 1f, "unclamped overshoot");
        Check(DMEase.InBounce(0.999f, 100f, 0.25f) > 0.99f, "full bounce ends at a peak");
        Check(DMEase.InBounce(0.75f, 100f, 0.5f) == DMEase.InBounce(0.75f, 150f, 0.5f),
            "bounce amplitude bounded");
        Check(DMEase.InElastic(0.3f, 2f, 0f) == DMEase.InElastic(0.3f, 2f, DMEase.DefaultEasePeriod),
            "invalid period fallback");
        Check(Math.Abs(DMEase.InElastic(0.87f) + DMEase.OutElastic(0.13f) - 1f) < 1e-5f, "elastic symmetry");

        foreach (DMEase.DOTweenEaseLayout code in Enum.GetValues(typeof(DMEase.DOTweenEaseLayout)))
        {
            if (code != DMEase.DOTweenEaseLayout.None)
                Check(DMEase.FromDOTweenEase(code).ToDOTweenEase() == (int)code, "DOTween " + code);
        }
        foreach (DMEase.LitMotionEaseLayout code in Enum.GetValues(typeof(DMEase.LitMotionEaseLayout)))
            Check(DMEase.FromLitMotionEase(code).ToLitMotionEase() == (int)code, "LitMotion " + code);
        Check(DMEase.FromDOTweenEase(ByteCode.InSine) == Ease.InSine, "byte enum");
        Check(DMEase.FromLitMotionEase(ShortCode.OutSine) == Ease.OutSine, "short enum");
        Check(DMEase.FromDOTweenEase(LongCode.InOutSine) == Ease.InOutSine, "long enum");
        Check(DMEase.FromDOTweenEase(LongCode.Unknown) == Ease.Linear, "no truncation of long codes");

        var from = new float3(1e9f, 4f, 3f);
        var to = new float3(1f, 0f, 1e9f);
        var empty = new BetweenPointsIterator(from, to, int.MinValue).GetEnumerator();
        Check(!empty.MoveNext() && !empty.MoveNext(), "negative count");
        var single = new BetweenPointsIterator(from, to, 1).GetEnumerator();
        Check(single.MoveNext() && single.Current.Equals(from) && !single.MoveNext(), "single point");
        var points = new BetweenPointsIterator(from, to, 3, Ease.InQuad).GetEnumerator();
        Check(points.MoveNext() && points.Current.Equals(from), "first point");
        Check(points.MoveNext() && points.Current.y == 3f, "eased interior point");
        Check(points.MoveNext() && points.Current.Equals(to), "exact last point");
        Check(!points.MoveNext() && !points.MoveNext(), "exhaustion");
        points.Reset();
        Check(points.MoveNext() && points.Current.Equals(from), "reset");
        var reverse = new BetweenPointsIterator(from, to, 2, t => 1f - t).GetEnumerator();
        Check(reverse.MoveNext() && reverse.Current.Equals(to) && reverse.MoveNext() && reverse.Current.Equals(from),
            "custom endpoints");
        return count;
    }
}

using System;
using DCFApixels.DataMath;

public static class RandomTests
{
    public static int Run()
    {
        int count = 0;
        void Check(bool ok, string name)
        {
            if (!ok) throw new Exception("Random " + name);
            count++;
        }

        // Known, unbounded samples guard the seed and step conventions.
        var xor = new XorRandom(1);
        Check(xor.NextUInt4().Equals(new uint4(270369u, 67634689u, 2647435461u, 307599695u)), "xorshift32");
        var empty = default(XorRandom);
        uint first = empty.NextUInt();
        Check(first != 0 && first == new XorRandom(0).NextUInt(), "zero seed");
        empty.State = 0;
        Check(unchecked((uint)empty.NextInt()) == first, "zero state restore");
        var saved = xor;
        Check(xor.NextULong(127) == saved.NextULong() % 127, "seeded 64-bit compatibility");

        var quasi = new QuasiRandom(0);
        Check(quasi.NextUInt() == 2654435769u, "R sequence first word");
        quasi.State = 0;
        Check(quasi.NextULong() == 11400714819323198486UL, "R sequence first long");
        var sobol = new SobolRandom(0);
        Check(sobol.NextFloat4().Equals(new float4(0.5f)), "Sobol first point");
        Check(sobol.NextFloat2().Equals(new float2(0.75f, 0.25f)), "Sobol second point");

        // The first points of both sequences have repeating low bits.
        quasi.State = sobol.State = 0;
        int quasiMask = 0, sobolMask = 0;
        for (int i = 0; i < 32; i++)
        {
            quasiMask |= 1 << (int)quasi.NextULong(8);
            sobolMask |= 1 << (int)sobol.NextLong(8);
        }
        Check(quasiMask == 255 && sobolMask == 255, "bounded 64-bit coverage");
        // For a nonzero sample x, floor(x * (2^64 - 1) / 2^64) equals x - 1.
        var original = quasi;
        ulong sample64 = original.NextULong();
        Check(quasi.NextULong(ulong.MaxValue) == sample64 - 1, "full-width unsigned scaling");
        var signed = sobol;
        ulong word = signed.NextULong();
        Check(sobol.NextLong(long.MinValue, long.MaxValue) == unchecked(long.MinValue + (long)(word - 1)),
            "full-width signed scaling");
        quasi.State = sobol.State = uint.MaxValue;
        Check(quasi.NextUInt() == 0 && quasi.State == 0, "R sequence wrap");
        Check(sobol.NextUInt4().Equals(default(uint4)) && sobol.State == 0, "Sobol wrap");

        void CheckBounds<T>(T generator) where T : struct, IRandom
        {
            var copy = generator;
            Check(generator.NextInt(3, 3) == 3 && generator.NextUInt(0) == 0, "constant int");
            copy.NextInt();
            copy.NextUInt();
            Check(copy.State == generator.State, "constant int state advancement");
            Check(generator.NextLong(-7, -7) == -7 && generator.NextULong(0) == 0, "constant long");
            copy.NextLong();
            copy.NextULong();
            Check(copy.State == generator.State, "constant long state advancement");
            Check(generator.NextFloat(4f, 4f) == 4 && generator.NextDouble(-1d, -1d) == -1, "constant float");

            copy = generator;
            Check(generator.NextInt(15, -5) == copy.NextInt(-5, 15), "reverse int");
            Check(generator.NextUInt(15, 5) == copy.NextUInt(5, 15), "reverse uint");
            Check(generator.NextLong(15, -5) == copy.NextLong(-5, 15), "reverse long");
            Check(generator.NextULong(15, 5) == copy.NextULong(5, 15), "reverse ulong");
            Check(generator.NextFloat(15, -5) == copy.NextFloat(-5, 15), "reverse float");
            Check(generator.NextDouble(15, -5) == copy.NextDouble(-5, 15), "reverse double");
            uint checkpoint = generator.State;
            double sample = generator.NextDouble();
            generator.State = checkpoint;
            Check(sample >= 0 && sample < 1 && generator.NextDouble() == sample, "restore state");

            for (int i = 0; i < 32; i++)
            {
                copy = generator;
                long expected = int.MinValue + (long)(((ulong)copy.NextUInt() * uint.MaxValue) >> 32);
                Check(generator.NextInt(int.MinValue, int.MaxValue) == expected, "full-width int");
                float f = generator.NextFloat(float.MinValue, float.MaxValue);
                double d = generator.NextDouble(double.MinValue, double.MaxValue);
                Check(f >= float.MinValue && f < float.MaxValue, "finite float");
                Check(d >= double.MinValue && d < double.MaxValue, "finite double");
                Check(generator.NextFloat(1f, DM.AsFloat(0x3F800001)) == 1f, "adjacent floats");
                Check(generator.NextDouble(1d, DM.AsDouble(0x3FF0000000000001L)) == 1d, "adjacent doubles");
            }
        }

        CheckBounds(new XorRandom(23));
        CheckBounds(new QuasiRandom(23));
        CheckBounds(new SobolRandom(23));

        var lo = new int4(int.MinValue, 2, 100, -5);
        var hi = new int4(int.MaxValue, 2, 90, -4);
        sobol.State = 0;
        Check(sobol.NextInt4(lo, hi).Equals(new int4(-1, 2, 95, -5)), "independent integer lanes");
        Check(sobol.State == 1, "Sobol one step per vector");
        var u = quasi.NextUInt3(new uint3(9u, 6u, 4u), new uint3(7u, 6u, 5u));
        Check(u.x >= 7 && u.x < 9 && u.y == 6 && u.z == 4 && quasi.State == 1, "R sequence uint lanes");
        var v = xor.NextFloat2(new float2(2f, 1f), new float2(-2f, DM.AsFloat(0x3F800001)));
        Check(v.x >= -2 && v.x < 2 && v.y == 1, "float lanes");
        var seeds = new System.Collections.Generic.HashSet<uint>();
        for (int i = 0; i < 64; i++)
        {
            uint seed = DMRnd.NewAutoSeed();
            Check(seed != 0 && seeds.Add(seed), "distinct auto seeds");
        }

        Check(DM.AsDoubleFraction(0UL) == 0 && DM.AsDoubleFraction(ulong.MaxValue) < 1, "Q64 bounds");
        Check(DM.AsDoubleFraction(1UL << 63) == 0.5d && DM.AsDoubleFraction(1u << 31) == 0.5d, "Q64 midpoint");
        Check(DM.AsFloatFraction(1UL << 63) == 0.5f && DM.AsFloatFraction(1u << 31) == 0.5f, "Q32 midpoint");
        Check(DMBits.Count(uint.MaxValue) == 32 && DMBits.Count(ulong.MaxValue) == 64, "popcount");
        Check(DMBits.Reverse(0x00010003u) == 0xC0008000u, "reverse bits");
        Check(BitsUtility.ToUInt("0b10_101") == 21 && BitsUtility.ToUShort("101") == 5, "short bit strings");
        Check(BitsUtility.ToBool("10") && !BitsUtility.ToBool("0"), "boolean normalization");
        Check(BitsUtility.ToBitsString((byte)10, ':', 4) == "0000:1010", "separator");
        Check(BitsUtility.ToLong(BitsUtility.ToBitsString(-987654321L, 3)) == -987654321L, "bit round trip");
        return count;
    }
}

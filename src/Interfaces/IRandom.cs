namespace DCFApixels.DataMath
{
    /// <summary>
    /// Scalar generator contract. Use a struct type parameter passed by ref to advance without boxing.
    /// Bounded draws use [min, max), sort reversed endpoints, and return the endpoint if equal.
    /// A single bound is paired with zero. Floating-point bounds must be finite.
    /// </summary>
    public interface IRandom : IRandom1
    {
        uint State { get; set; }

        int NextInt();
        int NextInt(int max);
        int NextInt(int min, int max);
        uint NextUInt();
        uint NextUInt(uint max);
        uint NextUInt(uint min, uint max);
        long NextLong();
        long NextLong(long max);
        long NextLong(long min, long max);
        ulong NextULong();
        ulong NextULong(ulong max);
        ulong NextULong(ulong min, ulong max);
        float NextFloat(float max);
        float NextFloat(float min, float max);
        double NextDouble();
        double NextDouble(double max);
        double NextDouble(double min, double max);
    }
}

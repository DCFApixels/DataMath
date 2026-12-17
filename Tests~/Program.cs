using System;

internal static class Program
{
    private static int Main()
    {
        try
        {
            int checks = BasicsTests.Run() + RangesTests.Run() + RandomTests.Run() + GridTests.Run()
                + RotationTests.Run() + ColorTests.Run() + EaseTests.Run() + SwizzleTests.Run()
                + MatrixTests.Run() + MatrixViewTests.Run() + MatrixInverseTests.Run() + MatrixTransformTests.Run();
            Console.WriteLine($"DataMath passed {checks} checks.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }
}

using System.Diagnostics;

namespace MeasurePerformance
{
    public class NaiveMeasurement
    {
        public static void Measure()
        {
            var test = new AlgorithmToTest();
            var sw = Stopwatch.StartNew();
            Console.WriteLine($"Fast algorithm started!");
            for (int i = 0; i < 100; i++)
            {
                test.FastAlgorithm();
            }
            sw.Stop();
            Console.WriteLine($"Fast algorithm took {(double)sw.ElapsedMilliseconds / 1000} second for 100 iterations.");

            sw.Restart();
            Console.WriteLine($"Slow algorithm started!");
            for (int i = 0; i < 100; i++)
            {
                test.SlowAlgorithm();
            }
            sw.Stop();
            Console.WriteLine($"Slow algorithm took {(double)sw.ElapsedMilliseconds / 1000} second for 100 iterations.");
        }

    }
}

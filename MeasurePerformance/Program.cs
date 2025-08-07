namespace MeasurePerformance
{
    class Program
    {
        static void Main(string[] args)
        {
            //NaiveMeasurement.Measure();

            var summary = BenchmarkDotNet.Running.BenchmarkRunner.Run<AdvanceMeasurement>();
        }
    }
}



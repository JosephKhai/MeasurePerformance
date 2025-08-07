using BenchmarkDotNet.Attributes;

namespace MeasurePerformance
{
    public class AdvanceMeasurement
    {
        AlgorithmToTest test = new AlgorithmToTest();

        [Benchmark]
        public void TestFastAlgorithm()
        {
            test.FastAlgorithm();
        }


        [Benchmark]
        public void TestSlowAlgorithm()
        {
            test.SlowAlgorithm();
        }
    }
}

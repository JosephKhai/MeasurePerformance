namespace MeasurePerformance
{
    public class AlgorithmToTest
    {
        public void FastAlgorithm()
        {
            Thread.Sleep(TimeSpan.FromMilliseconds(1)); // Simulate a fast algorithm
        }

        public void SlowAlgorithm()
        {
            Thread.Sleep(TimeSpan.FromMilliseconds(100)); // Simulate a slow algorithm
        }
    }
}

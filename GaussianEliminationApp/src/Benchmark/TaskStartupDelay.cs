namespace GaussianElimination.Benchmark
{
    public class TaskSartupDelay
    {
        private long _delayInTicks = 0;
        private int _taskCount = 0;
        public void AddDelay(long delayTicks)
        {
            Interlocked.Add(ref _delayInTicks, delayTicks);
            Interlocked.Increment(ref _taskCount);
        }
        public double AverageDelayMilliseconds()
        {
            int count = Volatile.Read(ref _taskCount);
            if (count == 0)
                return 0;
            long ticks = Volatile.Read(ref _delayInTicks);
            return TimeSpan.FromTicks(ticks).TotalMilliseconds / count;
        }
        public void Reset()
        {
            Interlocked.Exchange(ref _delayInTicks, 0);
            Interlocked.Exchange(ref _taskCount, 0);
        }
    }
}
using System.Diagnostics;

namespace GaussianElimination.Solver
{
    public class ThreadPoolGaussianSolver : ParallelGaussianSolverBase
    {
        public ThreadPoolGaussianSolver(int threadNumber, int threshold)
            : base(threadNumber, threshold)
        {
        }

        protected override void ParallelUpdateRows(double[][] matrix, double[] results, int curRow, int start, int end)
        {
            if (end - start <= _threshold)
            {
                for (int row = start; row < end; row++)
                {
                    UpdateRow(matrix, results, row, curRow);
                }
                return;  // bez paralelizma
            }

            int taskCount = (end - start + _threshold - 1) / _threshold;
            using CountdownEvent countdown = new CountdownEvent(taskCount);

            long createdAt = Stopwatch.GetTimestamp();
            for (int taskIndex = 0; taskIndex < taskCount; taskIndex++)
            {
                int capturedTaskIndex = taskIndex;

                ThreadPool.QueueUserWorkItem(_ =>
                {
                    long delayTicks = Stopwatch.GetElapsedTime(createdAt).Ticks;
                    _startupDelay.AddDelay(delayTicks);

                    int taskStart = start + capturedTaskIndex * _threshold;
                    int taskEnd = Math.Min(taskStart + _threshold, end);

                    for (int row = taskStart; row < taskEnd; row++)
                    {
                        UpdateRow(matrix, results, row, curRow);
                    }
                    countdown.Signal();
                });
            }
            countdown.Wait();
        }
    }
}
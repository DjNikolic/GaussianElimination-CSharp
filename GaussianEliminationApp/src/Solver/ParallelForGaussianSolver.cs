using System.Diagnostics;

namespace GaussianElimination.Solver
{
    public class ParallelForGaussianSolver : ParallelGaussianSolverBase
    {
        public ParallelForGaussianSolver(int threadNumber, int threshold)
            : base(threadNumber, threshold) { }
        protected override void ParallelUpdateRows(double[][] matrix, double[] results, int curRow, int start, int end)
        {
            if (end - start <= _threshold)
            {
                for (int row = start; row < end; row++)
                {
                    UpdateRow(matrix, results, row, curRow);
                }
                return; // bez paralelizma
            }

            int taskCount = (end - start + _threshold - 1) / _threshold;

            long createdAt = Stopwatch.GetTimestamp();
            Parallel.For(0, taskCount, new ParallelOptions
            {
                MaxDegreeOfParallelism = _threadNumber
            }, taskIndex =>
            {
                long delayTicks = Stopwatch.GetElapsedTime(createdAt).Ticks;
                _startupDelay.AddDelay(delayTicks);
                int taskStart = start + taskIndex * _threshold;
                int taskEnd = Math.Min(taskStart + _threshold, end);
                for (int row = taskStart; row < taskEnd; row++)
                {
                    UpdateRow(matrix, results, row, curRow);
                }
            });

        }
    }
}
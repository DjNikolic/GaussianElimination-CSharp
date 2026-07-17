using GaussianElimination.Benchmark;

namespace GaussianElimination.Solver
{
    public abstract class ParallelGaussianSolverBase : GaussianEliminationBase
    {
        protected readonly int _threadNumber;
        protected readonly int _threshold;
        protected readonly TaskSartupDelay _startupDelay = new TaskSartupDelay();

        public ParallelGaussianSolverBase(int threadNumber, int threshold)
        {
            _threadNumber = threadNumber;
            _threshold = threshold;
        }
        protected override void ForwardElimination(double[][] matrix, double[] results)
        {
            for (int curRow = 0; curRow < matrix.Length; curRow++)
            {
                int pivotRow = LocatePivot(matrix, curRow);
                SwapRows(matrix, results, curRow, pivotRow);
                CalculateEliminationFactor(matrix, results, curRow);

                ParallelUpdateRows(matrix, results, curRow, curRow + 1, matrix.Length);
            }
        }
        protected abstract void ParallelUpdateRows(
            double[][] matrix,
            double[] results,
            int curRow,
            int start,
            int end);

        public void ResetStartupDelay()
        {
            _startupDelay.Reset();
        }
        public double getAverageStartupDelayMillis()
        {
            return _startupDelay.AverageDelayMilliseconds();
        }
    }
}
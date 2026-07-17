using System.Diagnostics;
using GaussianElimination.Solver;

namespace GaussianElimination.Benchmark
{
    public class ExecutionTimeBenchmark()
    {
        public BenchmarkResult Measure(ILinearEquasionSolver solver, double[][] matrix, double[] results)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            double[] variables = solver.Solve(matrix, results);
            stopwatch.Stop();
            return new BenchmarkResult(stopwatch.Elapsed.TotalSeconds, variables);
        }
    }
}
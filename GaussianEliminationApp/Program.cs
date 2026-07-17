using GaussianElimination.Benchmark;
using GaussianElimination.FileIO;
using GaussianElimination.Generator;
using GaussianElimination.Solver;
using GaussianElimination.Tester;

namespace GaussianElimination
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Choose test number: ");
            int testNumber = int.Parse(Console.ReadLine()!);

            InputFileReader fileReader = new InputFileReader();
            InputFileData? input = fileReader.ReadInputFile(testNumber);
            if (input == null)
            {
                Console.WriteLine("Input file does not exist");
                return;
            }

            OutputFileWriter fileWriter = new OutputFileWriter(testNumber);
            fileWriter.WriteTestHeader(input);


            MatrixGenerator generator = new MatrixGenerator();
            double[][] matrixOriginal = generator.GenerateMatrix(1000);
            double[] resultsOriginal = generator.GenerateVector(1000);
            double[][] matrix;
            double[] results;
            double[] variables;

            ILinearEquasionSolver sequentialSolver = new SequentialGaussianSolver();

            ILinearEquasionSolver? threadSolver = input.RunThread
                ? new ThreadGaussianSolver(input.ThreadNumber, input.Threshold) :
                 null;
            ILinearEquasionSolver? taskSolver = input.RunTask
                ? new TaskGaussianSolver(input.ThreadNumber, input.Threshold) :
                 null;
            ILinearEquasionSolver? threadPoolSolver = input.RunThreadPool
                ? new ThreadPoolGaussianSolver(input.ThreadNumber, input.Threshold) :
                 null;
            ILinearEquasionSolver? parallelForSolver = input.RunParallelFor
                ? new ParallelForGaussianSolver(input.ThreadNumber, input.Threshold) :
                 null;

            GaussianResultTester tester = new GaussianResultTester();
            ExecutionTimeBenchmark benchmark = new ExecutionTimeBenchmark();
            MemoryBenchmark memory = new MemoryBenchmark();
            MemorySnapshot snapshot;

            Console.WriteLine("------------------------------------");
            Console.WriteLine("Warm up started...");
            Console.WriteLine("------------------------------------");

            matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
            results = MatrixGenerator.CopyVector(resultsOriginal);
            variables = sequentialSolver.Solve(matrix, results);
            tester.TestFirstRow(matrix[0], results[0], variables);

            if (input.RunThread)
            {
                matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                results = MatrixGenerator.CopyVector(resultsOriginal);
                variables = threadSolver!.Solve(matrix, results);
                tester.TestFirstRow(matrix[0], results[0], variables);
                ((ParallelGaussianSolverBase)threadSolver).ResetStartupDelay();
            }
            if (input.RunTask)
            {
                matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                results = MatrixGenerator.CopyVector(resultsOriginal);
                variables = taskSolver!.Solve(matrix, results);
                tester.TestFirstRow(matrix[0], results[0], variables);
                ((ParallelGaussianSolverBase)taskSolver).ResetStartupDelay();
            }
            if (input.RunThreadPool)
            {
                matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                results = MatrixGenerator.CopyVector(resultsOriginal);
                variables = threadPoolSolver!.Solve(matrix, results);
                tester.TestFirstRow(matrix[0], results[0], variables);
                ((ParallelGaussianSolverBase)threadPoolSolver).ResetStartupDelay();
            }
            if (input.RunParallelFor)
            {
                matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                results = MatrixGenerator.CopyVector(resultsOriginal);
                variables = parallelForSolver!.Solve(matrix, results);
                tester.TestFirstRow(matrix[0], results[0], variables);
                ((ParallelGaussianSolverBase)parallelForSolver).ResetStartupDelay();
            }

            Console.WriteLine("------------------------------------");
            Console.WriteLine("Benchmark started...");
            Console.WriteLine("------------------------------------");

            double sequentialTotal = 0;
            double threadTotal = 0;
            double taskTotal = 0;
            double threadPoolTotal = 0;
            double parallelForTotal = 0;
            double totalAvgDelayThread = 0;
            double totalAvgDelayTask = 0;
            double totalAvgDelayThreadPool = 0;
            double totalAvgDelayParallelFor = 0;
            BenchmarkResult temp;

            fileWriter.WriteIterationHeader();
            for (int i = 0; i < input.Repetition; i++)
            {
                matrixOriginal = null!; // cistimo memoriju
                resultsOriginal = null!;
                matrix = null!;
                results = null!;
                variables = null!;
                memory.ForceGC();

                matrixOriginal = generator.GenerateMatrix(input.MatrixSize);
                resultsOriginal = generator.GenerateVector(input.MatrixSize);

                matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                results = MatrixGenerator.CopyVector(resultsOriginal);
                temp = benchmark.Measure(sequentialSolver, matrix, results);

                Console.WriteLine("Sequential time " + i + $": {temp.Time} s");
                tester.TestFirstRow(matrix[0], results[0], temp.Variables);
                Console.WriteLine("");

                sequentialTotal += temp.Time;
                snapshot = memory.TakeSnapshot();
                fileWriter.WriteIteration("Sequential", i, temp.Time, 0, snapshot);

                if (input.RunThread)
                {
                    matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                    results = MatrixGenerator.CopyVector(resultsOriginal);
                    temp = benchmark.Measure(threadSolver!, matrix, results);

                    Console.WriteLine("Thread time " + i + $": {temp.Time} s");
                    tester.TestFirstRow(matrix[0], results[0], temp.Variables);
                    Console.WriteLine("");

                    threadTotal += temp.Time;
                    snapshot = memory.TakeSnapshot();
                    double delay = ((ParallelGaussianSolverBase)threadSolver!).getAverageStartupDelayMillis();
                    ((ParallelGaussianSolverBase)threadSolver!).ResetStartupDelay();
                    totalAvgDelayThread += delay;
                    fileWriter.WriteIteration("Thread", i, temp.Time, delay, snapshot);
                }
                if (input.RunTask)
                {
                    matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                    results = MatrixGenerator.CopyVector(resultsOriginal);
                    temp = benchmark.Measure(taskSolver!, matrix, results);

                    Console.WriteLine("Task time " + i + $": {temp.Time} s");
                    tester.TestFirstRow(matrix[0], results[0], temp.Variables);
                    Console.WriteLine("");

                    taskTotal += temp.Time;
                    snapshot = memory.TakeSnapshot();
                    double delay = ((ParallelGaussianSolverBase)taskSolver!).getAverageStartupDelayMillis();
                    ((ParallelGaussianSolverBase)taskSolver!).ResetStartupDelay();
                    totalAvgDelayTask += delay;
                    fileWriter.WriteIteration("Task", i, temp.Time, delay, snapshot);
                }
                if (input.RunThreadPool)
                {
                    matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                    results = MatrixGenerator.CopyVector(resultsOriginal);
                    temp = benchmark.Measure(threadPoolSolver!, matrix, results);

                    Console.WriteLine("ThreadPool time " + i + $": {temp.Time} s");
                    tester.TestFirstRow(matrix[0], results[0], temp.Variables);
                    Console.WriteLine("");

                    threadPoolTotal += temp.Time;
                    snapshot = memory.TakeSnapshot();
                    double delay = ((ParallelGaussianSolverBase)threadPoolSolver!).getAverageStartupDelayMillis();
                    ((ParallelGaussianSolverBase)threadPoolSolver!).ResetStartupDelay();
                    totalAvgDelayThreadPool += delay;
                    fileWriter.WriteIteration("ThreadPool", i, temp.Time, delay, snapshot);
                }
                if (input.RunParallelFor)
                {
                    matrix = MatrixGenerator.CopyMatrix(matrixOriginal);
                    results = MatrixGenerator.CopyVector(resultsOriginal);
                    temp = benchmark.Measure(parallelForSolver!, matrix, results);

                    Console.WriteLine("Parallel.For time " + i + $": {temp.Time} s");
                    tester.TestFirstRow(matrix[0], results[0], temp.Variables);
                    Console.WriteLine("");

                    parallelForTotal += temp.Time;
                    snapshot = memory.TakeSnapshot();
                    double delay = ((ParallelGaussianSolverBase)parallelForSolver!).getAverageStartupDelayMillis();
                    ((ParallelGaussianSolverBase)parallelForSolver!).ResetStartupDelay();
                    totalAvgDelayParallelFor += delay;
                    fileWriter.WriteIteration("Parallel.For", i, temp.Time, delay, snapshot);
                }
                Console.WriteLine("------------------------------------");
            }
            double avgSequential = sequentialTotal / input.Repetition;
            double avgParallel;
            double avgDelay;

            fileWriter.WriteAverageHeader();
            fileWriter.WriteAverage("Sequential", avgSequential, 0, 0);

            if (input.RunThread)
            {
                avgParallel = threadTotal / input.Repetition;
                avgDelay = totalAvgDelayThread / input.Repetition;

                fileWriter.WriteAverage("Thread", avgParallel, (avgSequential - avgParallel) / avgSequential * 100, avgDelay);
            }
            if (input.RunTask)
            {
                avgParallel = taskTotal / input.Repetition;
                avgDelay = totalAvgDelayTask / input.Repetition;

                fileWriter.WriteAverage("Task", avgParallel, (avgSequential - avgParallel) / avgSequential * 100, avgDelay);
            }
            if (input.RunThreadPool)
            {
                avgParallel = threadPoolTotal / input.Repetition;
                avgDelay = totalAvgDelayThreadPool / input.Repetition;

                fileWriter.WriteAverage("ThreadPool", avgParallel, (avgSequential - avgParallel) / avgSequential * 100, avgDelay);
            }
            if (input.RunParallelFor)
            {
                avgParallel = parallelForTotal / input.Repetition;
                //Console.WriteLine("Parallel.For average: " + avgParallel + "s");
                //Console.WriteLine("Speedup: " + (avgSequential - avgParallel) / avgSequential * 100 + "%");
                avgDelay = totalAvgDelayParallelFor / input.Repetition;
                //Console.WriteLine("Parallel.For average delay time is: " + avgDelay + "ms \n");

                fileWriter.WriteAverage("Parallel.For", avgParallel, (avgSequential - avgParallel) / avgSequential * 100, avgDelay);
            }
            fileWriter.Close();
        }
    }
}
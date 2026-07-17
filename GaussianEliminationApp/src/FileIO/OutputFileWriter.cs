using System.Globalization;
using GaussianElimination.Benchmark;

namespace GaussianElimination.FileIO
{
    public class OutputFileWriter
    {
        private readonly StreamWriter _writer;

        public OutputFileWriter(int testNumber)
        {
            Directory.CreateDirectory("src/Output");

            string path = $"src/Output/test{testNumber}_results.csv";
            _writer = new StreamWriter(path, false);
        }

        public void WriteTestHeader(InputFileData input)
        {
            _writer.WriteLine("Language,C#");
            _writer.Write("Implementations,|");
            if (input.RunThread)
                _writer.Write("Thread|");
            if (input.RunTask)
                _writer.Write("Task|");
            if (input.RunThreadPool)
                _writer.Write("ThreadPool|");
            if (input.RunParallelFor)
                _writer.Write("ParallelFor|");
            _writer.WriteLine();

            _writer.WriteLine("MatrixSize," + input.MatrixSize);
            _writer.WriteLine("Repetitions," + input.Repetition);
            _writer.WriteLine("ThreadNumber," + input.ThreadNumber);
            _writer.WriteLine("Threshold," + input.Threshold);
            _writer.WriteLine();
        }

        public void WriteIterationHeader()
        {
            _writer.WriteLine();
            _writer.WriteLine(
                "Implementation," +
                "Iteration," +
                "ExecutionTimeSeconds," +
                "StartupDelayMilliseconds," +
                "HeapUsedMB," +
                "TotalAllocatedMB," +
                "FragmentedHeapMB," +
                "GCTotal");
            _writer.WriteLine();
        }

        public void WriteIteration(
            string implementation,
            int iteration,
            double executionTimeSeconds,
            double startupDelayMilliseconds,
            MemorySnapshot memory)
        {
            _writer.WriteLine(
                implementation + "," +
                iteration + "," +
                executionTimeSeconds.ToString(CultureInfo.InvariantCulture) + "," +
                startupDelayMilliseconds.ToString(CultureInfo.InvariantCulture) + "," +
                memory.HeapUsedMB + "," +
                memory.TotalAllocatedMB + "," +
                memory.FragmentedHeapMB + "," +
                memory.GCTotal);
        }

        public void WriteAverageHeader()
        {
            _writer.WriteLine();
            _writer.WriteLine(
                "Implementation," +
                "AverageExecutionTimeSeconds," +
                "SpeedupPercent," +
                "AverageStartupDelayMilliseconds");
            _writer.WriteLine();
        }

        public void WriteAverage(
            string implementation,
            double averageExecutionTimeSeconds,
            double speedupPercent,
            double averageStartupDelayMilliseconds)
        {
            _writer.WriteLine(
                implementation + "," +
                averageExecutionTimeSeconds.ToString(CultureInfo.InvariantCulture) + "," +
                speedupPercent.ToString(CultureInfo.InvariantCulture) + "," +
                averageStartupDelayMilliseconds.ToString(CultureInfo.InvariantCulture));
        }
        public void Close()
        {
            _writer.Flush();
            _writer.Close();
        }
    }
}
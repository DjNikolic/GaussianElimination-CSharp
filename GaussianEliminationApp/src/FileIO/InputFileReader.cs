namespace GaussianElimination.FileIO
{
    public class InputFileReader()
    {
        public InputFileData? ReadInputFile(int testNumber)
        {
            if (!File.Exists($"src/Input/test{testNumber}.txt"))
            {
                return null;
            }
            string[] lines = File.ReadAllLines($"src/Input/test{testNumber}.txt");
            return new InputFileData
            {
                MatrixSize = int.Parse(lines[0]),
                Repetition = int.Parse(lines[1]),
                ThreadNumber = int.Parse(lines[2]),
                Threshold = int.Parse(lines[3]),
                RunThread = bool.Parse(lines[4]),
                RunTask = bool.Parse(lines[5]),
                RunThreadPool = bool.Parse(lines[6]),
                RunParallelFor = bool.Parse(lines[7])
            };
        }
    }
}
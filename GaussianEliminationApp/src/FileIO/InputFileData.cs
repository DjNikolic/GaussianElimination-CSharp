namespace GaussianElimination.FileIO
{
    public class InputFileData()
    {
        public int MatrixSize { get; set; }
        public int Repetition { get; set; }
        public int ThreadNumber { get; set; }
        public int Threshold { get; set; }
        public bool RunThread { get; set; }
        public bool RunTask { get; set; }
        public bool RunThreadPool { get; set; }
        public bool RunParallelFor { get; set; }
    }
}
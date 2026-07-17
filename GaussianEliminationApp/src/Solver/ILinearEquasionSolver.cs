namespace GaussianElimination.Solver
{
    public interface ILinearEquasionSolver
    {
        double[] Solve(double[][] matrix, double[] results);
    }
}
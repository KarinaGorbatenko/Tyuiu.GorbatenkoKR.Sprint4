using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.GorbatenkoKR.Sprint4.Task4.V6.Lib
{
    public class DataService : ISprint4Task4V6
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] % 2 != 0)
                    {
                        result[i, j] = 0;
                    }
                    else
                    {
                        result[i, j] = matrix[i, j];
                    }
                }
            }
            return result;
        }
    }
}

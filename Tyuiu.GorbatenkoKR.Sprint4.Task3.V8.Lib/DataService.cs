using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.GorbatenkoKR.Sprint4.Task3.V8.Lib
{
    public class DataService : ISprint4Task3V8
    {
        public int Calculate(int[,] array)
        {
            int min = array[0, 3]; // Берем первый элемент 4-го столбца за минимум
            int rows = array.GetLength(0);

            // Идем по всем строкам, но смотрим только на 4-й столбец (индекс 3)
            for (int i = 1; i < rows; i++)
            {
                if (array[i, 3] < min)
                {
                    min = array[i, 3];
                }
            }

            return min;
        }
    }
}

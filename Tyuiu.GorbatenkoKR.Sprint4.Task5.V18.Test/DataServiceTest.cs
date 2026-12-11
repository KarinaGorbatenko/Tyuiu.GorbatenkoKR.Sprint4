using Tyuiu.GorbatenkoKR.Sprint4.Task5.V18.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint4.Task5.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[,] {
            { -6, 7, -3, 2, 1 },
            { 5, -1, 4, 0, -2 },
            { -4, 6, 2, -8, 3 },
            { 1, -5, 7, 2, 6 },
            { 0, 4, -7, 1, 5 }
        };

            int[,] res = ds.Calculate(matrix);

            int[,] wait = new int[,] {
            { 0, 7, 0, 2, 1 },
            { 5, 0, 4, 0, 0 },
            { 0, 6, 2, 0, 3 },
            { 1, 0, 7, 2, 6 },
            { 0, 4, 0, 1, 5 }
        };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}

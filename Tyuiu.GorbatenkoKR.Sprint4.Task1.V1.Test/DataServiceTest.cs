using Tyuiu.GorbatenkoKR.Sprint4.Task1.V1.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint4.Task1.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] array = { 8, 2, 7, 5, 0, 7, 4, 7, 5, 7 };

            int res = ds.Calculate(array);
            int wait = 14;

            Assert.AreEqual(wait, res);
        }
    }
}

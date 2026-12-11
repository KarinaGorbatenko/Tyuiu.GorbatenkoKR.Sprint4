using Tyuiu.GorbatenkoKR.Sprint4.Task2.V12.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint4.Task2.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            
            int[] array = { 4, 5, 6, 7, 8, 9, 4, 5, 6, 7, 8, 9, 4, 5 };

            int res = ds.Calculate(array);
            
            int wait = 47;

            Assert.AreEqual(wait, res);
        }
    }
}

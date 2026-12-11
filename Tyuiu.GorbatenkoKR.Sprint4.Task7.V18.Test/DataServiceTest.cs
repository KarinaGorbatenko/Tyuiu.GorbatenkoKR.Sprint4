using Tyuiu.GorbatenkoKR.Sprint4.Task7.V18.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint4.Task7.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int n = 5;
            int m = 3;
            string value = "145258749635789";

            int res = ds.Calculate(n, m, value);
            int wait = 12288;

            Assert.AreEqual(wait, res);
        }
    }
}

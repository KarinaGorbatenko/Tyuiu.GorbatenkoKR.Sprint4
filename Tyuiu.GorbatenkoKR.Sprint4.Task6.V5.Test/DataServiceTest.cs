using Tyuiu.GorbatenkoKR.Sprint4.Task6.V5.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint4.Task6.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            string[] array = { "Меркурий", "Венера", "Земля", "Марс", "Юпитер", "Сатурн", "Уран", "Нептун" };

            int res = ds.Calculate(array);
            int wait = 1;

            Assert.AreEqual(wait, res);
        }
    }
}

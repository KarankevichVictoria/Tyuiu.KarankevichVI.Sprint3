using Tyuiu.KarankevichVI.Sprint3.Task0.V2.Lib;

namespace Tyuiu.KarankevichVI.Sprint3.Task0.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();

            int startValue = 1;
            int stopValue = 9;

            double res = ds.GetMultiplySeries(startValue, stopValue);
            double wait = 0.021;

            Assert.AreEqual(wait, res);
        }
    }
}
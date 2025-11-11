using Microsoft.VisualStudio.TestTools.UnitTesting;
using M_Lab_1;

namespace M_test_1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestCubeCalculations()
        {
            // Контрольний приклад: a = 3
            double a = 3;
            Assert.AreEqual(27, Program.CalculateVolume(a));
            Assert.AreEqual(54, Program.CalculateSurface(a));

            // Додатковий приклад: a = 2.5
            a = 2.5;
            Assert.AreEqual(15.625, Program.CalculateVolume(a));
            Assert.AreEqual(37.5, Program.CalculateSurface(a));
        }
    }
}

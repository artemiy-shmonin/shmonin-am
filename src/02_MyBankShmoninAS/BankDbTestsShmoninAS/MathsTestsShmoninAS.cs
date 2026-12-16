using System;
using BankDbShmoninAS;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankDbTestsShmoninAS
{
    [TestClass]
    public sealed class MathsTestsShmoninAS
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("IntegerExamplesShmoninAS.xml")]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML",
            @"|DataDirectory|\IntegerExamplesShmoninAS.xml",
            "SumCaseShmoninAS", DataAccessMethod.Sequential)]
        public void CheckSumFromXmlShmoninAS()
        {
            var row = TestContext.DataRow;
            int first = Convert.ToInt32(row["FirstShmoninAS"]);
            int second = Convert.ToInt32(row["SecondShmoninAS"]);
            int expected = Convert.ToInt32(row["ExpectedShmoninAS"]);

            int actual = MathsShmoninAS.AddIntegersShmoninAS(first, second);

            TestContext.WriteLine("Числа {0} и {1}. Сумма {2}, ожидалось {3}.",
                first, second, actual, expected);
            Assert.AreEqual(expected, actual, "Сложение чисел {0} и {1}.", first, second);
        }
    }
}

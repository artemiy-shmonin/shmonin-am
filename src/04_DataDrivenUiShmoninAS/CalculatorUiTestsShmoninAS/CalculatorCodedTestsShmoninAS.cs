using System;
using System.Globalization;
using System.IO;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalculatorUiTestsShmoninAS.UIMapShmoninASClasses;

namespace CalculatorUiTestsShmoninAS
{
    [CodedUITest]
    public sealed class CalculatorCodedTestsShmoninAS
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("ClassicCalculatorShmoninAS", "ClassicCalculatorShmoninAS")]
        [DeploymentItem("CalculatorExamplesShmoninAS.csv")]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            @"|DataDirectory|\CalculatorExamplesShmoninAS.csv", "CalculatorExamplesShmoninAS#csv", DataAccessMethod.Sequential)]
        public void AddFromCsvShmoninAS()
        {
            string path = Path.Combine(TestContext.DeploymentDirectory, "ClassicCalculatorShmoninAS", "win32calc.exe");
            using (var app = ApplicationUnderTest.Launch(path))
            {
                var map = new UIMapShmoninAS();
                int a = Convert.ToInt32(TestContext.DataRow["FirstShmoninAS"], CultureInfo.InvariantCulture);
                int b = Convert.ToInt32(TestContext.DataRow["SecondShmoninAS"], CultureInfo.InvariantCulture);
                string expected = Convert.ToString(TestContext.DataRow["ExpectedShmoninAS"], CultureInfo.InvariantCulture);
                var firstHost = map.CalculatorWindowShmoninAS.FirstHostShmoninAS;
                var secondHost = map.CalculatorWindowShmoninAS.SecondHostShmoninAS;
                firstHost.SearchProperties[WinWindow.PropertyNames.ControlId] = (130 + a).ToString();
                secondHost.SearchProperties[WinWindow.PropertyNames.ControlId] = (130 + b).ToString();
                firstHost.FirstDigitShmoninAS.SearchProperties[WinButton.PropertyNames.Name] = a.ToString();
                secondHost.SecondDigitShmoninAS.SearchProperties[WinButton.PropertyNames.Name] = b.ToString();
                map.ValidateSumShmoninExpectedValues.DisplayTextShmoninASDisplayText = expected;
                map.AddNumbersShmonin();
                map.ValidateSumShmonin();
                TestContext.WriteLine("{0} + {1} = {2}", a, b, map.CalculatorWindowShmoninAS.DisplayHostShmoninAS.DisplayTextShmoninAS.DisplayText);
            }
        }
    }
}

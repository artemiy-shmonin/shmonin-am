using System.IO;
using Microsoft.VisualStudio.TestTools.UITest.Extension;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WpfUiTestsShmoninAS.UIMapShmoninASClasses;

namespace WpfUiTestsShmoninAS
{
    [CodedUITest]
    public sealed class WpfCodedTestsShmoninAS
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("SimpleWpfAppShmoninAS.exe")]
        [DeploymentItem("SimpleWpfAppShmoninAS.pdb")]
        public void CheckReadyStateShmoninAS()
        {
            var settings = Playback.PlaybackSettings;
            var wait = settings.WaitForReadyLevel;
            var matching = settings.SmartMatchOptions;
            int timeout = settings.SearchTimeout;
            try
            {
                settings.WaitForReadyLevel = WaitForReadyLevel.Disabled;
                settings.SmartMatchOptions = SmartMatchOptions.None;
                settings.SearchTimeout = 8000;
                StartAndReplayShmoninAS();
            }
            finally
            {
                settings.WaitForReadyLevel = wait;
                settings.SmartMatchOptions = matching;
                settings.SearchTimeout = timeout;
            }
        }

        private void StartAndReplayShmoninAS()
        {
            string path = Path.Combine(TestContext.DeploymentDirectory, "SimpleWpfAppShmoninAS.exe");
            using (var app = ApplicationUnderTest.Launch(path))
            {
                new UIMapShmoninAS().ReplayReadyShmoninAS();
            }
        }
    }
}

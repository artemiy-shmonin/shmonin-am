using System.Drawing;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WpfControls;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mouse = Microsoft.VisualStudio.TestTools.UITesting.Mouse;
using Keyboard = Microsoft.VisualStudio.TestTools.UITesting.Keyboard;
using MouseButtons = System.Windows.Forms.MouseButtons;

namespace WpfUiTestsShmoninAS.UIMapShmoninASClasses
{
    public partial class UIMapShmoninAS
    {
        public UIMapShmoninAS()
        {
            var runCheckShmoninAS = this.PipelineWindowShmoninAS.RunCheckShmoninAS;
            runCheckShmoninAS.SearchProperties[WpfButton.PropertyNames.AutomationId] = "buttonAShmoninAS";
        }

        public void ReplayReadyShmoninAS()
        {
            #region Variable Declarations
            WpfButton runCheckShmoninAS = this.PipelineWindowShmoninAS.RunCheckShmoninAS;
            WpfCheckBox acceptPlanShmoninAS = this.PipelineWindowShmoninAS.AcceptPlanShmoninAS;
            WinButton closeFrameShmoninAS = this.FrameWindowShmoninAS.CloseFrameShmoninAS;
            #endregion

            // Щелкните "Проверить YAML" кнопка
            Mouse.Click(runCheckShmoninAS, new Point(91, 24));

            // Выбор "Принять результат проверки" флажок
            Assert.IsTrue(acceptPlanShmoninAS.WaitForControlEnabled(30000),
                "Флажок готовности не включился за 30 секунд.");
            acceptPlanShmoninAS.Checked = this.SimpleAppTestShmoninParams.AcceptPlanShmoninASChecked;
            Assert.IsTrue(acceptPlanShmoninAS.Checked, "Готовность не подтверждена.");

            // Щелкните "Закрыть" кнопка
            Mouse.Click(closeFrameShmoninAS, new Point(33, 20));
        }
    }
}

using System.Runtime.ExceptionServices;
using System.Windows.Forms;
using EmailSenderApp.Forms;
using Xunit;

namespace EmailSenderApp.Tests;

public sealed class MainFormTests
{
    [Fact]
    public void MainForm_InitializesDefaults_AndTogglesPasswordVisibility()
    {
        RunOnStaThread(() =>
        {
            using var form = new MainForm();
            form.CreateControl();
            form.PerformLayout();

            Assert.Contains("Gmail SMTP", form.Text);

            var hostBox = Assert.IsType<TextBox>(Assert.Single(form.Controls.Find("txtSmtpHost", true)));
            var portBox = Assert.IsType<NumericUpDown>(Assert.Single(form.Controls.Find("numSmtpPort", true)));
            var pwdBox = Assert.IsType<TextBox>(Assert.Single(form.Controls.Find("txtAppPassword", true)));
            var showPwdCheck = Assert.IsType<CheckBox>(Assert.Single(form.Controls.Find("chkShowPassword", true)));
            var bccBox = Assert.IsType<TextBox>(Assert.Single(form.Controls.Find("txtBcc", true)));
            var saveLogBtn = Assert.IsType<Button>(Assert.Single(form.Controls.Find("btnSaveLog", true)));

            Assert.Equal("smtp.gmail.com", hostBox.Text);
            Assert.Equal(587m, portBox.Value);
            Assert.True(pwdBox.UseSystemPasswordChar);
            Assert.False(showPwdCheck.Checked);
            Assert.True(bccBox.Enabled);
            Assert.True(saveLogBtn.Enabled);

            showPwdCheck.Checked = true;
            Assert.False(pwdBox.UseSystemPasswordChar);

            showPwdCheck.Checked = false;
            Assert.True(pwdBox.UseSystemPasswordChar);
        });
    }

    private static void RunOnStaThread(Action action)
    {
        Exception? captured = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                captured = ex;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (captured is not null)
        {
            ExceptionDispatchInfo.Capture(captured).Throw();
        }
    }
}

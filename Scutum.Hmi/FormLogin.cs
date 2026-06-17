using System.Windows.Forms;
using Scutum.Hmi.Api;
using Scutum.Hmi.Services;

namespace Scutum.Hmi
{
    public partial class FormLogin : DevExpress.XtraEditors.XtraForm
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, System.EventArgs e)
        {
            string userCode = txtUserCode.Text.Trim();
            string password = Md5Helper.GetMD5Hash(txtPassword.Text);
            try
            {
                var url = GlobalArgs.Host.TrimEnd('/') +
                    "/api/SystemMgmt/Login?userCode=" + System.Uri.EscapeDataString(userCode) +
                    "&password=" + System.Uri.EscapeDataString(password);

                var json = HttpHelper.HttpGet(url, null, "application/json");
                var execResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ExecResult<UserLoginDto>>(json);

                if (execResult != null && execResult.IsSuccess && execResult.Data != null)
                {
                    var user = execResult.Data;
                    GlobalArgs.Token = user.token;
                    GlobalArgs.UserId = user.UserId.ToString();
                    GlobalArgs.UserCode = user.UserCode;
                    GlobalArgs.UserName = user.UserName;
                    GlobalArgs.LoginDateTime = System.DateTime.Now;
                    TokenValidator.IsTokenValid(user.token);
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("登录失败：" + (execResult?.ExMsg ?? "未知错误"), "提醒", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("登录异常：" + ex.Message, "提醒", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuit_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void FormLogin_Load(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrEmpty(GlobalArgs.UserCode))
            {
                txtUserCode.Text = GlobalArgs.UserCode;
                txtPassword.Focus();
            }
        }
    }
}

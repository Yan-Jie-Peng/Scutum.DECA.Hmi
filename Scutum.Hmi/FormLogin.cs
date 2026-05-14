using Newtonsoft.Json;
using Scutum.Hmi.Dtos;
using System.Windows.Forms;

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
            //获取当前用户、密码
            string userCode = txtUserCode.Text;
            string password = txtPassword.Text;
            password = Md5Helper.GetMD5Hash(password);
            try
            {
                //调用Loin接口
                var result = HttpHelper.HttpGet(GlobalArgs.Host + @"api/SystemMgmt/Login?userCode=" + userCode + "&password=" + password, null, "application/json");
                //判断接口返回的值
                var execResult = JsonConvert.DeserializeObject<ExecResult>(result);
                //登录成功
                if (execResult.Status.ToString() == "Success")
                {
                    //解析用户信息，保存当前用户、密码以及获取的token
                    var user = JsonConvert.DeserializeObject<UserLogin>(execResult.Data);
                    GlobalArgs.Token = user.token;
                    GlobalArgs.UserID = user.UserID.ToString();
                    GlobalArgs.UserCode = user.UserCode;
                    GlobalArgs.UserName = user.UserName;
                    //关闭当前窗口
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("登录失败：" + execResult.Message.MsgContent, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("登录异常：" + ex.Message, "提醒", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnQuit_Click(object sender, System.EventArgs e)
        {
           DialogResult = DialogResult.Cancel;
        }

        private void FormLogin_Load(object sender, System.EventArgs e)
        {
            if (string.IsNullOrEmpty(GlobalArgs.UserCode) == false)
            {
                txtUserCode.Text = GlobalArgs.UserCode;
                txtPassword.Focus();
            }
        }
    }
}
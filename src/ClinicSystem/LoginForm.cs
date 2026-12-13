using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicSystem
{
    public partial class LoginForm : Form
    {
        UserRepository userRepo = new UserRepository();
        int failedAttempts = 0;

        // المستخدم اللي سجّل دخول (نرسله للشاشة الرئيسية)
        public User LoggedUser;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
                    throw new Exception("أدخل اسم المستخدم وكلمة المرور.");

                User user = userRepo.Login(txtUsername.Text.Trim(), txtPassword.Text);

                if (user == null)
                {
                    failedAttempts++;

                    // بعد 3 محاولات خاطئة يُغلق البرنامج
                    if (failedAttempts >= 3)
                    {
                        MessageBox.Show("تم تجاوز عدد المحاولات المسموح. سيتم إغلاق البرنامج.", "تنبيه");
                        DialogResult = DialogResult.Cancel;
                        return;
                    }

                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.\nالمحاولة " + failedAttempts + " من 3", "خطأ");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // الدخول ناجح
                LoggedUser = user;
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("تعذّر الاتصال بقاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}

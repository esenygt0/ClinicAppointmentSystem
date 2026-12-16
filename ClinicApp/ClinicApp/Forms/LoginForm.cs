using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ClinicApp.Data;
using ClinicApp.Helpers;

namespace ClinicApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true; // Şifreyi yıldızlı gösterir
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string hashedPassword = PasswordHasher.Hash(password);
                string sql = "SELECT id, full_name, role FROM users WHERE username=@user AND password_hash=@pass";
                DataTable dt = DbHelper.ExecuteQuery(sql,
                    new MySqlParameter("@user", username),
                    new MySqlParameter("@pass", hashedPassword));

                if (dt.Rows.Count > 0)
                {
                    Session.UserId = Convert.ToInt32(dt.Rows[0]["id"]);
                    Session.FullName = dt.Rows[0]["full_name"].ToString()!;
                    Session.Role = dt.Rows[0]["role"].ToString()!;

                    MainForm main = new MainForm();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
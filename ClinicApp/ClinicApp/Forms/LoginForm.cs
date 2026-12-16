using ClinicApp.Data;
using ClinicApp.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ClinicApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz.");
                return;
            }

            try
            {
                DataTable result = DbHelper.ExecuteQuery(
                    "SELECT id, full_name, role FROM users WHERE username=@u AND password_hash=@p",
                    new MySqlParameter("@u", username),
                    new MySqlParameter("@p", PasswordHasher.Hash(password)));

                if (result.Rows.Count == 1)
                {
                    Session.UserId = Convert.ToInt32(result.Rows[0]["id"]);
                    Session.FullName = result.Rows[0]["full_name"].ToString() ?? "";
                    Session.Role = result.Rows[0]["role"].ToString() ?? "";

                    MessageBox.Show("Hoş geldin, " + Session.FullName);
                    // Sonraki adımda burada MainForm açılacak
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message);
            }
        }
    }
}
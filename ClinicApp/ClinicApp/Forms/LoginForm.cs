using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ClinicApp.Data;
using ClinicApp.Helpers;

namespace ClinicApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly PatientRepository _patientRepo = new PatientRepository();

        // true: Hasta Girişi sekmesi açık, false: Doktor / Personel Girişi sekmesi açık
        private bool _patientMode = true;

        private Button btnTabPatient = null!, btnTabStaff = null!, btnLogin = null!;
        private Label lblHeading = null!, lblSubHeading = null!;
        private TextBox txtUsername = null!, txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private LinkLabel lnkRegister = null!;

        private static readonly Color DarkBlue = Color.FromArgb(30, 41, 59);
        private static readonly Color Accent = Color.FromArgb(37, 99, 235);

        public LoginForm()
        {
            InitializeComponent();
            BuildUI();
            SetMode(true);
        }

        private void BuildUI()
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);

            // ---------- Sol taraf: marka paneli ----------
            Panel left = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = DarkBlue };
            left.Controls.Add(new Label
            {
                Text = "KLİNİK",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 30f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(35, 150)
            });
            left.Controls.Add(new Label
            {
                Text = "Randevu ve Hasta\nTakip Sistemi",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 15f),
                AutoSize = true,
                Location = new Point(38, 215)
            });
            left.Controls.Add(new Label
            {
                Text = "Hastalar randevu alır,\ndoktorlar muayene eder.",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 10f),
                AutoSize = true,
                Location = new Point(40, 300)
            });

            // ---------- Sağ taraf: giriş formu ----------
            Panel right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            btnTabPatient = new Button { Text = "Hasta Girişi", Location = new Point(50, 40), Size = new Size(210, 42) };
            btnTabStaff = new Button { Text = "Doktor / Personel Girişi", Location = new Point(260, 40), Size = new Size(210, 42) };
            foreach (Button b in new[] { btnTabPatient, btnTabStaff })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                b.Cursor = Cursors.Hand;
                b.TabStop = false;
            }
            btnTabPatient.Click += (s, e) => SetMode(true);
            btnTabStaff.Click += (s, e) => SetMode(false);

            lblHeading = new Label { Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = DarkBlue, AutoSize = true, Location = new Point(50, 115) };
            lblSubHeading = new Label { Font = new Font("Segoe UI", 9.5f), ForeColor = Color.Gray, AutoSize = true, Location = new Point(52, 155) };

            Label lblUser = new Label { Text = "Kullanıcı Adı", AutoSize = true, Location = new Point(52, 200), ForeColor = DarkBlue };
            txtUsername = new TextBox { Location = new Point(52, 224), Width = 400, Font = new Font("Segoe UI", 11f) };

            Label lblPass = new Label { Text = "Şifre", AutoSize = true, Location = new Point(52, 268), ForeColor = DarkBlue };
            txtPassword = new TextBox { Location = new Point(52, 292), Width = 400, Font = new Font("Segoe UI", 11f), UseSystemPasswordChar = true };

            chkShowPassword = new CheckBox { Text = "Şifreyi göster", AutoSize = true, Location = new Point(52, 332), Font = new Font("Segoe UI", 9f) };
            chkShowPassword.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            btnLogin = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(52, 372),
                Size = new Size(400, 46),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;

            lnkRegister = new LinkLabel
            {
                Text = "Hesabınız yok mu? Hasta olarak kayıt olun",
                AutoSize = true,
                Location = new Point(52, 435),
                Font = new Font("Segoe UI", 9.5f)
            };
            lnkRegister.LinkClicked += (s, e) => OpenRegister();

            right.Controls.AddRange(new Control[] { btnTabPatient, btnTabStaff, lblHeading, lblSubHeading, lblUser, txtUsername, lblPass, txtPassword, chkShowPassword, btnLogin, lnkRegister });

            this.Controls.Add(right);
            this.Controls.Add(left);

            // Enter tuşu "Giriş Yap" düğmesini çalıştırsın
            this.AcceptButton = btnLogin;
        }

        // Hasta / Personel sekmesini değiştirir
        private void SetMode(bool patientMode)
        {
            _patientMode = patientMode;

            btnTabPatient.BackColor = patientMode ? Accent : Color.FromArgb(226, 232, 240);
            btnTabPatient.ForeColor = patientMode ? Color.White : DarkBlue;
            btnTabStaff.BackColor = patientMode ? Color.FromArgb(226, 232, 240) : Accent;
            btnTabStaff.ForeColor = patientMode ? DarkBlue : Color.White;
            btnLogin.BackColor = Accent;

            lblHeading.Text = patientMode ? "Hasta Girişi" : "Doktor ve Personel Girişi";
            lblSubHeading.Text = patientMode
                ? "Randevularınızı görmek ve yeni randevu almak için giriş yapın."
                : "Doktorlar, sekreterler ve yöneticiler buradan giriş yapar.";
            lnkRegister.Visible = patientMode;

            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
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
                bool ok = _patientMode ? LoginPatient(username, hashedPassword) : LoginStaff(username, hashedPassword);

                if (!ok)
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message + "\n\nXAMPP'te MySQL çalışıyor mu?", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Personel (Admin / Secretary / Doctor) girişi: users tablosu
        private bool LoginStaff(string username, string hashedPassword)
        {
            string sql = "SELECT id, full_name, role FROM users WHERE username=@user AND password_hash=@pass";
            DataTable dt = DbHelper.ExecuteQuery(sql,
                new MySqlParameter("@user", username),
                new MySqlParameter("@pass", hashedPassword));

            if (dt.Rows.Count == 0) return false;

            Session.Clear();
            Session.UserId = Convert.ToInt32(dt.Rows[0]["id"]);
            Session.FullName = dt.Rows[0]["full_name"].ToString()!;
            Session.Role = dt.Rows[0]["role"].ToString()!;

            OpenAndHide(new MainForm());
            return true;
        }

        // Hasta girişi: patients tablosu
        private bool LoginPatient(string username, string hashedPassword)
        {
            DataTable dt = _patientRepo.Authenticate(username, hashedPassword);
            if (dt.Rows.Count == 0) return false;

            Session.Clear();
            Session.PatientId = Convert.ToInt32(dt.Rows[0]["id"]);
            Session.FullName = dt.Rows[0]["full_name"].ToString()!;
            Session.Role = "Patient";

            OpenAndHide(new PatientPanelForm());
            return true;
        }

        // Paneli açar, giriş ekranını gizler.
        // Panel kapanınca: "Çıkış Yap" ise giriş ekranı geri gelir, X ile kapatıldıysa uygulama kapanır.
        private void OpenAndHide(Form panel)
        {
            Session.LogoutRequested = false;
            panel.FormClosed += (s, e) =>
            {
                if (Session.LogoutRequested)
                {
                    Session.Clear();
                    txtPassword.Clear();
                    this.Show();
                    txtUsername.Focus();
                }
                else
                {
                    this.Close();
                }
            };
            panel.Show();
            this.Hide();
        }

        private void OpenRegister()
        {
            using (var reg = new PatientRegisterForm())
            {
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    SetMode(true);
                    txtUsername.Text = reg.CreatedUsername;
                    txtPassword.Focus();
                }
            }
        }
    }
}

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
                Text = "CLINIC",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 30f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(35, 150)
            });
            left.Controls.Add(new Label
            {
                Text = "Appointment & Patient\nTracking System",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 15f),
                AutoSize = true,
                Location = new Point(38, 215)
            });
            left.Controls.Add(new Label
            {
                Text = "Patients book appointments,\ndoctors examine them.",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 10f),
                AutoSize = true,
                Location = new Point(40, 300)
            });

            // ---------- Sağ taraf: giriş formu ----------
            Panel right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            btnTabPatient = new Button { Text = "Patient Login", Location = new Point(50, 40), Size = new Size(210, 42) };
            btnTabStaff = new Button { Text = "Doctor / Staff Login", Location = new Point(260, 40), Size = new Size(210, 42) };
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

            Label lblUser = new Label { Text = "Username", AutoSize = true, Location = new Point(52, 200), ForeColor = DarkBlue };
            txtUsername = new TextBox { Location = new Point(52, 224), Width = 400, Font = new Font("Segoe UI", 11f) };

            Label lblPass = new Label { Text = "Password", AutoSize = true, Location = new Point(52, 268), ForeColor = DarkBlue };
            txtPassword = new TextBox { Location = new Point(52, 292), Width = 400, Font = new Font("Segoe UI", 11f), UseSystemPasswordChar = true };

            chkShowPassword = new CheckBox { Text = "Show password", AutoSize = true, Location = new Point(52, 332), Font = new Font("Segoe UI", 9f) };
            chkShowPassword.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            btnLogin = new Button
            {
                Text = "Sign In",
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
                Text = "Don't have an account? Register as a patient",
                AutoSize = true,
                Location = new Point(52, 435),
                Font = new Font("Segoe UI", 9.5f)
            };
            lnkRegister.LinkClicked += (s, e) => OpenRegister();

            right.Controls.AddRange(new Control[] { btnTabPatient, btnTabStaff, lblHeading, lblSubHeading, lblUser, txtUsername, lblPass, txtPassword, chkShowPassword, btnLogin, lnkRegister });

            this.Controls.Add(right);
            this.Controls.Add(left);

            // Enter tuşu "Sign In" düğmesini çalıştırsın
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

            lblHeading.Text = patientMode ? "Patient Login" : "Doctor and Staff Login";
            lblSubHeading.Text = patientMode
                ? "Sign in to view your appointments and book a new one."
                : "Doctors, secretaries and administrators sign in here.";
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
                MessageBox.Show("Please enter your username and password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string hashedPassword = PasswordHasher.Hash(password);
                bool ok = _patientMode ? LoginPatient(username, hashedPassword) : LoginStaff(username, hashedPassword);

                if (!ok)
                {
                    MessageBox.Show("Incorrect username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message + "\n\nIs MySQL running in XAMPP?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        // Panel kapanınca: "Log Out" ise giriş ekranı geri gelir, X ile kapatıldıysa uygulama kapanır.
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

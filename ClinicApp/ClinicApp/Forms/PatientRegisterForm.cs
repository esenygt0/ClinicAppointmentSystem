using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;
using ClinicApp.Models;

namespace ClinicApp.Forms
{
    // Hastanın kendi kendine hesap oluşturduğu "Register" penceresi
    public partial class PatientRegisterForm : Form
    {
        private readonly PatientRepository _repo = new PatientRepository();

        private TextBox txtTc = null!, txtName = null!, txtPhone = null!, txtAddress = null!;
        private TextBox txtUsername = null!, txtPassword = null!, txtPassword2 = null!;
        private DateTimePicker dtpBirth = null!;
        private RadioButton rbMale = null!, rbFemale = null!;

        // Kayıt başarılı olunca giriş ekranı bu kullanıcı adını otomatik doldurur
        public string CreatedUsername { get; private set; } = "";

        public PatientRegisterForm()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = Color.White;

            int x = 30, w = 410, y = 20;

            Controls.Add(new Label { Text = "Patient Registration", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), AutoSize = true, Location = new Point(x, y) });
            y += 50;

            AddLabel("National ID (11 digits):", x, y);
            txtTc = new TextBox { Location = new Point(x, y + 22), Width = w, MaxLength = 11 };
            txtTc.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
            Controls.Add(txtTc);
            y += 56;

            AddLabel("Full Name:", x, y);
            txtName = new TextBox { Location = new Point(x, y + 22), Width = w };
            Controls.Add(txtName);
            y += 56;

            AddLabel("Date of Birth:", x, y);
            dtpBirth = new DateTimePicker { Location = new Point(x, y + 22), Width = 200, Format = DateTimePickerFormat.Short, MaxDate = DateTime.Today, Value = DateTime.Today.AddYears(-20) };
            Controls.Add(dtpBirth);

            AddLabel("Gender:", x + 230, y);
            rbMale = new RadioButton { Text = "Male", Location = new Point(x + 230, y + 22), Checked = true, AutoSize = true };
            rbFemale = new RadioButton { Text = "Female", Location = new Point(x + 310, y + 22), AutoSize = true };
            Controls.AddRange(new Control[] { rbMale, rbFemale });
            y += 56;

            AddLabel("Phone:", x, y);
            txtPhone = new TextBox { Location = new Point(x, y + 22), Width = w };
            Controls.Add(txtPhone);
            y += 56;

            AddLabel("Address:", x, y);
            txtAddress = new TextBox { Location = new Point(x, y + 22), Width = w, Height = 50, Multiline = true };
            Controls.Add(txtAddress);
            y += 85;

            AddLabel("Username (for login):", x, y);
            txtUsername = new TextBox { Location = new Point(x, y + 22), Width = w };
            Controls.Add(txtUsername);
            y += 56;

            AddLabel("Password (min. 6 characters):", x, y);
            txtPassword = new TextBox { Location = new Point(x, y + 22), Width = 195, UseSystemPasswordChar = true };
            AddLabel("Confirm password:", x + 215, y);
            txtPassword2 = new TextBox { Location = new Point(x + 215, y + 22), Width = 195, UseSystemPasswordChar = true };
            Controls.AddRange(new Control[] { txtPassword, txtPassword2 });
            y += 70;

            Button btnSave = new Button
            {
                Text = "Register",
                Location = new Point(x, y),
                Size = new Size(200, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(x + 215, y),
                Size = new Size(195, 42),
                DialogResult = DialogResult.Cancel
            };

            Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, AutoSize = true, Location = new Point(x, y), ForeColor = Color.FromArgb(30, 41, 59) });
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (txtTc.Text.Length != 11)
            { Warn("National ID must be 11 digits."); return; }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { Warn("Full name cannot be empty."); return; }
            if (username.Length < 3 || username.Contains(' '))
            { Warn("Username must be at least 3 characters and contain no spaces."); return; }
            if (txtPassword.Text.Length < 6)
            { Warn("Password must be at least 6 characters."); return; }
            if (txtPassword.Text != txtPassword2.Text)
            { Warn("Passwords do not match."); return; }

            try
            {
                _repo.Register(new Patient
                {
                    NationalId = txtTc.Text.Trim(),
                    FullName = txtName.Text.Trim(),
                    BirthDate = dtpBirth.Value.Date,
                    Gender = rbMale.Checked ? "Male" : "Female",
                    Phone = txtPhone.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                }, username, PasswordHasher.Hash(txtPassword.Text));

                CreatedUsername = username;
                MessageBox.Show("Your account has been created. You can now sign in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Missing or invalid information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

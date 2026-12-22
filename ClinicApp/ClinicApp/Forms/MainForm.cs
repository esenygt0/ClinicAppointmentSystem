using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;
using MySql.Data.MySqlClient;

namespace ClinicApp.Forms
{
    public partial class MainForm : Form
    {
        private Panel panelMenu;
        private Panel panelHeader;
        private Panel panelContent;
        private Label lblTitle;
        private Label lblUserInfo;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            ApplyRolePermissions();
            ShowDashboard();
        }

        private void SetupUI()
        {
            this.Text = "Clinic Appointment and Patient Tracking System";
            this.Size = new Size(1150, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Sol Menü Paneli
            panelMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            // Üst Bilgi Paneli
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(51, 65, 85)
            };

            lblTitle = new Label
            {
                Text = "WELCOME",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };

            lblUserInfo = new Label
            {
                Text = $"User: {Session.FullName} ({Session.Role})",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(620, 20)
            };

            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblUserInfo);

            // Kullanıcı bilgisi her zaman sağ kenara yaslı dursun (pencere büyüse de, isim uzun olsa da)
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelHeader.Resize += (s, e) => lblUserInfo.Left = panelHeader.Width - lblUserInfo.Width - 24;

            // İçerik Paneli
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke
            };

            this.Controls.Add(panelContent);
            this.Controls.Add(panelHeader);
            this.Controls.Add(panelMenu);

            // Menü Butonları (Aşağıdan yukarıya Dock.Top sırası için tersten eklenir)
            AddMenuButton("Log Out", Color.FromArgb(185, 28, 28), (s, e) => {
                // Giriş ekranı zaten arkada gizli duruyor; çıkış istendiğini işaretleyip paneli kapatıyoruz.
                Session.LogoutRequested = true;
                this.Close();
            });
            AddMenuButton("Reports & Export", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new ReportForm(), "REPORTS AND STATISTICS"), "btnReports");
            AddMenuButton("Examination", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new ExaminationForm(), "DOCTOR EXAMINATION SCREEN"), "btnExam");
            AddMenuButton("Appointments", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new AppointmentForm(), "APPOINTMENT MANAGEMENT"), "btnAppointments");
            AddMenuButton("Doctors & Depts", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new DoctorForm(), "DOCTOR AND DEPARTMENT MANAGEMENT"), "btnDoctors");
            AddMenuButton("Patients", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new PatientForm(), "PATIENT REGISTRATION AND MANAGEMENT"), "btnPatients");
            AddMenuButton("Home", Color.FromArgb(37, 99, 235), (s, e) => ShowDashboard(), "btnHome");
        }

        private void AddMenuButton(string text, Color backColor, EventHandler onClick, string name = "")
        {
            Button btn = new Button
            {
                Name = name,
                UseMnemonic = false,   // show the & in "Doctors & Departments"
                Text = "  " + text,
                Dock = DockStyle.Top,
                Height = 52,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            panelMenu.Controls.Add(btn);
        }

        private void ApplyRolePermissions()
        {
            // Rol bazlı yetkilendirme (Proje gereksinimi: User roles)
            if (Session.Role == "Doctor")
            {
                panelMenu.Controls["btnDoctors"]!.Visible = false;
                panelMenu.Controls["btnPatients"]!.Visible = false;
            }
            else if (Session.Role == "Secretary")
            {
                panelMenu.Controls["btnExam"]!.Visible = false;
            }
        }

        // ---- Ana Sayfa (genel bakış): sayı kartları + yaklaşan randevular ----
        private void ShowDashboard()
        {
            lblTitle.Text = "OVERVIEW";
            panelContent.Controls.Clear();

            bool isDoctor = Session.Role == "Doctor";
            // Doktor yalnızca kendi randevularını görür
            string own = isDoctor ? " AND a.doctor_id IN (SELECT id FROM doctors WHERE user_id = @uid)" : "";
            MySqlParameter[] Ps() => isDoctor
                ? new[] { new MySqlParameter("@uid", Session.UserId) }
                : new MySqlParameter[0];
            string Count(string sql) => Convert.ToString(DbHelper.ExecuteScalar(sql, Ps())) ?? "0";

            var page = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke, Padding = new Padding(24) };
            var cards = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 124,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight
            };
            var gridTitle = new Label
            {
                Text = isDoctor ? "My Upcoming Appointments" : "Upcoming Appointments",
                Dock = DockStyle.Top,
                Height = 56,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            try
            {
                string today = Count("SELECT COUNT(*) FROM appointments a WHERE a.appointment_date = CURDATE() AND a.status <> 'Cancelled'" + own);
                string pending = Count("SELECT COUNT(*) FROM appointments a WHERE a.status = 'Scheduled' AND a.appointment_date >= CURDATE()" + own);

                if (isDoctor)
                {
                    string done = Count("SELECT COUNT(*) FROM appointments a WHERE a.status = 'Completed'" + own);
                    string cancelled = Count("SELECT COUNT(*) FROM appointments a WHERE a.status = 'Cancelled'" + own);
                    cards.Controls.Add(MakeCard("My appointments today", today, Color.FromArgb(37, 99, 235)));
                    cards.Controls.Add(MakeCard("My pending appointments", pending, Color.FromArgb(217, 119, 6)));
                    cards.Controls.Add(MakeCard("Completed examinations", done, Color.FromArgb(22, 163, 74)));
                    cards.Controls.Add(MakeCard("Cancelled", cancelled, Color.FromArgb(185, 28, 28)));
                }
                else
                {
                    string patients = Count("SELECT COUNT(*) FROM patients a WHERE 1 = 1");
                    string doctors = Count("SELECT COUNT(*) FROM doctors a WHERE 1 = 1");
                    cards.Controls.Add(MakeCard("Total patients", patients, Color.FromArgb(37, 99, 235)));
                    cards.Controls.Add(MakeCard("Total doctors", doctors, Color.FromArgb(22, 163, 74)));
                    cards.Controls.Add(MakeCard("Appointments today", today, Color.FromArgb(217, 119, 6)));
                    cards.Controls.Add(MakeCard("Pending appointments", pending, Color.FromArgb(124, 58, 237)));
                }

                string sql = @"SELECT DATE_FORMAT(a.appointment_date, '%d.%m.%Y') AS 'Date',
                                      TIME_FORMAT(a.appointment_time, '%H:%i') AS 'Time',
                                      p.full_name AS 'Patient', u.full_name AS 'Doctor', dep.name AS 'Department'
                               FROM appointments a
                               JOIN patients p ON p.id = a.patient_id
                               JOIN doctors d ON d.id = a.doctor_id
                               JOIN users u ON u.id = d.user_id
                               JOIN departments dep ON dep.id = d.department_id
                               WHERE a.status = 'Scheduled' AND a.appointment_date >= CURDATE()" + own + @"
                               ORDER BY a.appointment_date, a.appointment_time
                               LIMIT 10";
                grid.DataSource = DbHelper.ExecuteQuery(sql, Ps());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load home page: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Önce tablo (Fill), sonra başlık, en son kartlar: kartlar en üstte durur
            page.Controls.Add(grid);
            page.Controls.Add(gridTitle);
            page.Controls.Add(cards);
            UiStyle.Apply(page);
            panelContent.Controls.Add(page);
        }

        private Control MakeCard(string caption, string value, Color color)
        {
            var card = new Panel { Size = new Size(250, 100), BackColor = color, Margin = new Padding(0, 0, 20, 0) };
            var lblValue = new Label
            {
                Text = value,
                Dock = DockStyle.Top,
                Height = 62,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 28, FontStyle.Bold)
            };
            var lblCaption = new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(20, 0, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11)
            };
            card.Controls.Add(lblCaption);
            card.Controls.Add(lblValue);
            return card;
        }

        private void OpenChildForm(Form childForm, string title)
        {
            lblTitle.Text = title;
            panelContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelContent.Controls.Add(childForm);
            childForm.Show();
        }
    }
}
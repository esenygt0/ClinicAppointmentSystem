using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Helpers;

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
        }

        private void SetupUI()
        {
            this.Text = "Klinik Randevu ve Hasta Takip Sistemi";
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
                Text = "HOŞ GELDİNİZ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };

            lblUserInfo = new Label
            {
                Text = $"Kullanıcı: {Session.FullName} ({Session.Role})",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(620, 20)
            };

            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblUserInfo);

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
            AddMenuButton("Çıkış Yap", Color.FromArgb(185, 28, 28), (s, e) => {
                // Giriş ekranı zaten arkada gizli duruyor; çıkış istendiğini işaretleyip paneli kapatıyoruz.
                Session.LogoutRequested = true;
                this.Close();
            });
            AddMenuButton("Raporlar & Çıktı", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new ReportForm(), "RAPORLAR VE İSTATİSTİKLER"), "btnReports");
            AddMenuButton("Muayene Ekranı", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new ExaminationForm(), "DOKTOR MUAYENE EKRANI"), "btnExam");
            AddMenuButton("Randevu İşlemleri", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new AppointmentForm(), "RANDEVU YÖNETİMİ"), "btnAppointments");
            AddMenuButton("Doktor & Bölüm", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new DoctorForm(), "DOKTOR VE POLİKLİNİK YÖNETİMİ"), "btnDoctors");
            AddMenuButton("Hasta İşlemleri", Color.FromArgb(30, 41, 59), (s, e) => OpenChildForm(new PatientForm(), "HASTA KAYIT VE YÖNETİMİ"), "btnPatients");
        }

        private void AddMenuButton(string text, Color backColor, EventHandler onClick, string name = "")
        {
            Button btn = new Button
            {
                Name = name,
                UseMnemonic = false,   // "Doktor & Bölüm" yazısındaki & görünsün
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;
using ClinicApp.Models;

namespace ClinicApp.Forms
{
    // Giriş yapmış HASTANIN gördüğü panel: randevu al + kendi randevularını gör / iptal et
    public partial class PatientPanelForm : Form
    {
        private readonly AppointmentRepository _appRepo = new AppointmentRepository();
        private readonly DoctorRepository _docRepo = new DoctorRepository();

        private static readonly string[] AllSlots =
        {
            "09:00", "09:30", "10:00", "10:30", "11:00", "11:30",
            "13:30", "14:00", "14:30", "15:00", "15:30", "16:00"
        };

        private TabControl tabs = null!;
        private ComboBox cmbDepartment = null!, cmbDoctor = null!, cmbTime = null!;
        private DateTimePicker dtpDate = null!;
        private TextBox txtNotes = null!;
        private Label lblSlotInfo = null!;
        private DataGridView dgvMy = null!;

        public PatientPanelForm()
        {
            InitializeComponent();
            BuildUI();
            UiStyle.Apply(this);
            LoadDepartments();
            LoadMyAppointments();
        }

        private void BuildUI()
        {
            this.Text = "Klinik Randevu Sistemi - Hasta Paneli";
            this.Size = new Size(1000, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            // ---------- Üst bilgi paneli ----------
            Panel header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(51, 65, 85) };
            header.Controls.Add(new Label
            {
                Text = "HASTA PANELİ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            });

            Button btnLogout = new Button
            {
                Text = "Çıkış Yap",
                Dock = DockStyle.Right,
                Width = 120,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Session.LogoutRequested = true; this.Close(); };

            Label lblUser = new Label
            {
                Text = $"Hoş geldiniz, {Session.FullName}",
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10.5f),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(this.ClientSize.Width - 120 - 300, 22)
            };
            header.Controls.Add(btnLogout);
            header.Controls.Add(lblUser);

            // ---------- Sekmeler ----------
            tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10f) };
            TabPage tabBook = new TabPage("Randevu Al");
            TabPage tabMy = new TabPage("Randevularım");
            tabs.TabPages.AddRange(new[] { tabBook, tabMy });
            tabs.SelectedIndexChanged += (s, e) => { if (tabs.SelectedIndex == 1) LoadMyAppointments(); };

            BuildBookingTab(tabBook);
            BuildMyAppointmentsTab(tabMy);

            this.Controls.Add(tabs);
            this.Controls.Add(header);
        }

        private void BuildBookingTab(TabPage tab)
        {
            GroupBox grp = new GroupBox { Text = "Yeni Randevu", Location = new Point(20, 20), Size = new Size(380, 480), Font = new Font("Segoe UI", 9.5f) };

            grp.Controls.Add(new Label { Text = "Poliklinik / Bölüm:", Location = new Point(15, 30), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(15, 52), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDepartment.SelectedIndexChanged += (s, e) => LoadDoctors();

            grp.Controls.Add(new Label { Text = "Doktor:", Location = new Point(15, 90), AutoSize = true });
            cmbDoctor = new ComboBox { Location = new Point(15, 112), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDoctor.SelectedIndexChanged += (s, e) => LoadFreeSlots();

            grp.Controls.Add(new Label { Text = "Randevu Tarihi:", Location = new Point(15, 150), AutoSize = true });
            dtpDate = new DateTimePicker
            {
                Location = new Point(15, 172),
                Width = 340,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                MaxDate = DateTime.Today.AddDays(90)
            };
            dtpDate.ValueChanged += (s, e) => LoadFreeSlots();

            grp.Controls.Add(new Label { Text = "Boş Saatler:", Location = new Point(15, 210), AutoSize = true });
            cmbTime = new ComboBox { Location = new Point(15, 232), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            lblSlotInfo = new Label { Location = new Point(15, 262), AutoSize = true, ForeColor = Color.Firebrick };

            grp.Controls.Add(new Label { Text = "Şikayetiniz / Not (isteğe bağlı):", Location = new Point(15, 290), AutoSize = true });
            txtNotes = new TextBox { Location = new Point(15, 312), Width = 340, Height = 70, Multiline = true, MaxLength = 255 };

            Button btnBook = new Button
            {
                Text = "Randevuyu Onayla",
                Location = new Point(15, 400),
                Size = new Size(340, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            grp.Controls.AddRange(new Control[] { cmbDepartment, cmbDoctor, dtpDate, cmbTime, lblSlotInfo, txtNotes, btnBook });

            Label info = new Label
            {
                Text = "Nasıl randevu alırım?\n\n1) Poliklinik ve doktoru seçin.\n2) Tarih seçin; o gün boş olan saatler listelenir.\n3) \"Randevuyu Onayla\" düğmesine basın.\n\nRandevularınızı \"Randevularım\" sekmesinden\ngörebilir ve iptal edebilirsiniz.",
                Location = new Point(430, 40),
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 10.5f)
            };

            tab.Controls.AddRange(new Control[] { grp, info });
        }

        private void BuildMyAppointmentsTab(TabPage tab)
        {
            dgvMy = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(950, 420),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Button btnCancel = new Button
            {
                Text = "Seçili Randevuyu İptal Et",
                Location = new Point(15, 450),
                Size = new Size(230, 40),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            Button btnRefresh = new Button
            {
                Text = "Yenile",
                Location = new Point(260, 450),
                Size = new Size(120, 40),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnRefresh.Click += (s, e) => LoadMyAppointments();

            tab.Controls.AddRange(new Control[] { dgvMy, btnCancel, btnRefresh });
        }

        // ---------------- Veri yükleme ----------------

        private void LoadDepartments()
        {
            try
            {
                // Önce DisplayMember/ValueMember, sonra DataSource atanır (olay sırası karışmasın diye)
                cmbDepartment.DisplayMember = "name";
                cmbDepartment.ValueMember = "id";
                cmbDepartment.DataSource = _docRepo.GetDepartments();
                LoadDoctors();
            }
            catch (Exception ex) { MessageBox.Show("Bölümler yüklenemedi: " + ex.Message); }
        }

        private void LoadDoctors()
        {
            if (!TryGetId(cmbDepartment, out int depId))
            {
                cmbDoctor.DataSource = null;
                return;
            }

            try
            {
                cmbDoctor.DisplayMember = "full_name";
                cmbDoctor.ValueMember = "id";
                cmbDoctor.DataSource = _docRepo.GetDoctorsByDepartment(depId);
                LoadFreeSlots();
            }
            catch (Exception ex) { MessageBox.Show("Doktorlar yüklenemedi: " + ex.Message); }
        }

        // Seçili doktor ve tarih için sadece BOŞ saatleri gösterir
        private void LoadFreeSlots()
        {
            cmbTime.Items.Clear();
            lblSlotInfo.Text = "";

            if (!TryGetId(cmbDoctor, out int doctorId))
            {
                lblSlotInfo.Text = "Bu bölümde doktor bulunamadı.";
                return;
            }

            try
            {
                List<string> booked = _appRepo.GetBookedTimes(doctorId, dtpDate.Value.Date);
                bool isToday = dtpDate.Value.Date == DateTime.Today;
                TimeSpan now = DateTime.Now.TimeOfDay;

                foreach (string slot in AllSlots)
                {
                    if (booked.Contains(slot)) continue;
                    if (isToday && TimeSpan.Parse(slot) <= now) continue; // geçmiş saatleri gösterme
                    cmbTime.Items.Add(slot);
                }

                if (cmbTime.Items.Count > 0) cmbTime.SelectedIndex = 0;
                else lblSlotInfo.Text = "Bu tarihte boş saat yok. Başka bir tarih deneyin.";
            }
            catch (Exception ex) { MessageBox.Show("Saatler yüklenemedi: " + ex.Message); }
        }

        private void LoadMyAppointments()
        {
            try { dgvMy.DataSource = _appRepo.GetByPatient(Session.PatientId); }
            catch (Exception ex) { MessageBox.Show("Randevularınız yüklenemedi: " + ex.Message); }
        }

        // ---------------- Düğme olayları ----------------

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (!TryGetId(cmbDoctor, out int doctorId) || cmbTime.SelectedItem == null)
            {
                MessageBox.Show("Lütfen doktor, tarih ve saat seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _appRepo.Add(new Appointment
                {
                    PatientId = Session.PatientId,
                    DoctorId = doctorId,
                    AppointmentDate = dtpDate.Value.Date,
                    AppointmentTime = TimeSpan.Parse(cmbTime.SelectedItem.ToString()!),
                    Notes = txtNotes.Text.Trim()
                });

                MessageBox.Show("Randevunuz oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNotes.Clear();
                LoadFreeSlots();
                LoadMyAppointments();
                tabs.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Randevu Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadFreeSlots();
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            if (dgvMy.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iptal edilecek randevuyu listeden seçiniz.");
                return;
            }

            int appId = Convert.ToInt32(dgvMy.CurrentRow.Cells["ID"].Value);
            if (MessageBox.Show("Seçili randevuyu iptal etmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _appRepo.CancelByPatient(appId, Session.PatientId);
                MessageBox.Show("Randevunuz iptal edildi.");
                LoadMyAppointments();
                LoadFreeSlots();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        // ComboBox'tan güvenli şekilde id okur (bağlama sırasında SelectedValue DataRowView olabilir)
        private static bool TryGetId(ComboBox combo, out int id)
        {
            id = 0;
            return combo.SelectedValue != null && int.TryParse(combo.SelectedValue.ToString(), out id);
        }
    }
}

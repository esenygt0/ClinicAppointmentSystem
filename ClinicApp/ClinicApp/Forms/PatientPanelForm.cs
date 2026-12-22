using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;
using ClinicApp.Models;
using System.Drawing.Printing;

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
            this.Text = "Clinic Appointment System - Patient Panel";
            this.Size = new Size(1000, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            // ---------- Üst bilgi paneli ----------
            Panel header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.FromArgb(51, 65, 85) };
            header.Controls.Add(new Label
            {
                Text = "PATIENT PANEL",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            });

            Button btnLogout = new Button
            {
                Text = "Log Out",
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
                Text = $"Welcome, {Session.FullName}",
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
            TabPage tabBook = new TabPage("Book Appointment");
            TabPage tabMy = new TabPage("My Appointments");
            tabs.TabPages.AddRange(new[] { tabBook, tabMy });
            tabs.SelectedIndexChanged += (s, e) => { if (tabs.SelectedIndex == 1) LoadMyAppointments(); };

            BuildBookingTab(tabBook);
            BuildMyAppointmentsTab(tabMy);

            this.Controls.Add(tabs);
            this.Controls.Add(header);
        }

        private void BuildBookingTab(TabPage tab)
        {
            GroupBox grp = new GroupBox { Text = "New Appointment", Location = new Point(20, 20), Size = new Size(380, 480), Font = new Font("Segoe UI", 9.5f) };

            grp.Controls.Add(new Label { Text = "Department:", Location = new Point(15, 30), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(15, 52), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDepartment.SelectedIndexChanged += (s, e) => LoadDoctors();

            grp.Controls.Add(new Label { Text = "Doctor:", Location = new Point(15, 90), AutoSize = true });
            cmbDoctor = new ComboBox { Location = new Point(15, 112), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDoctor.SelectedIndexChanged += (s, e) => LoadFreeSlots();

            grp.Controls.Add(new Label { Text = "Appointment Date:", Location = new Point(15, 150), AutoSize = true });
            dtpDate = new DateTimePicker
            {
                Location = new Point(15, 172),
                Width = 340,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                MaxDate = DateTime.Today.AddDays(90)
            };
            dtpDate.ValueChanged += (s, e) => LoadFreeSlots();

            grp.Controls.Add(new Label { Text = "Available Times:", Location = new Point(15, 210), AutoSize = true });
            cmbTime = new ComboBox { Location = new Point(15, 232), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            lblSlotInfo = new Label { Location = new Point(15, 262), AutoSize = true, ForeColor = Color.Firebrick };

            grp.Controls.Add(new Label { Text = "Complaint / Note (optional):", Location = new Point(15, 290), AutoSize = true });
            txtNotes = new TextBox { Location = new Point(15, 312), Width = 340, Height = 70, Multiline = true, MaxLength = 255 };

            Button btnBook = new Button
            {
                Text = "Confirm Appointment",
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
                Text = "How do I book an appointment?\n\n1) Choose a department and a doctor.\n2) Pick a date; the free times of that day are listed.\n3) Press \"Confirm Appointment\".\n\nYou can view and cancel your appointments\nin the \"My Appointments\" tab.",
                Location = new Point(430, 40),
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI", 10.5f)
            };

            tab.Controls.AddRange(new Control[] { grp, info });
        }

        private void BuildMyAppointmentsTab(TabPage tab)
        {
            // Alt kısımda sabit duracak buton paneli
            Panel pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(15, 10, 15, 10)
            };

            Button btnCancel = new Button
            {
                Text = "Cancel Selected Appointment",
                Size = new Size(230, 40),
                Location = new Point(15, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Size = new Size(120, 40),
                Location = new Point(260, 10),
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => LoadMyAppointments();

            Button btnPrescriptionPdf = new Button
            {
                Text = "Prescription PDF",
                Size = new Size(190, 40),
                Location = new Point(395, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrescriptionPdf.FlatAppearance.BorderSize = 0;
            btnPrescriptionPdf.Click += BtnPrescriptionPdf_Click;
            pnlBottom.Controls.Add(btnPrescriptionPdf);

            pnlBottom.Controls.Add(btnCancel);
            pnlBottom.Controls.Add(btnRefresh);

            // Tablo, üstte kalan tüm alanı otomatik doldurur
            dgvMy = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Önce tablo, sonra alt panel eklenmeli (veya tablo öne getirilmeli)
            tab.Controls.Add(dgvMy);
            tab.Controls.Add(pnlBottom);
            dgvMy.BringToFront();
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
            catch (Exception ex) { MessageBox.Show("Could not load departments: " + ex.Message); }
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
            catch (Exception ex) { MessageBox.Show("Could not load doctors: " + ex.Message); }
        }

        // Seçili doktor ve tarih için sadece BOŞ saatleri gösterir
        private void LoadFreeSlots()
        {
            cmbTime.Items.Clear();
            lblSlotInfo.Text = "";

            if (!TryGetId(cmbDoctor, out int doctorId))
            {
                lblSlotInfo.Text = "No doctor found in this department.";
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
                    if (isToday && TimeSpan.Parse(slot) <= now) continue; // skip past times
                    cmbTime.Items.Add(slot);
                }

                if (cmbTime.Items.Count > 0) cmbTime.SelectedIndex = 0;
                else lblSlotInfo.Text = "No free times on this date. Try another date.";
            }
            catch (Exception ex) { MessageBox.Show("Could not load times: " + ex.Message); }
        }

        private void LoadMyAppointments()
        {
            try { dgvMy.DataSource = _appRepo.GetByPatient(Session.PatientId); }
            catch (Exception ex) { MessageBox.Show("Could not load your appointments: " + ex.Message); }
        }

        // ---------------- Düğme olayları ----------------

        private void BtnBook_Click(object? sender, EventArgs e)
        {
            if (!TryGetId(cmbDoctor, out int doctorId) || cmbTime.SelectedItem == null)
            {
                MessageBox.Show("Please select a doctor, date and time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                MessageBox.Show("Your appointment has been booked.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNotes.Clear();
                LoadFreeSlots();
                LoadMyAppointments();
                tabs.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Appointment Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadFreeSlots();
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            if (dgvMy.CurrentRow == null)
            {
                MessageBox.Show("Please select the appointment to cancel from the list.");
                return;
            }

            int appId = Convert.ToInt32(dgvMy.CurrentRow.Cells["ID"].Value);
            if (MessageBox.Show("Are you sure you want to cancel the selected appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _appRepo.CancelByPatient(appId, Session.PatientId);
                MessageBox.Show("Your appointment has been cancelled.");
                LoadMyAppointments();
                LoadFreeSlots();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        // ComboBox'tan güvenli şekilde id okur (bağlama sırasında SelectedValue DataRowView olabilir)
        private static bool TryGetId(ComboBox combo, out int id)
        {
            id = 0;
            return combo.SelectedValue != null && int.TryParse(combo.SelectedValue.ToString(), out id);
        }

        private void PatientPanelForm_Load(object sender, EventArgs e)
        {

        }
        private void BtnPrescriptionPdf_Click(object? sender, EventArgs e)
        {
            if (dgvMy.CurrentRow == null)
            {
                MessageBox.Show("Please select the appointment whose prescription you want.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvMy.CurrentRow;
            string durum = row.Cells["Status"].Value?.ToString() ?? "";
            string tani = row.Cells["Diagnosis"].Value?.ToString() ?? "";
            string recete = row.Cells["Prescription"].Value?.ToString() ?? "";

            if (durum != "Completed" || string.IsNullOrWhiteSpace(recete))
            {
                MessageBox.Show("No prescription has been written for this appointment yet.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Rastgele Reçete Numarası (Örn: REC-2026-482917)
            string receteNo = $"RX-{DateTime.Now.Year}-{new Random().Next(100000, 999999)}";
            string bolum = row.Cells["Department"].Value?.ToString() ?? "";
            string doktor = row.Cells["Doctor"].Value?.ToString() ?? "";
            string tarih = Convert.ToDateTime(row.Cells["Date"].Value).ToString("yyyy-MM-dd");
            string saat = row.Cells["Time"].Value?.ToString() ?? "";

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF File (*.pdf)|*.pdf",
                FileName = $"Prescription_{receteNo}.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                PrintDocument pd = new PrintDocument();
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = sfd.FileName;

                pd.PrintPage += (s, ev) =>
                {
                    Graphics g = ev.Graphics!;
                    Font titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
                    Font boldFont = new Font("Segoe UI", 11, FontStyle.Bold);
                    Font normalFont = new Font("Segoe UI", 11, FontStyle.Regular);
                    float y = 60;

                    g.DrawString("CLINIC APPOINTMENT SYSTEM - E-PRESCRIPTION", titleFont, Brushes.DarkSlateBlue, 60, y);
                    y += 45;
                    g.DrawLine(new Pen(Color.DarkSlateBlue, 2), 60, y, 760, y);
                    y += 25;

                    g.DrawString($"Prescription No: {receteNo}", boldFont, Brushes.DarkRed, 60, y);
                    g.DrawString($"Issued: {DateTime.Now:yyyy-MM-dd HH:mm}", normalFont, Brushes.Black, 480, y);
                    y += 40;

                    g.DrawString($"Patient: {Session.FullName}", normalFont, Brushes.Black, 60, y); y += 28;
                    g.DrawString($"Department: {bolum}", normalFont, Brushes.Black, 60, y); y += 28;
                    g.DrawString($"Doctor: {doktor}", normalFont, Brushes.Black, 60, y); y += 28;
                    g.DrawString($"Appointment Date / Time: {tarih} - {saat}", normalFont, Brushes.Black, 60, y); y += 45;

                    g.DrawString("Diagnosis:", boldFont, Brushes.Black, 60, y); y += 25;
                    g.DrawString(tani, normalFont, Brushes.Black, new RectangleF(60, y, 700, 80)); y += 90;

                    g.DrawString("Prescription / Medication:", boldFont, Brushes.Black, 60, y); y += 25;
                    g.DrawString(recete, normalFont, Brushes.Black, new RectangleF(60, y, 700, 200)); y += 220;

                    g.DrawLine(Pens.Gray, 60, y, 760, y);
                    y += 15;
                    g.DrawString("This document was generated electronically by the system.", new Font("Segoe UI", 9, FontStyle.Italic), Brushes.Gray, 60, y);
                };

                pd.Print();
                MessageBox.Show($"Prescription saved as PDF!\nPrescription No: {receteNo}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while creating the PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

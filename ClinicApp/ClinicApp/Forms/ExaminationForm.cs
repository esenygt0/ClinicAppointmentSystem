using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;
using ClinicApp.Models;

namespace ClinicApp.Forms
{
    public partial class ExaminationForm : Form
    {
        private readonly AppointmentRepository _repo = new AppointmentRepository();
        private DataGridView dgv;
        private TextBox txtDiagnosis, txtPrescription, txtDoctorNotes;
        private Label lblSelectedPatient;
        private int _selectedAppointmentId = 0;

        public ExaminationForm()
        {
            InitializeComponent();
            BuildUI();
            UiStyle.Apply(this);
            LoadData();
        }

        private void BuildUI()
        {
            dgv = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(880, 220),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                AllowUserToResizeColumns = true,
                AllowUserToResizeRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                ScrollBars = ScrollBars.Both,


                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            };
            dgv.CellClick += Dgv_CellClick;

            GroupBox grp = new GroupBox { Text = "Muayene Bulguları ve Reçete", Location = new Point(15, 245), Size = new Size(880, 250), Font = new Font("Segoe UI", 9.5f) };

            lblSelectedPatient = new Label { Text = "Seçili Randevu: Henüz seçilmedi (Yukarıdaki listeden bir hastaya tıklayın)", Location = new Point(15, 28), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.DarkSlateBlue };

            grp.Controls.Add(new Label { Text = "Tanı (Diagnosis):", Location = new Point(15, 60), AutoSize = true });
            txtDiagnosis = new TextBox { Location = new Point(15, 82), Width = 400 };

            grp.Controls.Add(new Label { Text = "Doktor Notu:", Location = new Point(15, 118), AutoSize = true });
            txtDoctorNotes = new TextBox { Location = new Point(15, 140), Width = 400, Height = 85, Multiline = true };

            grp.Controls.Add(new Label { Text = "Reçete (İlaçlar ve Kullanım):", Location = new Point(445, 60), AutoSize = true });
            txtPrescription = new TextBox { Location = new Point(445, 82), Width = 415, Height = 95, Multiline = true };

            Button btnSave = new Button { Text = "Muayeneyi Kaydet ve Tamamla", Location = new Point(445, 188), Size = new Size(415, 38), BackColor = Color.SeaGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.Click += BtnSave_Click;

            grp.Controls.AddRange(new Control[] { lblSelectedPatient, txtDiagnosis, txtDoctorNotes, txtPrescription, btnSave });
            this.Controls.AddRange(new Control[] { dgv, grp });
        }

        private void LoadData()
        {
            try
            {
                // Doktor giriş yaptıysa sadece kendi hastalarını görür; Admin/Sekreter hepsini görür.
                dgv.DataSource = Session.Role == "Doctor" ? _repo.GetByDoctorUser(Session.UserId) : _repo.GetAll();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedAppointmentId = Convert.ToInt32(row.Cells["ID"].Value);
            lblSelectedPatient.Text = $"Seçili Randevu #{_selectedAppointmentId} - Hasta: {row.Cells["Hasta"].Value} | Doktor: {row.Cells["Doktor"].Value}";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_selectedAppointmentId == 0)
            {
                MessageBox.Show("Lütfen önce listeden muayene edilecek randevuyu seçiniz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show("Tanı alanı boş bırakılamaz.");
                return;
            }

            try
            {
                _repo.SaveMedicalRecord(new MedicalRecord
                {
                    AppointmentId = _selectedAppointmentId,
                    Diagnosis = txtDiagnosis.Text.Trim(),
                    Prescription = txtPrescription.Text.Trim(),
                    DoctorNotes = txtDoctorNotes.Text.Trim()
                });
                MessageBox.Show("Muayene kaydı tamamlandı ve randevu durumu güncellendi.");
                txtDiagnosis.Clear(); txtPrescription.Clear(); txtDoctorNotes.Clear();
                _selectedAppointmentId = 0;
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message); }
        }
    }
}
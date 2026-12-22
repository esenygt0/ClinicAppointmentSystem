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
        private string _selectedStatus = "";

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

            GroupBox grp = new GroupBox { Text = "Examination Findings and Prescription", Location = new Point(15, 245), Size = new Size(880, 250), Font = new Font("Segoe UI", 9.5f) };

            lblSelectedPatient = new Label { Text = "Selected Appointment: none yet (click a patient in the list above)", Location = new Point(15, 28), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.DarkSlateBlue };

            grp.Controls.Add(new Label { Text = "Diagnosis:", Location = new Point(15, 60), AutoSize = true });
            txtDiagnosis = new TextBox { Location = new Point(15, 82), Width = 400 };

            grp.Controls.Add(new Label { Text = "Doctor's Note:", Location = new Point(15, 118), AutoSize = true });
            txtDoctorNotes = new TextBox { Location = new Point(15, 140), Width = 400, Height = 85, Multiline = true };

            grp.Controls.Add(new Label { Text = "Prescription (Medication and Usage):", Location = new Point(445, 60), AutoSize = true });
            txtPrescription = new TextBox { Location = new Point(445, 82), Width = 415, Height = 95, Multiline = true };

            Button btnSave = new Button { Text = "Save Examination and Complete", Location = new Point(445, 188), Size = new Size(415, 38), BackColor = Color.SeaGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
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
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedAppointmentId = Convert.ToInt32(row.Cells["ID"].Value);
            _selectedStatus = row.Cells["Status"].Value?.ToString() ?? "";
            lblSelectedPatient.Text = $"Selected Appointment #{_selectedAppointmentId} - Patient: {row.Cells["Patient"].Value} | Doctor: {row.Cells["Doctor"].Value}";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_selectedAppointmentId == 0)
            {
                MessageBox.Show("Please select the appointment to examine from the list first.");
                return;
            }
            if (_selectedStatus != "Scheduled")
            {
                MessageBox.Show("Only appointments with status 'Scheduled' can be examined. Please select a scheduled appointment.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show("The diagnosis field cannot be empty.");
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
                MessageBox.Show("Examination saved and appointment status updated.");
                txtDiagnosis.Clear(); txtPrescription.Clear(); txtDoctorNotes.Clear();
                _selectedAppointmentId = 0;
                _selectedStatus = "";
                lblSelectedPatient.Text = "Selected Appointment: none yet (click a patient in the list above)";
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Save error: " + ex.Message); }
        }
    }
}
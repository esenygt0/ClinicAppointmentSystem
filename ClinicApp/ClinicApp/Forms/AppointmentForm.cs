using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;
using ClinicApp.Models;

namespace ClinicApp.Forms
{
    public partial class AppointmentForm : Form
    {
        private readonly AppointmentRepository _appRepo = new AppointmentRepository();
        private readonly PatientRepository _patRepo = new PatientRepository();
        private readonly DoctorRepository _docRepo = new DoctorRepository();

        private ComboBox cmbPatient, cmbDepartment, cmbDoctor, cmbTime;
        private DateTimePicker dtpDate;
        private TextBox txtNotes;
        private DataGridView dgv;

        public AppointmentForm()
        {
            InitializeComponent();
            BuildUI();
            UiStyle.Apply(this);
            LoadDropdowns();
            LoadAppointments();
        }

        private void BuildUI()
        {
            GroupBox grp = new GroupBox { Text = "Create New Appointment", Location = new Point(15, 15), Size = new Size(320, 480), Font = new Font("Segoe UI", 9.5f) };

            grp.Controls.Add(new Label { Text = "Select Patient:", Location = new Point(15, 30), AutoSize = true });
            cmbPatient = new ComboBox { Location = new Point(15, 52), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Department:", Location = new Point(15, 88), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(15, 110), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDepartment.SelectedIndexChanged += (s, e) => FilterDoctors();

            grp.Controls.Add(new Label { Text = "Doctor:", Location = new Point(15, 146), AutoSize = true });
            cmbDoctor = new ComboBox { Location = new Point(15, 168), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Appointment Date:", Location = new Point(15, 204), AutoSize = true });
            dtpDate = new DateTimePicker { Location = new Point(15, 226), Width = 280, Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };

            grp.Controls.Add(new Label { Text = "Appointment Time:", Location = new Point(15, 262), AutoSize = true });
            cmbTime = new ComboBox { Location = new Point(15, 284), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTime.Items.AddRange(new object[] { "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00" });
            cmbTime.SelectedIndex = 0;

            grp.Controls.Add(new Label { Text = "Complaint / Note:", Location = new Point(15, 320), AutoSize = true });
            txtNotes = new TextBox { Location = new Point(15, 342), Width = 280, Height = 55, Multiline = true };

            Button btnCreate = new Button { Text = "Create Appointment", Location = new Point(15, 408), Size = new Size(135, 38), BackColor = Color.SeaGreen, ForeColor = Color.White };
            Button btnCancel = new Button { Text = "Cancel Selected", Location = new Point(160, 408), Size = new Size(135, 38), BackColor = Color.IndianRed, ForeColor = Color.White };

            btnCreate.Click += BtnCreate_Click;
            btnCancel.Click += BtnCancel_Click;

            grp.Controls.AddRange(new Control[] { cmbPatient, cmbDepartment, cmbDoctor, dtpDate, cmbTime, txtNotes, btnCreate, btnCancel });

            dgv = new DataGridView
            {
                Location = new Point(355, 22),
                Size = new Size(this.ClientSize.Width - 375, this.ClientSize.Height - 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeColumns = true,
                AllowUserToResizeRows = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                ScrollBars = ScrollBars.Both
            };

            this.Controls.AddRange(new Control[] { grp, dgv });
        }

        private void LoadDropdowns()
        {
            try
            {
                cmbPatient.DataSource = _patRepo.GetAll();
                cmbPatient.DisplayMember = "Full Name";
                cmbPatient.ValueMember = "ID";

                cmbDepartment.DataSource = _docRepo.GetDepartments();
                cmbDepartment.DisplayMember = "name";
                cmbDepartment.ValueMember = "id";
                FilterDoctors();
            }
            catch (Exception ex) { MessageBox.Show("List loading error: " + ex.Message); }
        }

        private void FilterDoctors()
        {
            if (cmbDepartment.SelectedValue == null || cmbDepartment.SelectedValue is System.Data.DataRowView) return;
            int depId = Convert.ToInt32(cmbDepartment.SelectedValue);
            cmbDoctor.DataSource = _docRepo.GetDoctorsByDepartment(depId);
            cmbDoctor.DisplayMember = "full_name";
            cmbDoctor.ValueMember = "id";
        }

        private void LoadAppointments()
        {
            try { dgv.DataSource = _appRepo.GetAll(); }
            catch (Exception ex) { MessageBox.Show("Appointment list error: " + ex.Message); }
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null || cmbDoctor.SelectedValue == null)
            {
                MessageBox.Show("Please select a patient and a doctor.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _appRepo.Add(new Appointment
                {
                    PatientId = Convert.ToInt32(cmbPatient.SelectedValue),
                    DoctorId = Convert.ToInt32(cmbDoctor.SelectedValue),
                    AppointmentDate = dtpDate.Value.Date,
                    AppointmentTime = TimeSpan.Parse(cmbTime.SelectedItem!.ToString()!),
                    Notes = txtNotes.Text.Trim()
                });
                MessageBox.Show("Appointment created successfully.");
                txtNotes.Clear();
                LoadAppointments();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Appointment Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int appId = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
            try
            {
                _appRepo.UpdateStatus(appId, "Cancelled");
                MessageBox.Show("Appointment cancelled.");
                LoadAppointments();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;
using ClinicApp.Models;

namespace ClinicApp.Forms
{
    public partial class PatientForm : Form
    {
        private readonly PatientRepository _repo = new PatientRepository();
        private int _selectedId = 0;

        private TextBox txtTc, txtName, txtPhone, txtAddress, txtSearch;
        private DateTimePicker dtpBirth;
        private RadioButton rbMale, rbFemale;
        private DataGridView dgv;

        public PatientForm()
        {
            InitializeComponent();
            BuildUI();
            UiStyle.Apply(this);
            LoadData();
        }

        private void BuildUI()
        {
            GroupBox grp = new GroupBox { Text = "Patient Details", Location = new Point(15, 15), Size = new Size(320, 480), Font = new Font("Segoe UI", 9.5f) };

            grp.Controls.Add(new Label { Text = "National ID (11 digits):", Location = new Point(15, 30), AutoSize = true });
            txtTc = new TextBox { Location = new Point(15, 52), Width = 280, MaxLength = 11 };
            txtTc.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };

            grp.Controls.Add(new Label { Text = "Full Name:", Location = new Point(15, 85), AutoSize = true });
            txtName = new TextBox { Location = new Point(15, 107), Width = 280 };

            grp.Controls.Add(new Label { Text = "Date of Birth:", Location = new Point(15, 140), AutoSize = true });
            dtpBirth = new DateTimePicker { Location = new Point(15, 162), Width = 280, Format = DateTimePickerFormat.Short };

            grp.Controls.Add(new Label { Text = "Gender:", Location = new Point(15, 195), AutoSize = true });
            rbMale = new RadioButton { Text = "Male", Location = new Point(15, 218), Checked = true, AutoSize = true };
            rbFemale = new RadioButton { Text = "Female", Location = new Point(100, 218), AutoSize = true };

            grp.Controls.Add(new Label { Text = "Phone:", Location = new Point(15, 250), AutoSize = true });
            txtPhone = new TextBox { Location = new Point(15, 272), Width = 280 };

            grp.Controls.Add(new Label { Text = "Address:", Location = new Point(15, 305), AutoSize = true });
            txtAddress = new TextBox { Location = new Point(15, 327), Width = 280, Height = 55, Multiline = true };

            Button btnAdd = new Button { Text = "Add", Location = new Point(15, 395), Size = new Size(85, 35), BackColor = Color.SeaGreen, ForeColor = Color.White };
            Button btnUpdate = new Button { Text = "Update", Location = new Point(110, 395), Size = new Size(85, 35), BackColor = Color.SteelBlue, ForeColor = Color.White };
            Button btnDelete = new Button { Text = "Delete", Location = new Point(205, 395), Size = new Size(85, 35), BackColor = Color.IndianRed, ForeColor = Color.White };
            Button btnClear = new Button { Text = "Clear", Location = new Point(15, 438), Size = new Size(275, 30) };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearFields();

            grp.Controls.AddRange(new Control[] { txtTc, txtName, dtpBirth, rbMale, rbFemale, txtPhone, txtAddress, btnAdd, btnUpdate, btnDelete, btnClear });

            // Sağ Taraf: Arama ve DataGridView
            Label lblSearch = new Label { Text = "Search Patient (Name / ID):", Location = new Point(355, 20), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(490, 17), Width = 250 };
            txtSearch.TextChanged += (s, e) => dgv.DataSource = _repo.Search(txtSearch.Text.Trim());

            dgv = new DataGridView
            {
                Location = new Point(355, 50),
                Size = new Size(540, 445),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True },
                AllowUserToResizeColumns = true,
                AllowUserToResizeRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                ScrollBars = ScrollBars.Both
            };
            dgv.CellClick += Dgv_CellClick;

            this.Controls.AddRange(new Control[] { grp, lblSearch, txtSearch, dgv });
        }

        private void LoadData()
        {
            try { dgv.DataSource = _repo.GetAll(); }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private bool ValidateInput()
        {
            if (txtTc.Text.Length != 11 || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("National ID must be 11 digits and Full Name cannot be empty!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                _repo.Add(new Patient
                {
                    NationalId = txtTc.Text.Trim(),
                    FullName = txtName.Text.Trim(),
                    BirthDate = dtpBirth.Value,
                    Gender = rbMale.Checked ? "Male" : "Female",
                    Phone = txtPhone.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                });
                MessageBox.Show("Patient added successfully.");
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Add error: " + ex.Message); }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedId == 0 || !ValidateInput()) return;
            try
            {
                _repo.Update(new Patient
                {
                    Id = _selectedId,
                    NationalId = txtTc.Text.Trim(),
                    FullName = txtName.Text.Trim(),
                    BirthDate = dtpBirth.Value,
                    Gender = rbMale.Checked ? "Male" : "Female",
                    Phone = txtPhone.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                });
                MessageBox.Show("Patient updated.");
                ClearFields();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Update error: " + ex.Message); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            if (MessageBox.Show("Are you sure you want to delete the selected patient?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(_selectedId);
                    ClearFields();
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Delete error (a patient with appointments cannot be deleted): " + ex.Message); }
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["ID"].Value);
            txtTc.Text = row.Cells["National ID"].Value.ToString();
            txtName.Text = row.Cells["Full Name"].Value.ToString();
            dtpBirth.Value = Convert.ToDateTime(row.Cells["Birth Date"].Value);
            rbMale.Checked = row.Cells["Gender"].Value.ToString() == "Male";
            rbFemale.Checked = !rbMale.Checked;
            txtPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtAddress.Text = row.Cells["Address"].Value?.ToString();
        }

        private void ClearFields()
        {
            _selectedId = 0;
            txtTc.Clear(); txtName.Clear(); txtPhone.Clear(); txtAddress.Clear();
            rbMale.Checked = true;
        }
    }
}
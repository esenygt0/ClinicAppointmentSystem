using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;

namespace ClinicApp.Forms
{
    public partial class DoctorForm : Form
    {
        private readonly DoctorRepository _repo = new DoctorRepository();
        private TextBox txtDepName, txtDocName, txtUsername, txtPassword, txtPhone;
        private ComboBox cmbDepartment;
        private DataGridView dgvDoctors;

        public DoctorForm()
        {
            InitializeComponent();
            BuildUI();
            UiStyle.Apply(this);
            LoadData();
        }

        private void BuildUI()
        {
            // 1. Bölüm Ekleme Kutusu
            GroupBox grpDep = new GroupBox { Text = "Yeni Poliklinik / Bölüm Ekle", Location = new Point(15, 15), Size = new Size(320, 110), Font = new Font("Segoe UI", 9.5f) };
            grpDep.Controls.Add(new Label { Text = "Bölüm Adı:", Location = new Point(15, 30), AutoSize = true });
            txtDepName = new TextBox { Location = new Point(15, 52), Width = 190 };
            Button btnAddDep = new Button { Text = "Ekle", Location = new Point(215, 50), Size = new Size(80, 27), BackColor = Color.SteelBlue, ForeColor = Color.White };
            btnAddDep.Click += BtnAddDep_Click;
            grpDep.Controls.AddRange(new Control[] { txtDepName, btnAddDep });

            // 2. Doktor Ekleme Kutusu
            GroupBox grpDoc = new GroupBox { Text = "Yeni Doktor Kaydı", Location = new Point(15, 140), Size = new Size(320, 355), Font = new Font("Segoe UI", 9.5f) };

            grpDoc.Controls.Add(new Label { Text = "Doktor Ad Soyad:", Location = new Point(15, 30), AutoSize = true });
            txtDocName = new TextBox { Location = new Point(15, 52), Width = 280 };

            grpDoc.Controls.Add(new Label { Text = "Poliklinik / Bölüm:", Location = new Point(15, 85), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(15, 107), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };

            grpDoc.Controls.Add(new Label { Text = "Kullanıcı Adı (Giriş için):", Location = new Point(15, 140), AutoSize = true });
            txtUsername = new TextBox { Location = new Point(15, 162), Width = 280 };

            grpDoc.Controls.Add(new Label { Text = "Şifre:", Location = new Point(15, 195), AutoSize = true });
            txtPassword = new TextBox { Location = new Point(15, 217), Width = 280, UseSystemPasswordChar = true };

            grpDoc.Controls.Add(new Label { Text = "Telefon:", Location = new Point(15, 250), AutoSize = true });
            txtPhone = new TextBox { Location = new Point(15, 272), Width = 280 };

            Button btnAddDoc = new Button { Text = "Doktoru Kaydet", Location = new Point(15, 308), Size = new Size(280, 35), BackColor = Color.SeaGreen, ForeColor = Color.White };
            btnAddDoc.Click += BtnAddDoc_Click;

            grpDoc.Controls.AddRange(new Control[] { txtDocName, cmbDepartment, txtUsername, txtPassword, txtPhone, btnAddDoc });

            // Sağ Taraf: Doktor Listesi
            dgvDoctors = new DataGridView
            {
                Location = new Point(355, 22),
                Size = new Size(540, 473),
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

            this.Controls.AddRange(new Control[] { grpDep, grpDoc, dgvDoctors });
        }

        private void LoadData()
        {
            try
            {
                cmbDepartment.DataSource = _repo.GetDepartments();
                cmbDepartment.DisplayMember = "name";
                cmbDepartment.ValueMember = "id";

                dgvDoctors.DataSource = _repo.GetAllDoctors();
                if (dgvDoctors.Columns["department_id"] != null)
                    dgvDoctors.Columns["department_id"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Veri yükleme hatası: " + ex.Message); }
        }

        private void BtnAddDep_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDepName.Text)) return;
            try
            {
                _repo.AddDepartment(txtDepName.Text.Trim());
                txtDepName.Clear();
                LoadData();
                MessageBox.Show("Bölüm eklendi.");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void BtnAddDoc_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) || cmbDepartment.SelectedValue == null)
            {
                MessageBox.Show("Lütfen tüm zorunlu alanları doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int depId = Convert.ToInt32(cmbDepartment.SelectedValue);
                string hash = PasswordHasher.Hash(txtPassword.Text);
                _repo.AddDoctorWithUser(txtDocName.Text.Trim(), txtUsername.Text.Trim(), hash, depId, txtPhone.Text.Trim());
                MessageBox.Show("Doktor ve kullanıcı hesabı başarıyla oluşturuldu.");
                txtDocName.Clear(); txtUsername.Clear(); txtPassword.Clear(); txtPhone.Clear();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Doktor ekleme hatası: " + ex.Message); }
        }
    }
}
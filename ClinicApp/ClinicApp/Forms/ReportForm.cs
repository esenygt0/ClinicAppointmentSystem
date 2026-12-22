using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ClinicApp.Data;
using ClinicApp.Helpers;

namespace ClinicApp.Forms
{
    public partial class ReportForm : Form
    {
        private DataGridView dgvReport;
        private Label lblTotalPatients, lblTotalDoctors, lblTotalApps;

        public ReportForm()
        {
            InitializeComponent();
            BuildUI();
            UiStyle.Apply(this);
            LoadSummary();
        }

        private void BuildUI()
        {
            lblTotalPatients = CreateStatCard("Total Patients: 0", Color.SteelBlue, new Point(15, 15));
            lblTotalDoctors = CreateStatCard("Total Doctors: 0", Color.SeaGreen, new Point(315, 15));
            lblTotalApps = CreateStatCard("Total Appointments: 0", Color.DarkSlateBlue, new Point(615, 15));

            Button btnExport = new Button
            {
                Text = "Export Report as Excel (CSV)",
                Location = new Point(15, 100),
                Size = new Size(250, 38),
                BackColor = Color.FromArgb(21, 128, 61),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnExport.Click += BtnExport_Click;

            dgvReport = new DataGridView
            {
                Location = new Point(15, 150),
                Size = new Size(880, 345),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                AllowUserToResizeColumns = true,
                AllowUserToResizeRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                ScrollBars = ScrollBars.Both,


                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            };

            this.Controls.AddRange(new Control[] { lblTotalPatients, lblTotalDoctors, lblTotalApps, btnExport, dgvReport });
        }

        private Label CreateStatCard(string text, Color color, Point loc)
        {
            return new Label
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = loc,
                Size = new Size(280, 70)
            };
        }

        private void LoadSummary()
        {
            try
            {
                lblTotalPatients.Text = "Total Patients: " + DbHelper.ExecuteScalar("SELECT COUNT(*) FROM patients");
                lblTotalDoctors.Text = "Total Doctors: " + DbHelper.ExecuteScalar("SELECT COUNT(*) FROM doctors");
                lblTotalApps.Text = "Total Appointments: " + DbHelper.ExecuteScalar("SELECT COUNT(*) FROM appointments");

                string sql = @"SELECT dep.name AS 'Department', 
                      IFNULL(u.full_name, 'Unassigned') AS 'Doctor',
                      COUNT(a.id) AS 'Total Appointments',
                      SUM(CASE WHEN a.status='Completed' THEN 1 ELSE 0 END) AS 'Completed',
                      SUM(CASE WHEN a.status='Scheduled' THEN 1 ELSE 0 END) AS 'Pending',
                      SUM(CASE WHEN a.status='Cancelled' THEN 1 ELSE 0 END) AS 'Cancelled'
               FROM departments dep
               LEFT JOIN doctors d ON d.department_id = dep.id
               LEFT JOIN users u ON d.user_id = u.id
               LEFT JOIN appointments a ON a.doctor_id = d.id
               GROUP BY dep.id, dep.name, d.id, u.full_name
               ORDER BY dep.name ASC, u.full_name ASC";
                dgvReport.DataSource = DbHelper.ExecuteQuery(sql);
            }
            catch (Exception ex) { MessageBox.Show("Report error: " + ex.Message); }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0) return;

            using SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = "Clinic_Report.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    // Başlıklar
                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                        sb.Append(dgvReport.Columns[i].HeaderText + ";");
                    sb.AppendLine();

                    // Satırlar
                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                            sb.Append(row.Cells[i].Value?.ToString() + ";");
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Report exported successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Export error: " + ex.Message); }
            }
        }
    }
}
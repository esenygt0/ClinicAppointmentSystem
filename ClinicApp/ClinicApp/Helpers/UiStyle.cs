using System.Drawing;
using System.Windows.Forms;

namespace ClinicApp.Helpers
{
    // Bütün ekranlarda ortak görünüm: tablolar ve düğmeler tek yerden güzelleştirilir.
    public static class UiStyle
    {
        private static readonly Color Dark = Color.FromArgb(30, 41, 59);
        private static readonly Color Zebra = Color.FromArgb(241, 245, 249);
        private static readonly Color Accent = Color.FromArgb(37, 99, 235);
        private static readonly Color Line = Color.FromArgb(203, 213, 225);

        // Bir ekrandaki tüm tabloları ve düğmeleri (iç içe olanlar dahil) biçimlendirir.
        public static void Apply(Control root)
        {
            foreach (Control c in root.Controls)
            {
                if (c is DataGridView grid) StyleGrid(grid);
                else if (c is Button btn) StyleButton(btn);
                Apply(c);
            }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;            // soldaki boş sütunu kaldırır
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Zebra;
            grid.DefaultCellStyle.SelectionBackColor = Accent;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.GridColor = Line;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowTemplate.Height = 28;
        }

        private static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;

            if (btn.BackColor != SystemColors.Control)
            {
                btn.FlatAppearance.BorderSize = 0;     // renkli düğmeler
            }
            else
            {
                btn.BackColor = Color.White;           // renksiz düğmeler: beyaz, ince çerçeve
                btn.FlatAppearance.BorderColor = Line;
            }
        }
    }
}

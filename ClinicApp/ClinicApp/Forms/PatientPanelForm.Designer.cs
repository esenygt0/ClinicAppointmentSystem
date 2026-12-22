namespace ClinicApp.Forms
{
    partial class PatientPanelForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // PatientPanelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 640);
            Name = "PatientPanelForm";
            Text = "Patient Panel";
            Load += PatientPanelForm_Load;
            ResumeLayout(false);
        }

        #endregion
    }
}

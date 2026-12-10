using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.Forms
{
    partial class OperationPdfReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnSelectFile = new Button();
            lblFileName = new Label();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            btnCreate = new Button();
            SuspendLayout();

            btnSelectFile.Location = new Point(25, 25);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new Size(95, 28);
            btnSelectFile.Text = "Выбрать";
            btnSelectFile.Click += btnSelectFile_Click;

            lblFileName.AutoSize = true;
            lblFileName.Location = new Point(135, 31);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(92, 15);
            lblFileName.Text = "Файл не выбран";

            lblDate.AutoSize = true;
            lblDate.Location = new Point(25, 75);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(37, 15);
            lblDate.Text = "Дата:";

            dtpDate.Location = new Point(80, 71);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(220, 23);

            btnCreate.Location = new Point(105, 118);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(125, 30);
            btnCreate.Text = "Сформировать";
            btnCreate.Click += btnCreate_Click;

            ClientSize = new Size(330, 170);
            Controls.Add(btnCreate);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(lblFileName);
            Controls.Add(btnSelectFile);
            Name = "OperationPdfReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Распределение операций (PDF)";
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnSelectFile;
        private Label lblFileName;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Button btnCreate;
    }
}

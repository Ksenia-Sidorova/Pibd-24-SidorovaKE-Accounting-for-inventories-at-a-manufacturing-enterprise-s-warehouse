using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.Forms
{
    partial class OperationExcelReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblPath = new Label();
            txtFilePath = new TextBox();
            btnSelectFile = new Button();
            lblMaterial = new Label();
            cmbMaterial = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            btnCreate = new Button();
            SuspendLayout();

            lblPath.AutoSize = true;
            lblPath.Location = new Point(25, 22);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(83, 15);
            lblPath.Text = "Путь до файла:";

            txtFilePath.Location = new Point(125, 19);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(210, 23);

            btnSelectFile.Location = new Point(342, 18);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new Size(35, 25);
            btnSelectFile.Text = "...";
            btnSelectFile.Click += btnSelectFile_Click;

            lblMaterial.AutoSize = true;
            lblMaterial.Location = new Point(25, 60);
            lblMaterial.Name = "lblMaterial";
            lblMaterial.Size = new Size(65, 15);
            lblMaterial.Text = "Материал:";

            cmbMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaterial.Location = new Point(125, 57);
            cmbMaterial.Name = "cmbMaterial";
            cmbMaterial.Size = new Size(252, 23);

            lblStart.AutoSize = true;
            lblStart.Location = new Point(25, 98);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(76, 15);
            lblStart.Text = "Дата начала:";

            dtpStart.Location = new Point(125, 95);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(252, 23);

            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(25, 136);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(92, 15);
            lblEnd.Text = "Дата окончания:";

            dtpEnd.Location = new Point(125, 133);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(252, 23);

            btnCreate.Location = new Point(140, 178);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(125, 30);
            btnCreate.Text = "Сформировать";
            btnCreate.Click += btnCreate_Click;

            ClientSize = new Size(405, 225);
            Controls.Add(btnCreate);
            Controls.Add(dtpEnd);
            Controls.Add(lblEnd);
            Controls.Add(dtpStart);
            Controls.Add(lblStart);
            Controls.Add(cmbMaterial);
            Controls.Add(lblMaterial);
            Controls.Add(btnSelectFile);
            Controls.Add(txtFilePath);
            Controls.Add(lblPath);
            Name = "OperationExcelReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по движению материала";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblPath;
        private TextBox txtFilePath;
        private Button btnSelectFile;
        private Label lblMaterial;
        private ComboBox cmbMaterial;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Button btnCreate;
    }
}

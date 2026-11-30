using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.Forms
{
    partial class MaterialEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblUnit = new Label();
            txtUnit = new TextBox();
            lblMinOstatok = new Label();
            txtMinOstatok = new TextBox();
            lblStatus = new Label();
            clbStatus = new CheckedListBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblName.AutoSize = true;
            lblName.Location = new Point(25, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(63, 15);
            lblName.Text = "Название:";

            txtName.Location = new Point(25, 40);
            txtName.Name = "txtName";
            txtName.Size = new Size(320, 23);

            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(25, 75);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(122, 15);
            lblUnit.Text = "Единица измерения:";

            txtUnit.Location = new Point(25, 95);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(320, 23);

            lblMinOstatok.AutoSize = true;
            lblMinOstatok.Location = new Point(25, 130);
            lblMinOstatok.Name = "lblMinOstatok";
            lblMinOstatok.Size = new Size(141, 15);
            lblMinOstatok.Text = "Минимальный остаток:";

            txtMinOstatok.Location = new Point(25, 150);
            txtMinOstatok.Name = "txtMinOstatok";
            txtMinOstatok.Size = new Size(320, 23);

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(25, 185);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(116, 15);
            lblStatus.Text = "Статус материала:";

            clbStatus.FormattingEnabled = true;
            clbStatus.Location = new Point(25, 205);
            clbStatus.Name = "clbStatus";
            clbStatus.Size = new Size(320, 94);

            btnSave.Location = new Point(45, 315);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 30);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;

            btnCancel.Location = new Point(205, 315);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 30);
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;

            ClientSize = new Size(370, 365);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(clbStatus);
            Controls.Add(lblStatus);
            Controls.Add(txtMinOstatok);
            Controls.Add(lblMinOstatok);
            Controls.Add(txtUnit);
            Controls.Add(lblUnit);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "MaterialEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Материал";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblName;
        private TextBox txtName;
        private Label lblUnit;
        private TextBox txtUnit;
        private Label lblMinOstatok;
        private TextBox txtMinOstatok;
        private Label lblStatus;
        private CheckedListBox clbStatus;
        private Button btnSave;
        private Button btnCancel;
    }
}

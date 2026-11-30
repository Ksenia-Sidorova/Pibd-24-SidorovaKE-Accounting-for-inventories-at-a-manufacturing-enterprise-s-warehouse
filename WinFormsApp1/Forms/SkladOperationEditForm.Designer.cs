using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.Forms
{
    partial class SkladOperationEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMaterial = new Label();
            cmbMaterial = new ComboBox();
            lblType = new Label();
            cmbType = new ComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();

            lblMaterial.AutoSize = true;
            lblMaterial.Location = new Point(25, 20);
            lblMaterial.Name = "lblMaterial";
            lblMaterial.Size = new Size(65, 15);
            lblMaterial.Text = "Материал:";

            cmbMaterial.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaterial.Location = new Point(25, 40);
            cmbMaterial.Name = "cmbMaterial";
            cmbMaterial.Size = new Size(280, 23);

            lblType.AutoSize = true;
            lblType.Location = new Point(25, 75);
            lblType.Name = "lblType";
            lblType.Size = new Size(87, 15);
            lblType.Text = "Тип операции:";

            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(25, 95);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(280, 23);

            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(25, 130);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(75, 15);
            lblQuantity.Text = "Количество:";

            numQuantity.Location = new Point(25, 150);
            numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(280, 23);
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });

            btnSave.Location = new Point(35, 195);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 28);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;

            btnCancel.Location = new Point(185, 195);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 28);
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;

            ClientSize = new Size(330, 245);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(numQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(cmbType);
            Controls.Add(lblType);
            Controls.Add(cmbMaterial);
            Controls.Add(lblMaterial);
            Name = "SkladOperationEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Складская операция";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblMaterial;
        private ComboBox cmbMaterial;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btnSave;
        private Button btnCancel;
    }
}

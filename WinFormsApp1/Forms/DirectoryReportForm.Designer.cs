using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.Forms
{
    partial class DirectoryReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            chkMaterials = new CheckBox();
            chkProducts = new CheckBox();
            btnCreate = new Button();
            SuspendLayout();

            chkMaterials.AutoSize = true;
            chkMaterials.Location = new Point(30, 30);
            chkMaterials.Name = "chkMaterials";
            chkMaterials.Size = new Size(88, 19);
            chkMaterials.Text = "Материалы";

            chkProducts.AutoSize = true;
            chkProducts.Location = new Point(30, 65);
            chkProducts.Name = "chkProducts";
            chkProducts.Size = new Size(87, 19);
            chkProducts.Text = "Продукция";

            btnCreate.Location = new Point(165, 45);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(120, 30);
            btnCreate.Text = "Сформировать";
            btnCreate.Click += btnCreate_Click;

            ClientSize = new Size(320, 120);
            Controls.Add(btnCreate);
            Controls.Add(chkProducts);
            Controls.Add(chkMaterials);
            Name = "DirectoryReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        private CheckBox chkMaterials;
        private CheckBox chkProducts;
        private Button btnCreate;
    }
}

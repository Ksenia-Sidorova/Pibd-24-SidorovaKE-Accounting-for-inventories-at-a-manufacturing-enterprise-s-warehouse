using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1.Forms
{
    partial class NormaRashodovEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelProduct = new Label();
            comboBoxProduct = new ComboBox();
            groupBoxMaterials = new GroupBox();
            dataGridViewMaterials = new DataGridView();
            ColumnMaterial = new DataGridViewComboBoxColumn();
            ColumnQuantity = new DataGridViewTextBoxColumn();
            buttonSave = new Button();
            buttonCancel = new Button();
            groupBoxMaterials.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaterials).BeginInit();
            SuspendLayout();

            labelProduct.AutoSize = true;
            labelProduct.Location = new Point(20, 20);
            labelProduct.Name = "labelProduct";
            labelProduct.Size = new Size(71, 15);
            labelProduct.TabIndex = 0;
            labelProduct.Text = "Продукция:";

            comboBoxProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProduct.FormattingEnabled = true;
            comboBoxProduct.Location = new Point(105, 17);
            comboBoxProduct.Name = "comboBoxProduct";
            comboBoxProduct.Size = new Size(340, 23);
            comboBoxProduct.TabIndex = 1;

            groupBoxMaterials.Controls.Add(dataGridViewMaterials);
            groupBoxMaterials.Location = new Point(20, 55);
            groupBoxMaterials.Name = "groupBoxMaterials";
            groupBoxMaterials.Size = new Size(425, 250);
            groupBoxMaterials.TabIndex = 2;
            groupBoxMaterials.TabStop = false;
            groupBoxMaterials.Text = "Материалы на единицу продукции";

            dataGridViewMaterials.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMaterials.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMaterials.Columns.AddRange(new DataGridViewColumn[] { ColumnMaterial, ColumnQuantity });
            dataGridViewMaterials.Dock = DockStyle.Fill;
            dataGridViewMaterials.Location = new Point(3, 19);
            dataGridViewMaterials.Name = "dataGridViewMaterials";
            dataGridViewMaterials.Size = new Size(419, 228);
            dataGridViewMaterials.TabIndex = 0;

            ColumnMaterial.HeaderText = "Материал";
            ColumnMaterial.Name = "ColumnMaterial";

            ColumnQuantity.HeaderText = "Количество";
            ColumnQuantity.Name = "ColumnQuantity";

            buttonSave.Location = new Point(95, 320);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;



            buttonCancel.Location = new Point(265, 320);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 4;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;



            ClientSize = new Size(465, 370);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(groupBoxMaterials);
            Controls.Add(comboBoxProduct);
            Controls.Add(labelProduct);
            Name = "NormaRashodovEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление нормы расхода";
            groupBoxMaterials.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMaterials).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelProduct;
        private ComboBox comboBoxProduct;
        private GroupBox groupBoxMaterials;
        private DataGridView dataGridViewMaterials;
        private DataGridViewComboBoxColumn ColumnMaterial;
        private DataGridViewTextBoxColumn ColumnQuantity;
        private Button buttonSave;
        private Button buttonCancel;
    }
}

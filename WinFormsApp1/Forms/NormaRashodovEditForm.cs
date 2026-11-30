using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Entities;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class NormaRashodovEditForm : Form
    {
        private readonly INormaRashodovRepository _normaRepository;

        public NormaRashodovEditForm(
            INormaRashodovRepository normaRepository,
            IProductRepository productRepository,
            IMaterialRepository materialRepository)
        {
            InitializeComponent();
            _normaRepository = normaRepository ?? throw new ArgumentNullException(nameof(normaRepository));

            if (productRepository == null) throw new ArgumentNullException(nameof(productRepository));
            if (materialRepository == null) throw new ArgumentNullException(nameof(materialRepository));

            comboBoxProduct.DataSource = productRepository.GetAll().ToList();
            comboBoxProduct.DisplayMember = "Name";
            comboBoxProduct.ValueMember = "ID";

            ColumnMaterial.DataSource = materialRepository.GetAll().ToList();
            ColumnMaterial.DisplayMember = "Name";
            ColumnMaterial.ValueMember = "ID";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                var items = CreateListFromDataGrid();
                if (comboBoxProduct.SelectedIndex < 0 || items.Count == 0)
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                foreach (var item in items) //сохранение
                {
                    _normaRepository.Add(item);
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();

        private List<NormaRashodov> CreateListFromDataGrid()
        {
            var list = new List<NormaRashodov>();
            int productId = comboBoxProduct.SelectedValue != null ? Convert.ToInt32(comboBoxProduct.SelectedValue) : 0;

            foreach (DataGridViewRow row in dataGridViewMaterials.Rows) //для ввода неск мат на 1 изд.
            {
                if (row.Cells["ColumnMaterial"].Value == null || row.Cells["ColumnQuantity"].Value == null)
                {
                    continue;
                }

                int materialId = Convert.ToInt32(row.Cells["ColumnMaterial"].Value);
                decimal quantity = Convert.ToDecimal(row.Cells["ColumnQuantity"].Value);
                list.Add(NormaRashodov.CreateOperation(productId, materialId, quantity));
            }

            return list;
        }
    }
}

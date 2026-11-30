using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Entities;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class ZaavkaEditForm : Form
    {
        private readonly IZaavkaNaZakupkyRepository _repository;

        public ZaavkaEditForm(
            IZaavkaNaZakupkyRepository repository,
            IMaterialRepository materialRepository)
        {
            InitializeComponent();
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            if (materialRepository == null) throw new ArgumentNullException(nameof(materialRepository));

            cmbMaterial.DataSource = materialRepository.GetAll().ToList();
            cmbMaterial.DisplayMember = "Name";
            cmbMaterial.ValueMember = "ID";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMaterial.SelectedIndex < 0)
                    throw new Exception("Имеются незаполненные поля");

                int materialId = Convert.ToInt32(cmbMaterial.SelectedValue);
                int quantity = Convert.ToInt32(numQuantity.Value);

                _repository.Add(ZaavkaNaZakupky.CreateOperation(0, materialId, quantity));
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}

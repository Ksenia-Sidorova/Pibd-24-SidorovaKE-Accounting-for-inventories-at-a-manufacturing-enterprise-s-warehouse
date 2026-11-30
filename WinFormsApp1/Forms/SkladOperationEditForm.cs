using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Entities;
using WinFormsApp1.Entities.Enums;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class SkladOperationEditForm : Form
    {
        private readonly ISkladOperationRepository _operationRepository;

        public SkladOperationEditForm(
            ISkladOperationRepository operationRepository,
            IMaterialRepository materialRepository)
        {
            InitializeComponent();
            _operationRepository = operationRepository ?? throw new ArgumentNullException(nameof(operationRepository));
            if (materialRepository == null) throw new ArgumentNullException(nameof(materialRepository));

            cmbMaterial.DataSource = materialRepository.GetAll().ToList();
            cmbMaterial.DisplayMember = "Name";
            cmbMaterial.ValueMember = "ID";

            cmbType.DataSource = Enum.GetValues(typeof(OperationType)); //перечесление обычное
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMaterial.SelectedIndex < 0 || cmbType.SelectedIndex < 0)
                    throw new Exception("Имеются незаполненные поля");

                int materialId = Convert.ToInt32(cmbMaterial.SelectedValue);
                OperationType type = (OperationType)cmbType.SelectedItem;
                int quantity = Convert.ToInt32(numQuantity.Value);

                _operationRepository.Add(SkladOperation.CreateOperation(0, materialId, type, quantity));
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

using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Reports;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class OperationExcelReportForm : Form
    {
        private readonly ILifetimeScope _scope;

        public OperationExcelReportForm(ILifetimeScope scope, IMaterialRepository materialRepository)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
            if (materialRepository == null) throw new ArgumentNullException(nameof(materialRepository));

            cmbMaterial.DataSource = materialRepository.GetAll().ToList();
            cmbMaterial.DisplayMember = "Name";
            cmbMaterial.ValueMember = "ID";
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Excel Files | *.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = sfd.FileName;
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFilePath.Text))
                    throw new Exception("Отсутствует имя файла для отчета");

                if (cmbMaterial.SelectedIndex < 0)
                    throw new Exception("Не выбран материал");

                if (dtpEnd.Value.Date < dtpStart.Value.Date)
                    throw new Exception("Дата начала должна быть не позже даты окончания");

                int materialId = Convert.ToInt32(cmbMaterial.SelectedValue);

                if (_scope.Resolve<TableReport>().CreateTable(txtFilePath.Text, materialId, dtpStart.Value, dtpEnd.Value)) //класс отчета получается через внедренный контейнер_scope
                {
                    MessageBox.Show("Документ сформирован", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Возникли ошибки при формировании документа. Подробности в логах", "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

using System;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Reports;

namespace WinFormsApp1.Forms
{
    public partial class DirectoryReportForm : Form
    {
        private readonly ILifetimeScope _scope;

        public DirectoryReportForm(ILifetimeScope scope)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!chkMaterials.Checked && !chkProducts.Checked)
                    throw new Exception("Не выбран ни один справочник для выгрузки");

                using var sfd = new SaveFileDialog
                {
                    Filter = "Docx Files | *.docx"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    throw new Exception("Не выбран файл для отчета");

                if (_scope.Resolve<DocReport>().CreateDoc(sfd.FileName, chkMaterials.Checked, chkProducts.Checked))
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

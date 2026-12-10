using System;
using System.IO;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Reports;

namespace WinFormsApp1.Forms
{
    public partial class OperationPdfReportForm : Form
    {
        private string _fileName = string.Empty;
        private readonly ILifetimeScope _scope;

        public OperationPdfReportForm(ILifetimeScope scope)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Pdf Files | *.pdf"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _fileName = sfd.FileName;
                lblFileName.Text = Path.GetFileName(_fileName);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_fileName))
                    throw new Exception("Отсутствует имя файла для отчета");

                if (_scope.Resolve<ChartReport>().CreateChart(_fileName, dtpDate.Value))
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

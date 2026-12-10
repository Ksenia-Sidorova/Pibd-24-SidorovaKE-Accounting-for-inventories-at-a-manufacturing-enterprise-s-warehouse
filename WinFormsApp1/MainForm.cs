using System;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Forms;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        private readonly ILifetimeScope _scope;

        public MainForm(ILifetimeScope scope)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        }

        private void MaterialsMenu_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<MaterialForm>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductiaMenu_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<ProductForm>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SkladskiiOperacii_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<SkladOperationForm>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ZaavkiMenu_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<ZaavkaForm>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NormaRashodovMenu_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<NormaRashodovForm>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scope.Resolve<DirectoryReportForm>().ShowDialog();
        }

        private void ExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scope.Resolve<OperationExcelReportForm>().ShowDialog();
        }

        private void PDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scope.Resolve<OperationPdfReportForm>().ShowDialog();
        }
    }
}

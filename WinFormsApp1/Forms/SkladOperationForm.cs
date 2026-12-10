using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class SkladOperationForm : Form
    {
        private readonly ILifetimeScope _scope;
        private readonly ISkladOperationRepository _operationRepository;

        public SkladOperationForm(ILifetimeScope scope, ISkladOperationRepository operationRepository)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
            _operationRepository = operationRepository ?? throw new ArgumentNullException(nameof(operationRepository));
        }

        private void SkladOperationForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            GridOperations.DataSource = null;
            GridOperations.DataSource = _operationRepository.GetAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<SkladOperationEditForm>().ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

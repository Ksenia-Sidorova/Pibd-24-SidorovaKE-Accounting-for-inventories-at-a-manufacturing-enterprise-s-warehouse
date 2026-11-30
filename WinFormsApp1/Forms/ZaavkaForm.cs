using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class ZaavkaForm : Form
    {
        private readonly ILifetimeScope _scope;
        private readonly IZaavkaNaZakupkyRepository _repository;

        public ZaavkaForm(ILifetimeScope scope, IZaavkaNaZakupkyRepository repository)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        private void ZaavkaForm_Load(object sender, EventArgs e)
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
            GridRequests.DataSource = null;
            GridRequests.DataSource = _repository.GetAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<ZaavkaEditForm>().ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

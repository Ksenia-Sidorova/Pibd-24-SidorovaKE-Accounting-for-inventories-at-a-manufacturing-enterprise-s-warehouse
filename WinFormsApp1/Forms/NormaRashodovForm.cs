using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class NormaRashodovForm : Form
    {
        private readonly ILifetimeScope _scope;
        private readonly INormaRashodovRepository _repository;

        public NormaRashodovForm(ILifetimeScope scope, INormaRashodovRepository repository)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        private void NormaRashodovForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = null;
            dataGridViewData.DataSource = _repository.GetAll()
                .Select(nr => new
                {
                    Продукция = nr.Product?.Name,
                    Материал = nr.Material?.Name,
                    Количество = nr.QuantityNaEdinicy
                })
                .ToList();
        }


        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<NormaRashodovEditForm>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

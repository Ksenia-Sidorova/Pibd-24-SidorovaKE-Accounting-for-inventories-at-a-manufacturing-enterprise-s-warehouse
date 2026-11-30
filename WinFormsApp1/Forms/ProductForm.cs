using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class ProductForm : Form
    {
        private readonly ILifetimeScope _scope;
        private readonly IProductRepository _productRepository;

        public ProductForm(ILifetimeScope scope, IProductRepository productRepository)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        private void ProductForm_Load(object sender, EventArgs e)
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
            GridProducts.DataSource = null;
            GridProducts.DataSource = _productRepository.GetAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<ProductEditForm>().ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (GridProducts.CurrentRow == null)
            {
                MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int id = Convert.ToInt32(GridProducts.CurrentRow.Cells["ID"].Value);
                var form = _scope.Resolve<ProductEditForm>();
                form.Id = id;
                form.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при изменении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (GridProducts.CurrentRow == null)
            {
                MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(GridProducts.CurrentRow.Cells["ID"].Value);
                _productRepository.Delete(id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при удалении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

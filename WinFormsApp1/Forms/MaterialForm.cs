using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class MaterialForm : Form
    {
        private readonly ILifetimeScope _scope;
        private readonly IMaterialRepository _materialRepository;

        // Внедрение контейнера и репозитория через конструктор
        public MaterialForm(ILifetimeScope scope, IMaterialRepository materialRepository)
        {
            InitializeComponent();
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
            _materialRepository = materialRepository ?? throw new ArgumentNullException(nameof(materialRepository));
        }

        private void MaterialForm_Load(object sender, EventArgs e)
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

        // Обновление таблицы данных из репозитория
        private void LoadData()
        {
            GridMaterials.DataSource = null;
            GridMaterials.DataSource = _materialRepository.GetAll().ToList();
        }

        // Открытие формы добавления через IoC-контейнер
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _scope.Resolve<MaterialEditForm>().ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Открытие формы редактирования с передачей ID выбранной записи
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (GridMaterials.SelectedRows.Count < 1)
            {
                MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int id = Convert.ToInt32(GridMaterials.SelectedRows[0].Cells["ID"].Value);
                var form = _scope.Resolve<MaterialEditForm>();
                form.Id = id;
                form.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при изменении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Удаление выбранной записи с подтверждением
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (GridMaterials.SelectedRows.Count < 1)
            {
                MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(GridMaterials.SelectedRows[0].Cells["ID"].Value);
                _materialRepository.Delete(id);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при удалении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

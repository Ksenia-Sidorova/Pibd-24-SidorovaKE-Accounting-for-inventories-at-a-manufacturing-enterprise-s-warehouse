using System;
using System.IO;
using System.Windows.Forms;
using WinFormsApp1.Entities;
using WinFormsApp1.Entities.Enums;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class MaterialEditForm : Form
    {
        private readonly IMaterialRepository _materialRepository;
        private int? _materialId;

        public int Id
        {
            set
            {
                try
                {
                    var material = _materialRepository.GetById(value);
                    if (material == null)
                        throw new InvalidDataException(nameof(material));

                    txtName.Text = material.Name;
                    txtUnit.Text = material.Unit;
                    txtMinOstatok.Text = material.MinOstatok.ToString();

                    foreach (MaterialStatus elem in Enum.GetValues(typeof(MaterialStatus)))
                    {
                        if ((elem & material.Status) != 0)
                            clbStatus.SetItemChecked(clbStatus.Items.IndexOf(elem), true);
                    }

                    _materialId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public MaterialEditForm(IMaterialRepository materialRepository)
        {
            InitializeComponent();
            _materialRepository = materialRepository ?? throw new ArgumentNullException(nameof(materialRepository));

            // Загружаем все значения флагового перечисления в CheckedListBox
            foreach (var elem in Enum.GetValues(typeof(MaterialStatus)))
            {
                clbStatus.Items.Add(elem);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtUnit.Text) ||
                    string.IsNullOrWhiteSpace(txtMinOstatok.Text) ||
                    clbStatus.CheckedItems.Count == 0)
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (!decimal.TryParse(txtMinOstatok.Text, out decimal minStock))
                    throw new Exception("Некорректное значение минимального остатка");

                // Собираем выбранные галочки через побитовое ИЛИ (|=)
                MaterialStatus status = MaterialStatus.None;
                foreach (var elem in clbStatus.CheckedItems)
                {
                    status |= (MaterialStatus)elem;
                }

                var material = Material.CreateEntity(_materialId ?? 0, txtName.Text, txtUnit.Text, 0, minStock, status);

                if (_materialId.HasValue)
                    _materialRepository.Update(material);
                else
                    _materialRepository.Add(material);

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

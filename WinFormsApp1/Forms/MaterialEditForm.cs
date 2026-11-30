using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp1.Entities;
using WinFormsApp1.Entities.Enums;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class MaterialEditForm : Form
    {
        private readonly IMaterialRepository _materialRepository;
        private int? _materialId;

        // Свойство для передачи ID записи при редактировании (как в методичке)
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
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtUnit.Text) ||
                    string.IsNullOrWhiteSpace(txtMinOstatok.Text))
                {
                    throw new Exception("Имеются незаполненные поля");
                }

                if (!decimal.TryParse(txtMinOstatok.Text, out decimal minStock))
                    throw new Exception("Некорректное значение минимального остатка");

                var material = Material.CreateEntity(
                    _materialId ?? 0,
                    txtName.Text,
                    txtUnit.Text,
                    0,
                    minStock,
                    MaterialStatus.InStock);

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
    }
}

using System;
using System.IO;
using System.Windows.Forms;
using WinFormsApp1.Entities;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Forms
{
    public partial class ProductEditForm : Form
    {
        private readonly IProductRepository _productRepository;
        private int? _productId;

        // Свойство для передачи ID записи при редактировании (как в методичке)
        public int Id
        {
            set
            {
                try
                {
                    var product = _productRepository.GetById(value);
                    if (product == null)
                        throw new InvalidDataException(nameof(product));

                    txtNameBox.Text = product.Name;
                    txtUnitBox.Text = product.Unit;
                    _productId = value;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public ProductEditForm(IProductRepository productRepository)
        {
            InitializeComponent();
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNameBox.Text) || string.IsNullOrWhiteSpace(txtUnitBox.Text))
                    throw new Exception("Имеются незаполненные поля");

                var product = Product.CreateEntity(_productId ?? 0, txtNameBox.Text, txtUnitBox.Text);

                if (_productId.HasValue)
                    _productRepository.Update(product);
                else
                    _productRepository.Add(product);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

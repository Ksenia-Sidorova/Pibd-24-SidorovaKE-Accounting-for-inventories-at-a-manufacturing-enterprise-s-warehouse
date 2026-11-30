using System;

namespace WinFormsApp1.Entities
{
    public class NormaRashodov
    {
        public int ProductId { get; private set; }
        public int MaterialId { get; private set; }
        public decimal QuantityNaEdinicy { get; private set; }

        private NormaRashodov() { }

        // Статический метод для создания записи связи многие-ко-многим
        public static NormaRashodov CreateOperation(int productId, int materialId, decimal quantityNaEdinicy)
        {
            if (quantityNaEdinicy <= 0)
                throw new ArgumentException("Количество материала на единицу продукции должно быть положительным", nameof(quantityNaEdinicy));

            return new NormaRashodov
            {
                ProductId = productId,
                MaterialId = materialId,
                QuantityNaEdinicy = quantityNaEdinicy
            };
        }
    }
}

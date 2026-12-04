using System;

namespace WinFormsApp1.Entities
{
    public class NormaRashodov
    {
        public int ProductId { get; internal set; }
        public Product Product { get; internal set; } = null!;

        public int MaterialId { get; internal set; }
        public Material Material { get; internal set; } = null!;

        public decimal QuantityNaEdinicy { get; internal set; }

        protected NormaRashodov() { }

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

using System;
using System.ComponentModel.DataAnnotations;

namespace WinFormsApp1.Entities
{
    public class ZaavkaNaZakupky
    {
        [Key]
        public int Id { get; internal set; }

        public int MaterialId { get; internal set; }
        public Material Material { get; internal set; } = null!;

        public int Quantity { get; internal set; }
        public DateTime DataSozdania { get; internal set; }
        public bool Zaverheno { get; internal set; }

        protected ZaavkaNaZakupky() { }

        public static ZaavkaNaZakupky CreateOperation(int id, int materialId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть положительным", nameof(quantity));

            return new ZaavkaNaZakupky
            {
                Id = id,
                MaterialId = materialId,
                Quantity = quantity,
                DataSozdania = DateTime.Now,
                Zaverheno = false
            };
        }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using WinFormsApp1.Entities.Enums;

namespace WinFormsApp1.Entities
{
    public class SkladOperation
    {
        [Key]
        public int Id { get; internal set; }

        public int MaterialId { get; internal set; }
        public Material Material { get; internal set; } = null!;

        public OperationType Type { get; internal set; }
        public int Quantity { get; internal set; }
        public DateTime Date { get; internal set; }

        protected SkladOperation() { }

        public static SkladOperation CreateOperation(int id, int materialId, OperationType type, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть положительным", nameof(quantity));

            return new SkladOperation
            {
                Id = id,
                MaterialId = materialId,
                Type = type,
                Quantity = quantity,
                Date = DateTime.Now
            };
        }
    }
}

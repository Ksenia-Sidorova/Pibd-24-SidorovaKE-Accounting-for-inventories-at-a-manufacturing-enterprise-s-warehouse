using System;
using WinFormsApp1.Entities.Enums;

namespace WinFormsApp1.Entities
{
    public class SkladOperation
    {
        public int Id { get; private set; }
        public int MaterialId { get; private set; }
        public OperationType Type { get; private set; }
        public int Quantity { get; private set; }
        public DateTime Date { get; private set; }

        private SkladOperation() { }

        // Статический метод для создания операции с автоматической датой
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

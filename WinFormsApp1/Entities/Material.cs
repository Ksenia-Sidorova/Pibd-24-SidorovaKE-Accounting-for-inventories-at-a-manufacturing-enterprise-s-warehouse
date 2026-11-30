using System;
using WinFormsApp1.Entities.Enums;

namespace WinFormsApp1.Entities
{
    public class Material
    {
        // 1. Приватные сеттеры
        public int ID { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Unit { get; private set; } = string.Empty;
        public decimal SkladQuantity { get; private set; }
        public decimal MinOstatok { get; private set; }
        public MaterialStatus Status { get; private set; }

        // Пустой конструктор
        private Material() { }

        // Статический метод для создания сущности с защитой от null (по методичке)
        public static Material CreateEntity(int id, string name, string unit, decimal skladQuantity, decimal minOstatok, MaterialStatus status)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название материала не может быть пустым", nameof(name));

            if (string.IsNullOrWhiteSpace(unit))
                throw new ArgumentException("Единица измерения не может быть пустой", nameof(unit));

            if (minOstatok < 0)
                throw new ArgumentException("Минимальный остаток не может быть отрицательным", nameof(minOstatok));

            return new Material
            {
                ID = id,
                Name = name,
                Unit = unit,
                SkladQuantity = skladQuantity,
                MinOstatok = minOstatok,
                Status = status
            };
        }

        // Методы для изменения остатков (для операций)
        public void AddStock(decimal quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Количество должно быть больше нуля");
            SkladQuantity += quantity;
        }

        public void WriteOffStock(decimal quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Количество должно быть больше нуля");
            if (quantity > SkladQuantity) throw new InvalidOperationException("Недостаточно материала на складе");
            SkladQuantity -= quantity;
        }
    }
}

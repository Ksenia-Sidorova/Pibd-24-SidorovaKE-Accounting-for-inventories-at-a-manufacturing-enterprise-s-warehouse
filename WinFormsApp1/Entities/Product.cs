using System;

namespace WinFormsApp1.Entities
{
    public class Product
    {
        public int ID { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Unit { get; private set; } = string.Empty;

        private Product() { }

        // Статический метод для создания сущности с защитой от null (по методичке)
        public static Product CreateEntity(int id, string name, string unit)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название продукции не может быть пустым", nameof(name));

            if (string.IsNullOrWhiteSpace(unit))
                throw new ArgumentException("Единица измерения не может быть пустой", nameof(unit));

            return new Product
            {
                ID = id,
                Name = name,
                Unit = unit
            };
        }
    }
}

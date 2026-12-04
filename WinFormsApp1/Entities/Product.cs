using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WinFormsApp1.Entities
{
    public class Product
    {
        [Key]
        public int ID { get; internal set; }

        [Required]
        public string Name { get; internal set; } = string.Empty;

        [Required]
        public string Unit { get; internal set; } = string.Empty;

        public ICollection<NormaRashodov> NormyRashodov { get; internal set; } = new List<NormaRashodov>();

        protected Product() { }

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

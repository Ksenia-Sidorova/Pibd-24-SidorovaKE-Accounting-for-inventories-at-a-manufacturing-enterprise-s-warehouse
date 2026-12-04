using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WinFormsApp1.Entities.Enums;

namespace WinFormsApp1.Entities
{
    public class Material
    {
        [Key]
        public int ID { get; internal set; }

        [Required]
        public string Name { get; internal set; } = string.Empty;

        [Required]
        public string Unit { get; internal set; } = string.Empty;

        public decimal SkladQuantity { get; internal set; }
        public decimal MinOstatok { get; internal set; }
        public MaterialStatus Status { get; internal set; }

        public ICollection<NormaRashodov> NormyRashodov { get; internal set; } = new List<NormaRashodov>();

        protected Material() { }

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
    }
}

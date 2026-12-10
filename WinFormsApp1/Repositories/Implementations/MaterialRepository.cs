using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<MaterialRepository> _logger; //внедряем ILogger

        public MaterialRepository(DataContext context, ILogger<MaterialRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Add(Material material)
        {
            _logger.LogInformation("Добавление материала: {Name}", material.Name);
            try
            {
                _context.Materials.Add(material);
                _context.SaveChanges();
                _logger.LogInformation("Материал успешно добавлен с ID={Id}", material.ID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении материала"); //записывается сообщение при ошибке
                throw;
            }
        }

        public void Update(Material material)
        {
            _logger.LogInformation("Обновление материала с ID={Id}", material.ID);
            try
            {
                var existing = _context.Materials.FirstOrDefault(m => m.ID == material.ID);
                if (existing == null)
                    throw new InvalidOperationException($"Материал с ID={material.ID} не найден");

                existing.Name = material.Name;
                existing.Unit = material.Unit;
                existing.SkladQuantity = material.SkladQuantity;
                existing.MinOstatok = material.MinOstatok;
                existing.Status = material.Status;

                _context.SaveChanges();
                _logger.LogInformation("Материал с ID={Id} успешно обновлён", material.ID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении материала с ID={Id}", material.ID);
                throw;
            }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление материала с ID={Id}", id);
            try
            {
                var material = _context.Materials.FirstOrDefault(m => m.ID == id);
                if (material != null)
                {
                    _context.Materials.Remove(material);
                    _context.SaveChanges();
                    _logger.LogInformation("Материал с ID={Id} успешно удалён", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении материала с ID={Id}", id);
                throw;
            }
        }

        public IEnumerable<Material> GetAll()
        {
            _logger.LogInformation("Получение списка всех материалов");
            try
            {
                return _context.Materials.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении списка материалов");
                throw;
            }
        }

        public Material GetById(int id)
        {
            _logger.LogInformation("Получение материала с ID={Id}", id);
            try
            {
                return _context.Materials.AsNoTracking().FirstOrDefault(m => m.ID == id)!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении материала с ID={Id}", id);
                throw;
            }
        }
    }
}

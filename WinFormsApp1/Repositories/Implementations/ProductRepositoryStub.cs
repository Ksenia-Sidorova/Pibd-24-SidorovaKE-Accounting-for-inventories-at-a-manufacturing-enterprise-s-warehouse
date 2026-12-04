using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(DataContext context, ILogger<ProductRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Add(Product product)
        {
            _logger.LogInformation("Добавление продукции: {Name}", product.Name);
            try
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                _logger.LogInformation("Продукция успешно добавлена с ID={Id}", product.ID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении продукции");
                throw;
            }
        }

        public void Update(Product product)
        {
            _logger.LogInformation("Обновление продукции с ID={Id}", product.ID);
            try
            {
                var existing = _context.Products.FirstOrDefault(p => p.ID == product.ID);
                if (existing == null)
                    throw new InvalidOperationException($"Продукция с ID={product.ID} не найдена");

                existing.Name = product.Name;
                existing.Unit = product.Unit;

                _context.SaveChanges();
                _logger.LogInformation("Продукция с ID={Id} успешно обновлена", product.ID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении продукции с ID={Id}", product.ID);
                throw;
            }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление продукции с ID={Id}", id);
            try
            {
                var product = _context.Products.FirstOrDefault(p => p.ID == id);
                if (product != null)
                {
                    _context.Products.Remove(product);
                    _context.SaveChanges();
                    _logger.LogInformation("Продукция с ID={Id} успешно удалена", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении продукции с ID={Id}", id);
                throw;
            }
        }

        public IEnumerable<Product> GetAll()
        {
            _logger.LogInformation("Получение списка всей продукции");
            try
            {
                return _context.Products.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении списка продукции");
                throw;
            }
        }

        public Product GetById(int id)
        {
            _logger.LogInformation("Получение продукции с ID={Id}", id);
            try
            {
                return _context.Products.AsNoTracking().FirstOrDefault(p => p.ID == id)!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении продукции с ID={Id}", id);
                throw;
            }
        }
    }
}

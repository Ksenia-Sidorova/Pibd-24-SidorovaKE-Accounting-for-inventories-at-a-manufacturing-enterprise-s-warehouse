using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class ZaavkaNaZakupkyRepository : IZaavkaNaZakupkyRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<ZaavkaNaZakupkyRepository> _logger;

        public ZaavkaNaZakupkyRepository(DataContext context, ILogger<ZaavkaNaZakupkyRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Add(ZaavkaNaZakupky request)
        {
            _logger.LogInformation("Добавление заявки на закупку материала ID={MaterialId}, количество={Qty}", request.MaterialId, request.Quantity);
            try
            {
                request.DataSozdania = DateTime.UtcNow;
                _context.ZaavkiNaZakupky.Add(request);
                _context.SaveChanges();
                _logger.LogInformation("Заявка на закупку успешно сохранена с ID={Id}", request.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении заявки на закупку");
                throw;
            }
        }

        public IEnumerable<ZaavkaNaZakupky> GetAll()
        {
            _logger.LogInformation("Получение списка всех заявок на закупку");
            try
            {
                return _context.ZaavkiNaZakupky.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении заявок на закупку");
                throw;
            }
        }
    }
}

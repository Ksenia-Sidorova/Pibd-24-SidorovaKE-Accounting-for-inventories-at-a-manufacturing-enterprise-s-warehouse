using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class NormaRashodovRepository : INormaRashodovRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<NormaRashodovRepository> _logger;

        public NormaRashodovRepository(DataContext context, ILogger<NormaRashodovRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Add(NormaRashodov item)
        {
            _logger.LogInformation("Добавление нормы расхода (транзакция): ProductId={ProductId}, MaterialId={MaterialId}", item.ProductId, item.MaterialId);
            using var transaction = _context.Database.BeginTransaction();//открываю транзакцию
            try //добавл.запись в контекст в блоке тру
            {
                _context.NormyRashodov.Add(item);
                _context.SaveChanges();
                transaction.Commit();
                _logger.LogInformation("Транзакция успешно зафиксирована: норма расхода сохранена");
            }
            catch (Exception ex) //если при сохранении ошибка(отмена операции)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Ошибка при добавлении нормы расхода, транзакция отменена");
                throw;
            }
        }

        public IEnumerable<NormaRashodov> GetAll()
        {
            _logger.LogInformation("Получение всех норм расхода");
            try
            {
                return _context.NormyRashodov
                    .Include(nr => nr.Product)
                    .Include(nr => nr.Material)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении норм расхода");
                throw;
            }
        }


        public IEnumerable<NormaRashodov> GetByProductId(int productId)
        {
            _logger.LogInformation("Получение норм расхода для продукции ID={ProductId}", productId);
            try
            {
                return _context.NormyRashodov.AsNoTracking().Where(nr => nr.ProductId == productId).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении норм расхода для продукции ID={ProductId}", productId);
                throw;
            }
        }
    }
}

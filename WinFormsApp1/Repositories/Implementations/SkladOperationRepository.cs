using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    public class SkladOperationRepository : ISkladOperationRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<SkladOperationRepository> _logger;

        public SkladOperationRepository(DataContext context, ILogger<SkladOperationRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Add(SkladOperation operation)
        {
            _logger.LogInformation("Добавление складской операции по материалу ID={MaterialId}, количество={Qty}", operation.MaterialId, operation.Quantity);
            try
            {
                // PostgreSQL требует DateTime в UTC для типа timestamp with time zone
                operation.Date = DateTime.UtcNow;
                _context.SkladOperations.Add(operation);
                _context.SaveChanges();
                _logger.LogInformation("Складская операция успешно сохранена с ID={Id}", operation.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении складской операции");
                throw;
            }
        }

        public IEnumerable<SkladOperation> GetAll()
        {
            _logger.LogInformation("Получение списка всех складских операций");
            try
            {
                return _context.SkladOperations.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при чтении складских операций");
                throw;
            }
        }
    }
}

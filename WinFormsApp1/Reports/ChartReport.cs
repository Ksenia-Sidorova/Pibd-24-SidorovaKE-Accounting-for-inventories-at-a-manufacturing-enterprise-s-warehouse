using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Reports
{
    public class ChartReport
    {
        private readonly ISkladOperationRepository _operationRepository;
        private readonly IMaterialRepository _materialRepository;
        private readonly ILogger<ChartReport> _logger;

        public ChartReport(
            ISkladOperationRepository operationRepository,
            IMaterialRepository materialRepository,
            ILogger<ChartReport> logger)
        {
            _operationRepository = operationRepository ?? throw new ArgumentNullException(nameof(operationRepository));
            _materialRepository = materialRepository ?? throw new ArgumentNullException(nameof(materialRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateChart(string filePath, DateTime dateTime)
        {
            _logger.LogInformation("Формирование отчета PDF ({FilePath}) на дату {Date}", filePath, dateTime.Date);
            try
            {
                new PdfBuilder(filePath)
                    .AddHeader($"Складские операции на {dateTime:dd.MM.yyyy}")
                    .AddPieChart("Распределение количества по материалам", GetData(dateTime))
                    .Build();

                _logger.LogInformation("Отчет PDF успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании документа PDF");
                return false;
            }
        }

        private List<(string Caption, double Value)> GetData(DateTime dateTime)
        {
            var materials = _materialRepository.GetAll().ToDictionary(m => m.ID, m => m.Name);

            return _operationRepository
                .GetAll()
                .Where(x => x.Date.ToLocalTime().Date == dateTime.Date)
                .GroupBy(x => x.MaterialId, (key, group) => new
                {
                    MaterialId = key,
                    TotalQuantity = group.Sum(x => x.Quantity)
                })
                .Select(x => (
                    Caption: materials.TryGetValue(x.MaterialId, out var name) ? name : $"Материал #{x.MaterialId}",
                    Value: (double)x.TotalQuantity
                ))
                .ToList();
        }
    }
}

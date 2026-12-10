using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities.Enums;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Reports
{
    public class TableReport
    {
        private readonly ISkladOperationRepository _operationRepository;
        private readonly IZaavkaNaZakupkyRepository _zaavkaRepository;
        private readonly ILogger<TableReport> _logger;

        private static readonly string[] HeaderRow = ["Тип записи", "Дата", "Складская операция", "Заявка на закупку"];

        public TableReport(
            ISkladOperationRepository operationRepository,
            IZaavkaNaZakupkyRepository zaavkaRepository,
            ILogger<TableReport> logger)
        {
            _operationRepository = operationRepository ?? throw new ArgumentNullException(nameof(operationRepository));
            _zaavkaRepository = zaavkaRepository ?? throw new ArgumentNullException(nameof(zaavkaRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateTable(string filePath, int materialId, DateTime startDate, DateTime endDate)
        {
            _logger.LogInformation("Формирование отчета Excel ({FilePath}). MaterialId={MaterialId}, Период: {Start} - {End}",
                filePath, materialId, startDate.Date, endDate.Date);
            try
            {
                new ExcelBuilder(filePath)
                    .AddHeader("Сводка движения и заявок по материалу", 0, 4)
                    .AddParagraph($"Период: с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                    .AddTable([15, 15, 15, 15], GetData(materialId, startDate.Date, endDate.Date.AddDays(1).AddTicks(-1)))
                    .Build();

                _logger.LogInformation("Отчет Excel успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании документа Excel");
                return false;
            }
        }

        private List<string[]> GetData(int materialId, DateTime startDate, DateTime endDate)
        {
            var data = _operationRepository
                .GetAll()
                .Where(x => x.MaterialId == materialId && x.Date.ToLocalTime() >= startDate && x.Date.ToLocalTime() <= endDate)
                .Select(x => new
                {
                    Source = $"Операция ({x.Type})",
                    Date = x.Date.ToLocalTime(),
                    OpQty = (int?)x.Quantity,
                    ReqQty = (int?)null
                })
                .Union(
                    _zaavkaRepository
                        .GetAll()
                        .Where(x => x.MaterialId == materialId && x.DataSozdania.ToLocalTime() >= startDate && x.DataSozdania.ToLocalTime() <= endDate)
                        .Select(x => new
                        {
                            Source = "Заявка на закупку",
                            Date = x.DataSozdania.ToLocalTime(),
                            OpQty = (int?)null,
                            ReqQty = (int?)x.Quantity
                        }))
                .OrderBy(x => x.Date)
                .ToList();

            return new List<string[]> { HeaderRow }
                .Union(
                    data.Select(x => new string[]
                    {
                        x.Source,
                        x.Date.ToString("dd.MM.yyyy HH:mm"),
                        x.OpQty?.ToString() ?? string.Empty,
                        x.ReqQty?.ToString() ?? string.Empty
                    }))
                .Union(
                    new List<string[]>
                    {
                        new string[]
                        {
                            "Итого",
                            "",
                            data.Sum(x => x.OpQty ?? 0).ToString(),
                            data.Sum(x => x.ReqQty ?? 0).ToString()
                        }
                    })
                .ToList();
        }
    }
}

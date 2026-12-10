using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Reports
{
    public class DocReport
    {
        private readonly IMaterialRepository _materialRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<DocReport> _logger;

        public DocReport(
            IMaterialRepository materialRepository,
            IProductRepository productRepository,
            ILogger<DocReport> logger)
        {
            _materialRepository = materialRepository ?? throw new ArgumentNullException(nameof(materialRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateDoc(string filePath, bool includeMaterials, bool includeProducts)
        {
            _logger.LogInformation("Формирование отчета Word ({FilePath}). Параметры: Материалы={IncludeMaterials}, Продукция={IncludeProducts}",
                filePath, includeMaterials, includeProducts);
            try
            {
                var builder = new WordBuilder(filePath)
                    .AddHeader("Документ со справочниками");

                if (includeMaterials)
                {
                    builder.AddParagraph("Материалы", isBold: true)
                           .AddTable([2500, 1500, 1500, 1500, 2000], GetMaterials());
                }

                if (includeProducts)
                {
                    builder.AddParagraph("Продукция", isBold: true)
                           .AddTable([4500, 4500], GetProducts());
                }

                builder.Build();
                _logger.LogInformation("Отчет Word успешно сформирован: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании документа Word");
                return false;
            }
        }

        private List<string[]> GetMaterials()
        {
            return [
                ["Название", "Ед. изм.", "Остаток", "Мин. остаток", "Статус"],
                .. _materialRepository
                    .GetAll()
                    .Select(x => new string[]
                    {
                        x.Name,
                        x.Unit,
                        x.SkladQuantity.ToString(),
                        x.MinOstatok.ToString(),
                        x.Status.ToString()
                    })
            ];
        }

        private List<string[]> GetProducts()
        {
            return [
                ["Название продукции", "Единица измерения"],
                .. _productRepository
                    .GetAll()
                    .Select(x => new string[]
                    {
                        x.Name,
                        x.Unit
                    })
            ];
        }
    }
}

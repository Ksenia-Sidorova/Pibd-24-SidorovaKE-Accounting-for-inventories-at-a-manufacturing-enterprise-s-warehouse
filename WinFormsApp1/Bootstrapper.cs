using System.IO;
using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using WinFormsApp1.Forms;
using WinFormsApp1.Reports;
using WinFormsApp1.Repositories;
using WinFormsApp1.Repositories.Implementations;

namespace WinFormsApp1
{
    public static class Bootstrapper
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            var loggerFactory = new LoggerFactory().AddSerilog(Log.Logger);
            builder.RegisterInstance(loggerFactory).As<ILoggerFactory>().SingleInstance();
            builder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>)).SingleInstance();

            builder.RegisterType<DataContext>().AsSelf().InstancePerDependency();

            // Репозитории
            builder.RegisterType<MaterialRepository>().As<IMaterialRepository>();
            builder.RegisterType<ProductRepository>().As<IProductRepository>();
            builder.RegisterType<NormaRashodovRepository>().As<INormaRashodovRepository>();
            builder.RegisterType<SkladOperationRepository>().As<ISkladOperationRepository>();
            builder.RegisterType<ZaavkaNaZakupkyRepository>().As<IZaavkaNaZakupkyRepository>();

            // Классы отчетов (ЛР3)
            builder.RegisterType<DocReport>().AsSelf();
            builder.RegisterType<TableReport>().AsSelf();
            builder.RegisterType<ChartReport>().AsSelf();

            // Формы справочников и операций
            builder.RegisterType<MainForm>().AsSelf();
            builder.RegisterType<MaterialForm>().AsSelf();
            builder.RegisterType<MaterialEditForm>().AsSelf();
            builder.RegisterType<ProductForm>().AsSelf();
            builder.RegisterType<ProductEditForm>().AsSelf();
            builder.RegisterType<SkladOperationForm>().AsSelf();
            builder.RegisterType<SkladOperationEditForm>().AsSelf();
            builder.RegisterType<ZaavkaForm>().AsSelf();
            builder.RegisterType<ZaavkaEditForm>().AsSelf();
            builder.RegisterType<NormaRashodovForm>().AsSelf();
            builder.RegisterType<NormaRashodovEditForm>().AsSelf();

            // Формы отчетов (ЛР3)
            builder.RegisterType<DirectoryReportForm>().AsSelf();
            builder.RegisterType<OperationExcelReportForm>().AsSelf();
            builder.RegisterType<OperationPdfReportForm>().AsSelf();

            return builder.Build();
        }
    }
}

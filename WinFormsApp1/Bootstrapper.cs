using System.IO;
using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using WinFormsApp1.Forms;
using WinFormsApp1.Repositories;
using WinFormsApp1.Repositories.Implementations;

namespace WinFormsApp1
{
    public static class Bootstrapper
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            // Настройка Serilog из appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            Log.Logger = new LoggerConfiguration() //подключаю логер
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            var loggerFactory = new LoggerFactory().AddSerilog(Log.Logger);
            builder.RegisterInstance(loggerFactory).As<ILoggerFactory>().SingleInstance(); //регистрация в контейнер аутофэк
            builder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>)).SingleInstance();

            // Регистрация DbContext
            builder.RegisterType<DataContext>().AsSelf().InstancePerDependency();

            // Регистрация реальных репозиториев (вместо заглушек)
            builder.RegisterType<MaterialRepository>().As<IMaterialRepository>();
            builder.RegisterType<ProductRepository>().As<IProductRepository>();
            builder.RegisterType<NormaRashodovRepository>().As<INormaRashodovRepository>();
            builder.RegisterType<SkladOperationRepository>().As<ISkladOperationRepository>();
            builder.RegisterType<ZaavkaNaZakupkyRepository>().As<IZaavkaNaZakupkyRepository>();

            // Регистрация всех форм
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

			var container = builder.Build();

			// Автоматическое создание БД и таблиц при запуске
			using (var scope = container.BeginLifetimeScope())
			{
				var db = scope.Resolve<DataContext>();
				db.Database.EnsureCreated();
			}

			return container;



		}
    }
}

using WinFormsApp1.Forms;
using Autofac;
using WinFormsApp1.Repositories;
using WinFormsApp1.Repositories.Implementations;

namespace WinFormsApp1
{
    public static class Bootstrapper
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            // Регистрируем наши заглушки (Stub) под их интерфейсами
            builder.RegisterType<MaterialRepository>().As<IMaterialRepository>().SingleInstance();
            builder.RegisterType<ProductRepository>().As<IProductRepository>().SingleInstance();
            builder.RegisterType<NormaRashodovRepository>().As<INormaRashodovRepository>().SingleInstance();
            builder.RegisterType<SkladOperationRepository>().As<ISkladOperationRepository>().SingleInstance();
            builder.RegisterType<ZaavkaNaZakupkyRepository>().As<IZaavkaNaZakupkyRepository>().SingleInstance();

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

            return builder.Build();
        }
    }
}
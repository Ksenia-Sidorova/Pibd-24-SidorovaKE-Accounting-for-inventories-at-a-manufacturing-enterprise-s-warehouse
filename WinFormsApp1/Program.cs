using System;
using System.Windows.Forms;
using Autofac;

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread] //атрибут
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var container = Bootstrapper.Configure(); //собирается контейнер

            var mainForm = container.Resolve<MainForm>(); //запуск главной формы
            Application.Run(mainForm);
        }
    }
}
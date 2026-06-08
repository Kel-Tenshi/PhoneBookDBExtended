using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Models;
using PhoneBook.Services;
using PhoneBook.ViewModels;
using PhoneBook.Views;
using System;
using System.Windows;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Отключаем автоматическое закрытие приложения при закрытии окон.
            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            try
            {
                // Отображаем окно выбора сервера
                var connectionWindow = new ServerSelectionWindow();
                if (connectionWindow.ShowDialog() != true)
                {
                    Shutdown();
                    return;
                }

                string connectionString = connectionWindow.ConnectionString;

                var services = new ServiceCollection();

                // Регистрация фабрики DbContext (IDbContextFactory)
                services.AddDbContextFactory<ApplicationContext>(options =>
                    options.UseSqlServer(connectionString));

                // Сервисы
                services.AddSingleton<IDialogService, DialogService>();
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<MainWindowViewModel>();
                services.AddSingleton<MainWindow>(provider =>
                {
                    var window = new MainWindow();
                    window.DataContext = provider.GetRequiredService<MainWindowViewModel>();
                    return window;
                });

                services.AddTransient<ContactsListViewModel>();
                services.AddTransient<AboutViewModel>();
                services.AddTransient<ContactEditViewModel>();

                var serviceProvider = services.BuildServiceProvider();

                // Запуск главного окна
                var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
                this.MainWindow = mainWindow;
                this.ShutdownMode = ShutdownMode.OnMainWindowClose;

                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Критическая ошибка при запуске приложения:\n\n{ex.Message}\n\nВнутренняя ошибка: {ex.InnerException?.Message}\n\nСтек вызова:\n{ex.StackTrace}",
                    "Ошибка запуска",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
                Shutdown();
            }
        }
    }
}
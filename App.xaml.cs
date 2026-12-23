using BookingCalc.DataBase;
using BookingCalc.Repositories;
using BookingCalc.ViewModels;
using BookingCalc.Views.Windows;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace BookingCalc
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private new MainWindow MainWindow = new MainWindow();
        private IServiceProvider _services = null!;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var services = new ServiceCollection();

            // регистрация (тот самый фрагмент)
            services.AddSingleton<Func<ApplicationContext>>(() => new ApplicationContext());
            services.AddSingleton<IAUDRepositoryFactory, AUDRepositoryFactory>();
            services.AddSingleton<SanatoriumViewModel>();
            services.AddSingleton<AccommodationTypeViewModel>();
            services.AddSingleton<RoomCategoryViewModel>();
            services.AddSingleton<TarifCategoryViewModel>();

            var applicationViewModel = new ApplicationViewModel(/*new WindowManager()*/);
            MainWindow.DataContext = applicationViewModel;
            MainWindow.Show();
        }

        //private IServiceProvider _services = null!;

        //protected override void OnStartup(StartupEventArgs e)
        //{
        //    var services = new ServiceCollection();

        //    // регистрация (тот самый фрагмент)
        //    services.AddSingleton<Func<ApplicationContext>>(() => new ApplicationContext());
        //    services.AddSingleton<IAUDRepositoryFactory, AUDRepositoryFactory>();
        //    services.AddSingleton<BookingsViewModel>();
        //    services.AddSingleton<ToursViewModel>();

        //    _services = services.BuildServiceProvider();

        //    // главное окно тоже получаем из DI, а не new
        //    var mainWindow = _services.GetRequiredService<MainWindow>();
        //    mainWindow.DataContext = _services.GetRequiredService<BookingsViewModel>();
        //    mainWindow.Show();
        //}
    }

}

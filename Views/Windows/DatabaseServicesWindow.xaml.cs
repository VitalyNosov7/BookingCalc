using BookingCalc.ViewModels;
using BookingCalc.Views.Services;
using System.Windows;

namespace BookingCalc.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для DatabaseBackupWindow.xaml
    /// </summary>
    public partial class DatabaseServicesWindow : Window
    {
        public DatabaseServicesWindow()
        {
            InitializeComponent();
            DataContext = new DatabaseServicesViewModel(new DialogService());
        }
    }
}

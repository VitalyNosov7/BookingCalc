
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;

namespace BookingCalc.ViewModels
{
    public class DatabaseServicesViewModel : ViewModelBase
    {
        public DatabaseServicesViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        private readonly IDialogService _dialogService;
    }
}

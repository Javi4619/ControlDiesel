using CommunityToolkit.Mvvm.ComponentModel;
using ControlDiesel.APP.Models;
using ControlDiesel.APP.Services;
using DryIoc;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.ViewModels
{
    public partial class MainPageViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ApiService _apiService;

        [ObservableProperty]
        private ObservableCollection<Operator> operators;

        [ObservableProperty]
        private ObservableCollection<Machine> machines;

        [ObservableProperty]
        private Operator selectedOperator;

        [ObservableProperty]
        private Machine selectedMachine;

        [ObservableProperty]
        private bool showFields;

        partial void OnSelectedMachineChanged(Machine value)
        {
            ShowFields = value != null;
        }


        public MainPageViewModel(INavigationService navigationService, ApiService apiService) : base(navigationService)
        {
            _navigationService = navigationService;
            _apiService = apiService;
            IsBusy = true;
        }

        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            if (parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.New)
            {
                LoadData();
            }
        }

        async void LoadData()
        {
            IsBusy = true;
            try
            {
                var result = await _apiService.GetCatalogs();
                if (result != null)
                {
                    Operators = new ObservableCollection<Operator>(result.Operators);
                    Machines = new ObservableCollection<Machine>(result.Machines);
                }
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
            }
            finally { IsBusy = false; }
        }
    }
}

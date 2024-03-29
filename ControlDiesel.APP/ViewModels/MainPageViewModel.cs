using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using ControlDiesel.APP.Models;
using ControlDiesel.APP.Services;
using DryIoc;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Font = Microsoft.Maui.Font;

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

        [ObservableProperty]
        private decimal? loadLiters;

        [ObservableProperty]
        private decimal? counterLiters;

        [ObservableProperty]
        private decimal? currentMeasure;

        [ObservableProperty]
        private decimal? currentTankLiters;

        [ObservableProperty]
        private string messageLoading;

        [ObservableProperty]
        private bool hasErrorOperator;

        [ObservableProperty]
        private bool hasErrorMachine;

        [ObservableProperty]
        private bool hasErrorCurrentMeasure;

        [ObservableProperty]
        private bool hasErrorLiters;

        [ObservableProperty]
        private bool hasErrorCounterLiters;

        [ObservableProperty]
        private bool hasErrorCurrentTankLiters;

        partial void OnSelectedMachineChanged(Machine value)
        {
            ShowFields = value != null;
        }

        public ICommand SaveRegisterCommand { get; }

        public MainPageViewModel(INavigationService navigationService, ApiService apiService) : base(navigationService)
        {
            _navigationService = navigationService;
            _apiService = apiService;
            IsBusy = true;
            SaveRegisterCommand = new Command(async () => await PostData());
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
            MessageLoading = "Cargando información...";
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

        async Task PostData()
        {
            //Validation fields
            HasErrorOperator = SelectedOperator == null;
            HasErrorMachine = SelectedMachine == null;
            HasErrorLiters = LoadLiters == null;
            HasErrorCurrentTankLiters = CurrentTankLiters == null;
            HasErrorCounterLiters = CounterLiters == null;
            HasErrorCurrentMeasure = CurrentMeasure == null;

            if(HasErrorOperator || HasErrorMachine || HasErrorLiters || HasErrorCurrentTankLiters || HasErrorCounterLiters || HasErrorCurrentMeasure)
            {
                return;
            }

            MessageLoading = "Guardando información...";
            IsBusy = true;
            try
            {
                var request = new OperationRequest
                {
                    Machid = SelectedMachine.Id,
                    Machname = SelectedMachine.Name,
                    OperatorId = SelectedOperator.Id,
                    OperatorName = SelectedOperator.Name,
                    Typeid = SelectedMachine.TypeId,
                    TypeName = SelectedMachine.TypeName,
                    MeasureUnit = SelectedMachine.ContName,
                    Liters = LoadLiters.Value,
                    CountLiters = CounterLiters.Value,
                    CurrentCount = CurrentMeasure.Value,
                    Date = DateTime.Now.ToLocalTime(),
                    AfterCount = CurrentTankLiters.Value,
                };
                var result = await _apiService.PostOperation(request);
                await ShowSnackBarMessage("Se ha guardado correctamente");
                SelectedOperator = null;
                SelectedMachine = null;
                CurrentMeasure = null;
                LoadLiters = null;
                CurrentTankLiters = null;
                CounterLiters = null;
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
                IsBusy = false;
                await ShowSnackBarMessage($"Falló al enviar la información: {msg}", true);
            }
            finally { IsBusy = false; }
        }


        async Task ShowSnackBarMessage(string message, bool isError = false)
        {
            var stylesColors = Application.Current.Resources.MergedDictionaries.First();
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            var snackbarOptions = new SnackbarOptions
            {
                BackgroundColor = isError ? Colors.Red : stylesColors["Primary"] as Color,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.White,
                CornerRadius = new CornerRadius(10),
                Font = Font.OfSize("Poppins-Light", 14, enableScaling: false),
                ActionButtonFont = Font.OfSize("Poppins-SemiBold", 14, enableScaling: false),
            };

            string text = message;
            string actionButtonText = "X";
            Action action = () => Debug.WriteLine("Close snackbar");
            TimeSpan duration = TimeSpan.FromSeconds(5);

            var snackbar = Snackbar.Make(text, action, actionButtonText, duration, snackbarOptions);

            await snackbar.Show(cancellationTokenSource.Token);
        }
    }
}

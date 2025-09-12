using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using ControlDiesel.APP.Helpers;
using ControlDiesel.APP.Models;
using ControlDiesel.APP.Services;
using DryIoc;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Font = Microsoft.Maui.Font;

namespace ControlDiesel.APP.ViewModels
{
    /// <summary>
    /// ViewModel principal que gestiona la lógica de consumos en tanques.
    /// </summary>
    public partial class MainPageViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ApiService _apiService;

        public MainPageViewModel(
            INavigationService navigationService,
            ApiService apiService) : base(navigationService)
        {
            _navigationService = navigationService;
            _apiService = apiService;
            IsBusy = true;

            SaveRegisterCommand = new Command(async () => await PostData());
            ClearCommand = new Command(ClearValues);

            TankOptions = new ObservableCollection<TankOption>(new[]
            {
                new TankOption { Name = "Principal",  Value = TankType.Principal },
                new TankOption { Name = "Secundario", Value = TankType.Secundario },
                new TankOption { Name = "Móvil",      Value = TankType.Movil }
            });

            SelectedTank = TankType.Principal;
            SelectedTankOption = TankOptions.First(t => t.Value == SelectedTank);
            IsEnabled = false;
            BalanceCurrentTank = 0;
        }

        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            if (parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.New)
                LoadData();
        }

        public class TankOption
        {
            public string Name { get; set; }
            public TankType Value { get; set; }
        }

        // Colección de tanques para el Picker (si la usas en otro lugar)
        public ObservableCollection<TankType> TankTypes { get; }

        // Comando para guardar registro
        public ICommand SaveRegisterCommand { get; }

        // ----------------- Propiedades observables -----------------

        [ObservableProperty]
        private ObservableCollection<Operator> operators;

        [ObservableProperty]
        private ObservableCollection<Machine> machines;

        [ObservableProperty]
        private TankInformation tankInformation;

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

        /// <summary>
        /// Lectura actual de contador de máquina (km/horas según el tipo)
        /// </summary>
        [ObservableProperty]
        private decimal? currentMeasure;

        /// <summary>
        /// Litros actuales en pipa (estimado/sugerido)
        /// </summary>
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

        [ObservableProperty]
        private bool isEnabled;

        [ObservableProperty]
        private bool isReadOnly;

        [ObservableProperty]
        private bool isEnableCurrentMeasure;

        // Selección de tanque (enum)
        [ObservableProperty]
        private TankType selectedTank;

        // Opciones para el combo
        public ObservableCollection<TankOption> TankOptions { get; }

        // Opción seleccionada en el combo
        [ObservableProperty]
        private TankOption selectedTankOption;

        [ObservableProperty]
        private decimal balanceCurrentTank;

        [ObservableProperty]
        private decimal lastCounterLitersCurrentTank;

        [ObservableProperty]
        private decimal lastCounterMachine;

        [ObservableProperty]
        private ObservableCollection<MachineType> machineTypes;

        [ObservableProperty]
        private MachineType selectedMachineType;

        // --- Rendimiento x litro ---
        [ObservableProperty]
        private decimal? performancePerLiter;

        [ObservableProperty]
        private bool hasErrorPerformancePerLiter;

        // ----------------- Reglas de selección -----------------

        // Evita selección inválida: máquina móvil en tanque secundario
        partial void OnSelectedMachineChanging(Machine value)
        {
            if (value != null
                && value.ContId == (byte)TankType.Movil
                && SelectedTank == TankType.Secundario)
            {
                _ = ShowSnackBarMessage(
                    "No puede seleccionar este equipo cuando tiene marcado tanque secundario.",
                    true, 8);
                value = null;
            }
        }

        partial void OnSelectedTankOptionChanged(TankOption value)
        {
            if (value is null) return;
            // sincroniza el enum
            SelectedTank = value.Value;
            // Si quieres forzar recarga del API al cambiar tanque:
            // LoadData();
            RecalculateAll();
        }

        partial void OnSelectedTankChanged(TankType value)
        {
            // Sincroniza la opción visual
            var match = TankOptions.FirstOrDefault(t => t.Value == value);
            if (match != null && !ReferenceEquals(match, SelectedTankOption))
                SelectedTankOption = match;

            RecalculateAll(); // el balance/lectura referencial depende del tanque
        }

        // Cuando cambia la máquina, precargar contadores y recalcular
        partial void OnSelectedMachineChanged(Machine value)
        {
            ShowFields = value != null;
            CurrentMeasure = null;

            IsReadOnly = string.IsNullOrEmpty(value?.CounterX);
            IsEnableCurrentMeasure = !IsReadOnly;

            if (value == null) return;

            // Prefill: si es editable, usar el contador actual; si es solo lectura, 0
            CurrentMeasure = IsEnableCurrentMeasure
                ? ((decimal?)value.Counter ?? 0m)
                : 0m;

            switch (SelectedTank)
            {
                case TankType.Principal:
                    BalanceCurrentTank = tankInformation?.Tankbala ?? 0m;
                    LastCounterLitersCurrentTank = value.LastRegister?.Reccolit ?? 0m;
                    LastCounterMachine = value.ContId != (byte)TankType.Movil
                        ? ((decimal?)value.Counter ?? 0m)
                        : (value.LastRegister?.Reccount ?? 0m);
                    break;

                case TankType.Secundario:
                    BalanceCurrentTank = machines?
                        .Where(m => m.ContId == (byte)TankType.Secundario)
                        .Select(m => (decimal?)m.Balance)
                        .FirstOrDefault() ?? 0m;

                    LastCounterLitersCurrentTank = machines?
                        .Where(m => m.ContId == (byte)TankType.Secundario)
                        .Select(m => (decimal?)m.Counter)
                        .FirstOrDefault() ?? 0m;

                    LastCounterMachine = value.LastRegister?.Reccount ?? 0m;
                    break;

                case TankType.Movil:
                    BalanceCurrentTank = machines?
                        .Where(m => m.ContId == (byte)TankType.Movil)
                        .Select(m => (decimal?)m.Balance)
                        .FirstOrDefault() ?? 0m;

                    LastCounterLitersCurrentTank = machines?
                        .Where(m => m.ContId == (byte)TankType.Movil)
                        .Select(m => (decimal?)m.Counter)
                        .FirstOrDefault() ?? 0m;

                    LastCounterMachine = value.LastRegister?.Reccount ?? 0m;
                    break;
            }

            RecalculateAll();
        }

        partial void OnSelectedMachineTypeChanged(MachineType value)
        {
            SelectedMachine = null;
            ShowFields = false;
            _ = LoadMachinesByTypeAsync(value?.Id);
        }

        // ----------------- Carga de datos desde el API -----------------

        async void LoadData()
        {
            MessageLoading = "Cargando información...";
            IsBusy = true;
            try
            {
                SelectedOperator = null;
                SelectedMachine = null;
                CurrentMeasure = null;
                LoadLiters = null;
                CurrentTankLiters = null;
                CounterLiters = null;
                BalanceCurrentTank = 0;

                // Cargar tipos de máquina
                await LoadMachineTypesAsync();

                var result = await _apiService.GetCatalogs();
                if (result == null) return;

                Operators = new ObservableCollection<Operator>(result.Operators ?? new());
                Machines = new ObservableCollection<Machine>(result.Machines ?? new());
                TankInformation = result.TankInformation;

                BalanceCurrentTank = SelectedTank switch
                {
                    TankType.Principal => (result.TankInformation?.Tankbala).GetValueOrDefault(),
                    TankType.Secundario => machines.Where(m => m.ContId == (byte)TankType.Secundario)
                                                   .Select(m => m.Balance.GetValueOrDefault())
                                                   .FirstOrDefault(),
                    TankType.Movil => machines.Where(m => m.ContId == (byte)TankType.Movil)
                                              .Select(m => m.Balance.GetValueOrDefault())
                                              .FirstOrDefault(),
                    _ => 0m
                };

                IsEnabled = BalanceCurrentTank != 0m;
                if (!IsEnabled)
                    await ShowSnackBarMessage("No hay información de recargas por lo cual no se puede registrar consumos.", true, 20);
            }
            catch (Exception ex)
            {
                await ShowSnackBarMessage($"Catálogos: {ex.Message}", true, 8);
                Debug.WriteLine(ex);
            }
            finally { IsBusy = false; }
        }

        private async Task LoadMachineTypesAsync()
        {
            try
            {
                var types = await _apiService.GetMachineTypes();
                MachineTypes = new ObservableCollection<MachineType>(types ?? new());

                if (MachineTypes.Count > 0 && SelectedMachineType == null)
                    SelectedMachineType = MachineTypes[0]; // disparará OnSelectedMachineTypeChanged
            }
            catch (Exception ex)
            {
                await ShowSnackBarMessage($"Tipos de máquina: {ex.Message}", true, 8);
            }
        }

        private async Task LoadMachinesByTypeAsync(int? typeId)
        {
            try
            {
                var ms = await _apiService.GetMachinesByType(typeId); // GET api/Catalog/machines?typeId=#
                Machines = new ObservableCollection<Machine>(ms ?? new());
            }
            catch (Exception ex)
            {
                Machines = new ObservableCollection<Machine>();
                await ShowSnackBarMessage($"No se pudieron cargar las máquinas: {ex.Message}", true, 8);
            }
        }

        // ----------------- Guardado -----------------

        async Task PostData()
        {
            HasErrorOperator = SelectedOperator == null;
            HasErrorMachine = SelectedMachine == null;
            HasErrorLiters = LoadLiters == null;
            HasErrorCounterLiters = CounterLiters == null;
            HasErrorCurrentMeasure = CurrentMeasure == null;

            if (HasErrorOperator || HasErrorMachine || HasErrorLiters
                || HasErrorCounterLiters || HasErrorCurrentMeasure)
                return;

            if (SelectedMachine?.ContId == (byte)TankType.Movil
                && SelectedTank == TankType.Secundario)
            {
                await ShowSnackBarMessage(
                    "No puede seleccionar este equipo cuando tiene marcado tanque secundario.",
                    true, 8);
                return;
            }

            // Validaciones de coherencia con el rendimiento
            if (PerformancePerLiter.HasValue && PerformancePerLiter <= 0)
            {
                await ShowSnackBarMessage("El rendimiento calculado es 0 o negativo. Revisa lecturas y litros.", true, 8);
                return;
            }

            var kind = GetMeasurementKind();
            if ((kind == MeasurementKind.Hours || kind == MeasurementKind.Kilometers) &&
                (CurrentMeasure ?? 0m) < LastCounterMachine)
            {
                await ShowSnackBarMessage("La lectura actual es menor a la anterior. Verifica el contador.", true, 8);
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
                    Liters = LoadLiters!.Value,
                    CountLiters = CounterLiters!.Value,
                    CurrentCount = CurrentMeasure!.Value,
                    Date = DateTime.Now.ToLocalTime(),
                    AfterCount = BalanceCurrentTank,
                    TankId = (byte)SelectedTank,
                    PerformancePerLiter = PerformancePerLiter ?? 0m
                };

                await _apiService.PostOperation(request);
                await ShowSnackBarMessage("Se ha guardado correctamente");
                LoadData();
            }
            catch (Exception ex)
            {
                await ShowSnackBarMessage(
                    $"Falló al enviar la información: {ex.Message}", true);
            }
            finally { IsBusy = false; }
        }

        // ----------------- Cálculos -----------------

        private enum MeasurementKind { Hours, Kilometers, Other }

        private MeasurementKind GetMeasurementKind()
        {
            var name = SelectedMachine?.ContName?.Trim()?.ToUpperInvariant() ?? string.Empty;

            // Heurística simple: ajusta a tus etiquetas reales
            if (name.Contains("HORA") || name.Contains("HORO"))
                return MeasurementKind.Hours;

            if (name.Contains("KM") || name.Contains("KILÓ") || name.Contains("KILO") || name.Contains("KILOME"))
                return MeasurementKind.Kilometers;

            return MeasurementKind.Other;
        }

        private static decimal SafeDiv(decimal numerator, decimal denominator, int decimals = 6)
            => denominator == 0 ? 0 : Math.Round(numerator / denominator, decimals);

        private static decimal ClampMin(decimal value, decimal min = 0) => value < min ? min : value;

        private bool _programmaticUpdate;

        // Permite que el usuario "rompa" el auto-cálculo si edita manualmente
        private bool _counterLitersManualOverride;
        private bool _tankLitersManualOverride;

        // Si quieres reactivar el modo automático desde la UI
        public void EnableAutoForCalculatedFields()
        {
            _counterLitersManualOverride = false;
            _tankLitersManualOverride = false;
            RecalculateAll();
        }

        private void RecalculateAll()
        {
            var liters = LoadLiters ?? 0m;
            var currentMeasure = CurrentMeasure ?? 0m;
            var lastMachine = LastCounterMachine < 0 ? 0 : LastCounterMachine;

            _programmaticUpdate = true;

            // Si no hubo override manual, sugerimos siempre (aunque liters sea 0)
            if (!_counterLitersManualOverride && LastCounterLitersCurrentTank >= 0)
                CounterLiters = LastCounterLitersCurrentTank + liters;

            if (!_tankLitersManualOverride && BalanceCurrentTank >= 0)
                CurrentTankLiters = ClampMin(BalanceCurrentTank - liters, 0m);

            _programmaticUpdate = false;

            // --- Rendimiento (independiente de HORAS/KM) ---
            // diff = medida actual - última medida (no negativa)
            var diff = currentMeasure - lastMachine;
            if (diff < 0) diff = 0m;

            if (liters > 0)
            {
                // 4 decimales por UI, ajusta si necesitas más/menos
                PerformancePerLiter = SafeDiv(diff, liters, decimals: 4);
                HasErrorPerformancePerLiter = PerformancePerLiter <= 0;
            }
            else
            {
                // Sin litros, no hay rendimiento calculable
                // (si prefieres, puedes limpiar el valor)
                // PerformancePerLiter = null;
                HasErrorPerformancePerLiter = false;
            }
        }

        // ----------------- Parciales que disparan recálculo -----------------

        partial void OnLoadLitersChanged(decimal? value)
        {
            HasErrorLiters = value is null || value <= 0;
            RecalculateAll();
        }

        partial void OnCurrentMeasureChanged(decimal? value)
        {
            HasErrorCurrentMeasure = value is null || value < 0;
            RecalculateAll();
        }

        partial void OnCounterLitersChanged(decimal? value)
        {
            HasErrorCounterLiters = value is null || value < 0;
            RecalculateAll();
        }

        public void TriggerRecalculate() => RecalculateAll();

        partial void OnCurrentTankLitersChanged(decimal? value)
        {
            HasErrorCurrentTankLiters = value is null || value < 0;
            if (value.HasValue && BalanceCurrentTank > 0 && value.Value > BalanceCurrentTank)
                CurrentTankLiters = BalanceCurrentTank; // clamp
        }

        // ----------------- Snackbar -----------------

        async Task ShowSnackBarMessage(
            string message,
            bool isError = false,
            int timeSeconds = 5)
        {
            var stylesColors =
                Application.Current.Resources.MergedDictionaries.First();
            var cancellationTokenSource = new CancellationTokenSource();
            var snackbarOptions = new SnackbarOptions
            {
                BackgroundColor =
                    isError ? Colors.Red :
                    stylesColors["Primary"] as Color,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.White,
                CornerRadius = new CornerRadius(10),
                Font = Font.OfSize("OpenSansRegular", 14, enableScaling: false),
                ActionButtonFont = Font.OfSize("OpenSansSemibold", 14, enableScaling: false)
            };

            var snackbar = Snackbar.Make(
                message,
                () => Debug.WriteLine("Close snackbar"),
                "X",
                TimeSpan.FromSeconds(timeSeconds),
                snackbarOptions);

            await snackbar.Show(cancellationTokenSource.Token);
        }


        public ICommand ClearCommand { get; }

      


        private void ClearValues()
        {
            // Deja los campos de captura en blanco
            LoadLiters = null;
            CounterLiters = null;
            CurrentTankLiters = null;
            CurrentMeasure = null;
            PerformancePerLiter = null;

            // Limpia errores visuales
            HasErrorLiters = false;
            HasErrorCounterLiters = false;
            HasErrorCurrentTankLiters = false;
            HasErrorCurrentMeasure = false;
            HasErrorPerformancePerLiter = false;

            // Reactiva el auto-cálculo (si usas los overrides)
            _counterLitersManualOverride = false;
            _tankLitersManualOverride = false;

            // No llamo RecalculateAll aquí para que los campos queden vacíos;
            // en cuanto teclees Litros o Medida actual, se recalculará solo.
            // Si prefieres que limpie y también calcule con 0, descomenta:
            // RecalculateAll();
        }

    }
}

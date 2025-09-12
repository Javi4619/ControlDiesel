using Microsoft.Maui.Controls;
using System.Globalization;
using ControlDiesel.APP.ViewModels; // <-- para castear al VM

namespace ControlDiesel.APP.Behaviors
{
    public class EntryToDecimalBehavior : Behavior<Entry>
    {
        private Entry? _entry;
        private bool _updating;

        public static readonly BindableProperty TargetPropertyProperty =
            BindableProperty.Create(
                nameof(TargetProperty),
                typeof(decimal?),
                typeof(EntryToDecimalBehavior),
                default(decimal?),
                BindingMode.TwoWay,
                propertyChanged: (bindable, oldValue, newValue) =>
                    ((EntryToDecimalBehavior)bindable).OnTargetChanged(oldValue, newValue));

        public decimal? TargetProperty
        {
            get => (decimal?)GetValue(TargetPropertyProperty);
            set => SetValue(TargetPropertyProperty, value);
        }

        public string CultureName { get; set; } = "es-MX";

        protected override void OnAttachedTo(Entry bindable)
        {
            base.OnAttachedTo(bindable);
            _entry = bindable;

            // Sigue el BindingContext del Entry
            BindingContext = bindable.BindingContext;
            bindable.BindingContextChanged += OnEntryBindingContextChanged;

            _entry.TextChanged += OnTextChanged;
        }

        protected override void OnDetachingFrom(Entry bindable)
        {
            base.OnDetachingFrom(bindable);
            if (_entry != null)
            {
                _entry.TextChanged -= OnTextChanged;
                _entry.BindingContextChanged -= OnEntryBindingContextChanged;
                _entry = null;
            }
        }

        private void OnEntryBindingContextChanged(object? sender, System.EventArgs e)
        {
            if (_entry != null)
                BindingContext = _entry.BindingContext;
        }

        private void OnTextChanged(object? sender, TextChangedEventArgs e)
        {
            if (_updating) return;

            var culture = new CultureInfo(CultureName);

            if (string.IsNullOrWhiteSpace(e.NewTextValue))
            {
                TargetProperty = null;
                // Fuerza recálculo para que se limpien dependencias si corresponde
                (BindingContext as MainPageViewModel)?.TriggerRecalculate();
                return;
            }

            var raw = e.NewTextValue.Trim();

            // Acepta punto o coma
            var sep = culture.NumberFormat.NumberDecimalSeparator;
            var otherSep = sep == "," ? "." : ",";
            raw = raw.Replace(otherSep, sep);

            if (decimal.TryParse(raw, NumberStyles.Any, culture, out var v))
            {
                TargetProperty = v;
                // ⚡️Forzamos el recálculo SIEMPRE que el usuario teclee algo válido,
                // aunque el valor numérico sea el mismo (10 -> 10.0)
                (BindingContext as MainPageViewModel)?.TriggerRecalculate();
            }
        }

        private void OnTargetChanged(object oldValue, object newValue)
        {
            if (_updating) return;
            if (_entry is null) return;

            _updating = true;
            var culture = new CultureInfo(CultureName);

            _entry.Text = newValue is decimal d
                ? d.ToString(culture)
                : string.Empty;

            _updating = false;
        }
    }
}

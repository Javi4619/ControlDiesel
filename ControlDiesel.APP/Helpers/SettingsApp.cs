using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlDiesel.APP.Models;

namespace ControlDiesel.APP.Helpers
{
	public class SettingsApp
	{
		private static readonly string _stringDefault = string.Empty;
		private static readonly bool _boolDefault = true;
		private static readonly int _intDefault = 0;
		private static readonly DateTime _dateDefault = DateTime.Now;

        private const string TankIdKey = "TANK_ID";
        private const int TankIdDefault = 1; // Principal

        // Si usas enum:
        public static TankType TankId
        {
            get => (TankType)Preferences.Get(TankIdKey, TankIdDefault);
            set => Preferences.Set(TankIdKey, (int)value);
        }
    }
}

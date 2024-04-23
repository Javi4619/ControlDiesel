using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Helpers
{
	public class SettingsApp
	{
		private static readonly string _stringDefault = string.Empty;
		private static readonly bool _boolDefault = true;
		private static readonly int _intDefault = 0;
		private static readonly DateTime _dateDefault = DateTime.Now;

		private const string _isMainTank = "MAINTANK";

		public static bool IsMainTank
		{
			get => Preferences.Get(_isMainTank, _boolDefault);
			set => Preferences.Set(_isMainTank, value);
		}
	}
}

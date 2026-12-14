using ScriptUI;
using static ScriptUI.Functions;

namespace Weather;

[Update]
internal sealed partial class StandChangedWeather
{
	private string _preWeather = "";

	[Pending]
	private void Tick()
	{
		var nowWeather = GlobalValue.GetStringValue("Weather.Weather.CurrentWeather");
		if (_preWeather != nowWeather)
		{
			_preWeather = nowWeather;
			SET_OVERRIDE_WEATHER(_preWeather);
		}
	}

	[Off]
	private void Deactivate()
	{
		GlobalValue.DeleteStringValue("Weather.Weather.CurrentWeather");
		_preWeather = "";
	}
}

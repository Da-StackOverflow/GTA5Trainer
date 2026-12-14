using ScriptUI;
using static ScriptUI.Functions;

namespace Weather;

[Trigger]
internal sealed partial class ChangeWeather
{
	[Arg]
	private readonly ItemInfo _weather;

	[On]
	private void Execute()
	{
		SET_WEATHER_TYPE_NOW_PERSIST(_weather.HashKey);
		CLEAR_WEATHER_TYPE_PERSIST();
		GlobalValue.SetStringValue("Weather.ChangeWeather.CurrentWeather", _weather.HashKey);
	}
}

using ScriptUI;
using static Weather.WeatherResources;

namespace Weather;

public class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Weather OnInit");
		_controller.MainMenu.AddItem(new SubMenu("天气系统", GetOrCreateWeatherMenu));
	}

	private ExecuteItem[] GetOrCreateChangeWeatherMenu()
	{
		var items = new ExecuteItem[WeatherInfos.Length];
		var index = 0;
		for (var i = 0; i < WeatherInfos.Length; i++)
		{
			items[index++] = new ChangeWeather(WeatherInfos[i].Name, WeatherInfos[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateWeatherMenu()
	{
		return
		[
			new SubMenu("改变天气", GetOrCreateChangeWeatherMenu),
			new StandChangedWeather("保持改变后的天气"),
			new SetWind("生成大风"),
		];
	}
}

using ScriptUI;

namespace Time;

public class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Time OnInit");
		_controller.MainMenu.AddItem(new SubMenu("时间系统", GetOrCreateTimeMenu));
	}

	private ExecuteItem[] GetOrCreateTimeMenu()
	{
		return
		[
			new SubMenu("子弹时间", GetOrCreateBulletTimeMenu),
			new TimeModify("前进一小时", 1),
			new TimeModify("后退一小时", -1),
			new TimePause("暂停时间"),
			new TimeSynced("真实时间"),
		];
	}

	private ExecuteItem[] GetOrCreateBulletTimeMenu()
	{
		return
		[
			new BulletTime("放慢5倍", 0.2f),
			new BulletTime("放慢2倍", 0.5f),
			new BulletTime("放慢3倍", 0.3333f),
			new BulletTime("放慢4倍", 0.25f),
			new BulletTime("放慢10倍", 0.1f),
		];
	}
}

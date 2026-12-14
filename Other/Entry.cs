using ScriptUI;

namespace Other;

public class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Other OnInit");
		_controller.MainMenu.AddItem(new SubMenu("其他系统", GetOrCreateOtherMenu));
	}

	private ExecuteItem[] GetOrCreateOtherMenu()
	{
		return
		[
			new BigMiniMap("小地图范围放大"),
			new MoonGravity("月球引力"),
			new RandomCops("随机警察"),
			new RandomTrains("随机火车"),
			new RandomBoats("随机船"),
			new RandomGarbageTrucks("随机垃圾车"),
			new NextRadioTrack("下一首车载音乐"),
			new HideHud("隐藏Hud"),
			new AchieveAllAchievements("达成所有成就"),
		];
	}
}

using ScriptUI;
using static ScriptUI.Functions;
using static Player.PlayerResources;

namespace Player;

public class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Player OnInit");
		_controller.MainMenu.AddItem(new SubMenu("玩家系统", GetOrCreatePlayerMenu));
	}

	private ExecuteItem[] GetOrCreatePlayerMenu()
	{
		return
		[
			new SubMenu("传送", GetOrCreatePlayerTeleportMenu),
			new SubMenu("通缉等级修改", GetOrCreateWantedMenu),
			new FastSwim("快速游泳"),
			new FastRun("快速跑"),
			new SuperJump("超级跳"),
			new FixPlayer("恢复生命"),
			new RestoreAbility("恢复特殊能力"),
			new RestoreStamina("恢复体力"),
			new RestoreBreath("恢复氧气"),
			new DisableHurttRagdoll("取消受伤害的布娃娃效果"),
			new PlayerInvincible("无敌"),
			new UnlimitedAbility("无限特殊能力"),
			new UnlimitedStamina("无限体力"),
			new UnlimitedBreath("无限氧气"),
			new MaxPlayerStats("提升全部技能"),
			new NoNoise("无声"),
			new SubMenu("增加金钱", GetOrCreateAddCashMenu),
			new SubMenu("生成NPC", GetOrCreateSpawnPedMenu),
			new SubMenu("改变玩家模型", GetOrCreatePlayerChangeSkinMenu),
			new FallBackSkinWhenDead("当玩家死亡后自动恢复成默认皮肤"),
			new FallBackSkin("恢复成默认皮肤"),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerChangeSkinMenu()
	{
		return
		[
			new FallBackSkinWhenDead("自动换回默认模型"),
			new SubMenu("变成动物", GetOrCreatePlayerChangeToAnimalMenu),
			new SubMenu("变成男人", GetOrCreatePlayerChangeToMaleMenu),
			new SubMenu("变成女人", GetOrCreatePlayerChangeToFemalMenu),
			new SubMenu("变成医生", GetOrCreatePlayerChangeToMedicMenu),
			new SubMenu("变成警察", GetOrCreatePlayerChangeToCopMenu),
			new SubMenu("变成军人", GetOrCreatePlayerChangeToArmyMenu),
			new SubMenu("变成消防员", GetOrCreatePlayerChangeToFiremanMenu),
			new SubMenu("变成国安局特工", GetOrCreatePlayerChangeToSwatMenu),
			new SubMenu("变成主角", GetOrCreatePlayerChangeToPlayerMenu),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToAnimalMenu()
	{
		var items = new ExecuteItem[Animals.Length];
		var index = 0;
		for (var i = 0; i < Animals.Length; i++)
		{
			items[index++] = new ChangeSkin(Animals[i].Name, Animals[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToMaleMenu()
	{
		var items = new ExecuteItem[Male.Length];
		var index = 0;
		for (var i = 0; i < Male.Length; i++)
		{
			items[index++] = new ChangeSkin(Male[i].Name, Male[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToFemalMenu()
	{
		var items = new ExecuteItem[Femal.Length];
		var index = 0;
		for (var i = 0; i < Femal.Length; i++)
		{
			items[index++] = new ChangeSkin(Femal[i].Name, Femal[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToMedicMenu()
	{
		var items = new ExecuteItem[Medic.Length];
		var index = 0;
		for (var i = 0; i < Medic.Length; i++)
		{
			items[index++] = new ChangeSkin(Medic[i].Name, Medic[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToCopMenu()
	{
		var items = new ExecuteItem[Cop.Length];
		var index = 0;
		for (var i = 0; i < Cop.Length; i++)
		{
			items[index++] = new ChangeSkin(Cop[i].Name, Cop[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToArmyMenu()
	{
		var items = new ExecuteItem[Army.Length];
		var index = 0;
		for (var i = 0; i < Army.Length; i++)
		{
			items[index++] = new ChangeSkin(Army[i].Name, Army[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToFiremanMenu()
	{
		var items = new ExecuteItem[Fireman.Length];
		var index = 0;
		for (var i = 0; i < Fireman.Length; i++)
		{
			items[index++] = new ChangeSkin(Fireman[i].Name, Fireman[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToSwatMenu()
	{
		var items = new ExecuteItem[Swat.Length];
		var index = 0;
		for (var i = 0; i < Swat.Length; i++)
		{
			items[index++] = new ChangeSkin(Swat[i].Name, Swat[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerChangeToPlayerMenu()
	{
		var items = new ExecuteItem[Player0.Length + Player1.Length + Player2.Length];
		var index = 0;
		for (var i = 0; i < Player0.Length; i++)
		{
			items[index++] = new ChangeSkin(Player0[i].Name, Player0[i]);
		}
		for (var i = 0; i < Player1.Length; i++)
		{
			items[index++] = new ChangeSkin(Player1[i].Name, Player1[i]);
		}
		for (var i = 0; i < Player2.Length; i++)
		{
			items[index++] = new ChangeSkin(Player2[i].Name, Player2[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerTeleportMenu()
	{
		return
		[
			new TeleportMarker("传送到地图标记点"),
			new TeleportCheckpoint("传送到当前任务检查点"),
			new GetTeleportCurrentCords("显示当前玩家位置坐标"),
			new GetTeleportMarkerCords("显示地图标记点坐标"),
			new Teleport("武装国度", new Vector3(16.652f, -1116.532f, 29.791f)),
			new Teleport("改车店", new Vector3(1182.520f, 2651.934f, 37.810f)),
			new Teleport("乞里耶德山", new Vector3(499.739f, 5589.924f, 794.821f)),
			new Teleport("花园银行顶部", new Vector3(-79.241f, -821.336f, 326.175f)),
			new Teleport("在建大楼顶部", new Vector3(-148.989f, -962.854f, 269.135f)),
			new Teleport("塔吊顶部", new Vector3(-119.054f, -976.211f, 296.197f)),
			new SubMenu("信碎片", GetOrCreatePlayerTeleport50LetterMenu),
			new SubMenu("UFO碎片", GetOrCreatePlayerTeleport50UFOMenu),
			new SubMenu("猴子马赛克", GetOrCreatePlayerTeleport50MonkeyMenu),
			new SubMenu("迷幻仙人掌", GetOrCreatePlayerTeleport27CactusMenu),
			// new SubMenu("海上隐藏包裹", GetOrCreatePlayerTeleport11PackageMenu),
			// new SubMenu("埃普西隆宣传单", GetOrCreatePlayerTeleport10Leaflets),
			// new SubMenu("核废料", GetOrCreatePlayerTeleport30NuclearWaste),
			// new SubMenu("潜水艇碎片", GetOrCreatePlayerTeleport30Submarine),
			// new SubMenu("跳伞活动", GetOrCreatePlayerTeleport13Parachuting),
			// new SubMenu("飞车地点", GetOrCreatePlayerTeleport50FlyCar),
			// new SubMenu("飞行穿桥地点", GetOrCreatePlayerTeleport50Bridge),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport50LetterMenu()
	{
		return
		[
			new Teleport("1", new Vector3(-916.934f, -2529.692f, 23.321f)),
			new Teleport("2", new Vector3(1026.478f, -3026.476f, 14.327f)),
			new Teleport("3", new Vector3(1509.027f, -2121.209f, 76.565f)),
			new Teleport("4", new Vector3(749.152f, -2297.491f, 20.653f)),
			new Teleport("5", new Vector3(-81.561f, -2726.916f, 8.740f)),
			new Teleport("6", new Vector3(75.461f, -1970.502f, 21.125f)),
			new Teleport("7", new Vector3(0.331f, -1733.515f, 31.631f)),
			new Teleport("8", new Vector3(-1820.939f, -1201.448f, 19.165f)),
			new Teleport("9", new Vector3(-1380.384f, -1404.385f, 2.727f)),
			new Teleport("10", new Vector3(-1034.291f, -1276.096f, 1.886f)),
			new Teleport("11", new Vector3(-119.076f, -977.225f, 304.250f)),
			new Teleport("12", new Vector3(642.792f, -1035.383f, 36.889f)),
			new Teleport("13", new Vector3(2864.949f, -1372.740f, 2.285f)),
			new Teleport("14", new Vector3(1095.762f, -210.704f, 55.948f)),
			new Teleport("15", new Vector3(1052.168f, 167.611f, 88.740f)),
			new Teleport("16", new Vector3(265.526f, -199.523f, 61.788f)),
			new Teleport("17", new Vector3(86.291f, -433.701f, 36.000f)),
			new Teleport("18", new Vector3(-347.346f, 54.967f, 54.897f)),
			new Teleport("19", new Vector3(-1239.139f, -507.005f, 38.602f)),
			new Teleport("20", new Vector3(-3020.872f, 37.788f, 10.118f)),
			new Teleport("21", new Vector3(-2303.596f, 217.535f, 167.602f)),
			new Teleport("22", new Vector3(-1724.191f, -196.159f, 58.223f)),
			new Teleport("23", new Vector3(-138.942f, 868.574f, 232.696f)),
			new Teleport("24", new Vector3(682.481f, 1204.835f, 345.327f)),
			new Teleport("25", new Vector3(3063.897f, 2211.834f, 3.644f)),
			new Teleport("26", new Vector3(-1048.441f, -2734.343f, 13.855f)),
			new Teleport("27", new Vector3(3082.064f, 1648.014f, 3.430f)),
			new Teleport("28", new Vector3(929.510f, 2443.853f, 49.431f)),
			new Teleport("29", new Vector3(180.133f, 2263.947f, 92.910f)),
			new Teleport("30", new Vector3(-432.000f, 1596.891f, 356.836f)),
			new Teleport("31", new Vector3(-1549.105f, 1380.137f, 126.347f)),
			new Teleport("32", new Vector3(-594.714f, 2092.140f, 131.521f)),
			new Teleport("33", new Vector3(-2380.092f, 2656.910f, 2.477f)),
			new Teleport("34", new Vector3(-861.462f, 2753.421f, 13.841f)),
			new Teleport("35", new Vector3(-289.314f, 2848.690f, 54.349f)),
			new Teleport("36", new Vector3(265.832f, 2866.403f, 74.175f)),
			new Teleport("37", new Vector3(1294.168f, 3001.753f, 57.710f)),
			new Teleport("38", new Vector3(1568.298f, 3572.663f, 33.323f)),
			new Teleport("39", new Vector3(3436.620f, 5176.782f, 7.382f)),
			new Teleport("40", new Vector3(1877.325f, 5079.250f, 51.404f)),
			new Teleport("41", new Vector3(1439.839f, 6335.396f, 23.930f)),
			new Teleport("42", new Vector3(1469.272f, 6552.076f, 14.681f)),
			new Teleport("43", new Vector3(66.789f, 6663.047f, 31.787f)),
			new Teleport("44", new Vector3(-403.302f, 6318.864f, 32.223f)),
			new Teleport("45", new Vector3(-578.593f, 5470.081f, 60.088f)),
			new Teleport("46", new Vector3(-1001.223f, 4850.986f, 274.606f)),
			new Teleport("47", new Vector3(-1608.820f, 4274.008f, 103.952f)),
			new Teleport("48", new Vector3(-2.194f, 4334.911f, 33.684f)),
			new Teleport("49", new Vector3(1337.210f, 4307.336f, 38.138f)),
			new Teleport("50", new Vector3(444.633f, 5571.729f, 781.190f)),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport50UFOMenu()
	{
		return
		[
			new Teleport("1", new Vector3(338.332f, -2761.779f, 43.702f)),
			new Teleport("2", new Vector3(634.114f, -3233.189f, -15.123f)),
			new Teleport("3", new Vector3(1590.641f, -2810.470f, 4.422f)),
			new Teleport("4", new Vector3(1133.690f, -2605.180f, 15.963f)),
			new Teleport("5", new Vector3(370.095f, -2116.917f, 17.185f)),
			new Teleport("6", new Vector3(1741.791f, -1618.868f, 112.687f)),
			new Teleport("7", new Vector3(287.590f, -1444.361f, 46.510f)),
			new Teleport("8", new Vector3(17.406f, -1213.046f, 29.381f)),
			new Teleport("9", new Vector3(-1217.219f, -3495.788f, 14.067f)),
			new Teleport("10", new Vector3(-900.503f, -1165.183f, 32.750f)),
			new Teleport("11", new Vector3(1231.866f, -1102.129f, 35.431f)),
			new Teleport("12", new Vector3(81.204f, 813.934f, 214.291f)),
			new Teleport("13", new Vector3(-1907.653f, 1388.440f, 218.972f)),
			new Teleport("14", new Vector3(469.533f, -730.888f, 27.387f)),
			new Teleport("15", new Vector3(202.701f, -569.391f, 129.090f)),
			new Teleport("16", new Vector3(159.313f, -564.052f, 22.014f)),
			new Teleport("17", new Vector3(-1182.398f, -525.183f, 40.746f)),
			new Teleport("18", new Vector3(-227.975f, -236.526f, 50.140f)),
			new Teleport("19", new Vector3(-407.877f, -151.913f, 64.555f)),
			new Teleport("20", new Vector3(-1175.336f, -65.565f, 45.650f)),
			new Teleport("21", new Vector3(1684.332f, 40.518f, 154.029f)),
			new Teleport("22", new Vector3(1965.964f, 555.911f, 161.387f)),
			new Teleport("23", new Vector3(22.599f, 638.663f, 190.699f)),
			new Teleport("24", new Vector3(2901.438f, 796.311f, 4.306f)),
			new Teleport("25", new Vector3(-1529.846f, 871.687f, 181.641f)),
			new Teleport("26", new Vector3(-404.478f, 1100.972f, 332.534f)),
			new Teleport("27", new Vector3(-2809.209f, 1449.781f, 100.928f)),
			new Teleport("28", new Vector3(3143.261f, 2185.279f, -4.648f)),
			new Teleport("29", new Vector3(815.816f, 1851.004f, 121.146f)),
			new Teleport("30", new Vector3(-1944.299f, 1941.143f, 163.824f)),
			new Teleport("31", new Vector3(-1434.087f, 2138.124f, 28.485f)),
			new Teleport("32", new Vector3(1367.621f, 2180.819f, 97.699f)),
			new Teleport("33", new Vector3(172.010f, 2220.121f, 90.786f)),
			new Teleport("34", new Vector3(889.562f, 2869.724f, 56.279f)),
			new Teleport("35", new Vector3(1963.538f, 2922.751f, 58.675f)),
			new Teleport("36", new Vector3(-390.387f, 2963.150f, 19.303f)),
			new Teleport("37", new Vector3(71.446f, 3279.186f, 31.366f)),
			new Teleport("38", new Vector3(1924.256f, 3471.143f, 51.320f)),
			new Teleport("39", new Vector3(-583.169f, 3580.533f, 267.288f)),
			new Teleport("40", new Vector3(2517.336f, 3789.192f, 54.696f)),
			new Teleport("41", new Vector3(1485.680f, 3855.822f, 23.853f)),
			new Teleport("42", new Vector3(-528.898f, 4441.187f, 32.915f)),
			new Teleport("43", new Vector3(3820.771f, 4441.913f, 2.808f)),
			new Teleport("44", new Vector3(-1943.037f, 4585.045f, 47.652f)),
			new Teleport("45", new Vector3(2438.055f, 4779.997f, 34.492f)),
			new Teleport("46", new Vector3(-1441.422f, 5414.840f, 24.185f)),
			new Teleport("47", new Vector3(2196.500f, 5599.306f, 53.698f)),
			new Teleport("48", new Vector3(-503.291f, 5665.727f, 49.884f)),
			new Teleport("49", new Vector3(-380.976f, 6086.973f, 39.615f)),
			new Teleport("50", new Vector3(440.839f, 6459.701f, 28.743f)),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport50MonkeyMenu()
	{
		return
		[
			new Teleport("1", new Vector3(2544.579f, 394.264f, 108.617f)),
			new Teleport("2", new Vector3(1121.041f, -1274.365f, 20.711f)),
			new Teleport("3", new Vector3(1150.290f, -666.602f, 57.437f)),
			new Teleport("4", new Vector3(562.752f, -551.621f, 24.787f)),
			new Teleport("5", new Vector3(282.127f, -475.694f, 35.250f)),
			new Teleport("6", new Vector3(590.399f, 138.907f, 104.251f)),
			new Teleport("7", new Vector3(344.199f, 345.152f, 105.201f)),
			new Teleport("8", new Vector3(87.612f, 212.760f, 118.051f)),
			new Teleport("9", new Vector3(-146.593f, 232.823f, 94.958f)),
			new Teleport("10", new Vector3(-468.567f, -18.203f, 52.472f)),
			new Teleport("11", new Vector3(-939.940f, 334.612f, 71.597f)),
			new Teleport("12", new Vector3(-1038.093f, -159.355f, 38.148f)),
			new Teleport("13", new Vector3(-1372.172f, -525.472f, 30.360f)),
			new Teleport("14", new Vector3(-1708.268f, -263.162f, 51.963f)),
			new Teleport("15", new Vector3(-1677.144f, 172.902f, 62.212f)),
			new Teleport("16", new Vector3(-423.425f, 1090.882f, 332.533f)),
			new Teleport("17", new Vector3(2397.568f, 3141.287f, 48.159f)),
			new Teleport("18", new Vector3(3416.488f, 3775.770f, 33.845f)),
			new Teleport("19", new Vector3(1728.871f, 4780.575f, 41.889f)),
			new Teleport("20", new Vector3(1671.892f, 4975.986f, 42.313f)),
			new Teleport("21", new Vector3(161.932f, 6661.580f, 31.370f)),
			new Teleport("22", new Vector3(157.842f, -1169.140f, 29.331f)),
			new Teleport("23", new Vector3(-250.166f, 6234.235f, 31.490f)),
			new Teleport("24", new Vector3(-1984.348f, 4523.288f, 18.240f)),
			new Teleport("25", new Vector3(355.308f, 3395.087f, 36.403f)),
			new Teleport("26", new Vector3(893.949f, 3616.522f, 32.824f)),
			new Teleport("27", new Vector3(1512.979f, 3568.668f, 38.736f)),
			new Teleport("28", new Vector3(1912.320f, 3734.368f, 32.591f)),
			new Teleport("29", new Vector3(555.383f, 2804.899f, 42.263f)),
			new Teleport("30", new Vector3(-1102.720f, 2726.518f, 18.800f)),
			new Teleport("31", new Vector3(-1938.541f, -407.115f, 38.536f)),
			new Teleport("32", new Vector3(-1827.645f, -1267.716f, 8.618f)),
			new Teleport("33", new Vector3(-1379.388f, -901.921f, 12.474f)),
			new Teleport("34", new Vector3(-1282.444f, -1615.288f, 4.093f)),
			new Teleport("35", new Vector3(-1380.635f, -360.847f, 42.202f)),
			new Teleport("36", new Vector3(-498.057f, -456.549f, 32.432f)),
			new Teleport("37", new Vector3(-955.442f, -774.275f, 16.449f)),
			new Teleport("38", new Vector3(-814.803f, -1256.932f, 5.611f)),
			new Teleport("39", new Vector3(-464.798f, -1449.395f, 20.740f)),
			new Teleport("40", new Vector3(-1169.210f, -2034.670f, 13.424f)),
			new Teleport("41", new Vector3(-807.093f, -2750.236f, 13.942f)),
			new Teleport("42", new Vector3(-344.645f, -2275.369f, 7.608f)),
			new Teleport("43", new Vector3(249.855f, -3313.322f, 5.790f)),
			new Teleport("44", new Vector3(1242.720f, -3318.158f, 6.029f)),
			new Teleport("45", new Vector3(1572.861f, -2130.246f, 77.561f)),
			new Teleport("46", new Vector3(756.839f, -1857.722f, 49.292f)),
			new Teleport("47", new Vector3(-94.951f, -744.190f, 37.436f)),
			new Teleport("48", new Vector3(204.611f, -2029.215f, 18.275f)),
			new Teleport("49", new Vector3(473.342f, -1472.637f, 35.091f)),
			new Teleport("50", new Vector3(151.102f, -1186.161f, 31.320f)),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport27CactusMenu()
	{
		return
		[
			new Teleport("1", new Vector3(1328.583f, -607.034f, 74.508f)),
			new Teleport("2", new Vector3(1422.989f, -2615.264f, 47.779f)),
			new Teleport("3", new Vector3(-563.629f, -2481.061f, -17.189f)),
			new Teleport("4", new Vector3(-320.367f, -1652.291f, 31.849f)),
			new Teleport("5", new Vector3(-1162.365f, -1998.343f, 13.247f)),
			new Teleport("6", new Vector3(-1334.917f, -1066.365f, 12.591f)),
			new Teleport("7", new Vector3(-1845.693f, -1257.988f, -23.040f)),
			new Teleport("8", new Vector3(-94.765f, 321.992f, 142.835f)),
			new Teleport("9", new Vector3(437.636f, 782.727f, 193.241f)),
			new Teleport("10", new Vector3(-116.108f, 1428.394f, 294.490f)),
			new Teleport("11", new Vector3(-1038.720f, 881.173f, 162.099f)),
			new Teleport("12", new Vector3(-1615.821f, 2072.709f, 78.071f)),
			new Teleport("13", new Vector3(-2873.429f, 2593.548f, -11.039f)),
			new Teleport("14", new Vector3(- 2001.754f, 3519.026f, 57.070f)),
			new Teleport("15", new Vector3(- 529.781f, 4188.246f, 192.756f)),
			new Teleport("16", new Vector3(87.124f, 4316.454f, 21.371f)),
			new Teleport("17", new Vector3(- 1002.579f, 4499.720f, 158.042f)),
			new Teleport("18", new Vector3(502.215f, 5506.009f, 774.611f)),
			new Teleport("19", new Vector3(- 780.295f, 6620.090f, -19.124f)),
			new Teleport("20", new Vector3(142.315f, 6866.061f, 28.408f)),
			new Teleport("21", new Vector3(1483.049f, 6029.155f, 311.870f)),
			new Teleport("22", new Vector3(2592.171f, 6156.809f, 166.152f)),
			new Teleport("23", new Vector3(4165.172f, 3570.439f, -47.958f)),
			new Teleport("24", new Vector3(2347.416f, 2551.110f, 46.668f)),
			new Teleport("25", new Vector3(513.781f, 3010.229f, 40.799f)),
			new Teleport("26", new Vector3(1306.229f, 2105.450f, 83.048f)),
			new Teleport("27", new Vector3(3336.353f, -274.804f, 5.026f)),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport11PackageMenu()
	{
		return [];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport10Leaflets()
	{
		return
		[
			new Teleport("", new Vector3(502.016f, 5604.236f, 797.910f)),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport30NuclearWaste()
	{
		return [];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport30Submarine()
	{
		return [];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport13Parachuting()
	{
		return [];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport50FlyCar()
	{
		return [];
	}

	private ExecuteItem[] GetOrCreatePlayerTeleport50Bridge()
	{
		return [];
	}

	private ExecuteItem[] GetOrCreateAddCashMenu()
	{
		return
		[
			new AddCash("给麦克增加一万", 0, 10000),
			new AddCash("给麦克增加一百万", 0, 1000000),
			new AddCash("给富兰克林增加一万", 1, 10000),
			new AddCash("给富兰克林增加一百万", 1, 1000000),
			new AddCash("给崔佛增加一万", 2, 10000),
			new AddCash("给崔佛增加一百万", 2, 1000000),
		];
	}

	private ExecuteItem[] GetOrCreateWantedMenu()
	{
		return
		[
			new ClearWanted("清除通缉等级"),
			new ModifyWantedLevel("增加1颗星", 1),
			new ModifyWantedLevel("减少1颗星", -1),
			new NeverWanted("不再受通缉"),
			new PoliceIgnore("警察忽视玩家"),
			new EveryOneIgnorePlayer("所有人忽视玩家"),
		];
	}

	private ExecuteItem[] GetOrCreateSpawnPedMenu()
	{
		return
		[
			new SpawnEnemy("生成敌人"),
			new SubMenu("生成动物", GetOrCreatePlayerSpawnAnimalMenu),
			new SubMenu("生成男人", GetOrCreatePlayerSpawnMaleMenu),
			new SubMenu("生成女人", GetOrCreatePlayerSpawnFemalMenu),
			new SubMenu("生成医生", GetOrCreatePlayerSpawnMedicMenu),
			new SubMenu("生成警察", GetOrCreatePlayerSpawnCopMenu),
			new SubMenu("生成军人", GetOrCreatePlayerSpawnArmyMenu),
			new SubMenu("生成消防员", GetOrCreatePlayerSpawnFiremanMenu),
			new SubMenu("生成国安局特工", GetOrCreatePlayerSpawnSwatMenu),
			new SubMenu("生成主角", GetOrCreatePlayerSpawnPlayerMenu),
		];
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnAnimalMenu()
	{
		var items = new ExecuteItem[Animals.Length];
		var index = 0;
		for (var i = 0; i < Animals.Length; i++)
		{
			items[index++] = new SpawnPed(Animals[i].Name, Animals[i], PedType.ANIMAL);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnMaleMenu()
	{
		var items = new ExecuteItem[Male.Length];
		var index = 0;
		for (var i = 0; i < Male.Length; i++)
		{
			items[index++] = new SpawnPed(Male[i].Name, Male[i], PedType.CIVMALE);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnFemalMenu()
	{
		var items = new ExecuteItem[Femal.Length];
		var index = 0;
		for (var i = 0; i < Femal.Length; i++)
		{
			items[index++] = new SpawnPed(Femal[i].Name, Femal[i], PedType.CIVFEMALE);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnMedicMenu()
	{
		var items = new ExecuteItem[Medic.Length];
		var index = 0;
		for (var i = 0; i < Medic.Length; i++)
		{
			items[index++] = new SpawnPed(Medic[i].Name, Medic[i], PedType.MEDIC);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnCopMenu()
	{
		var items = new ExecuteItem[Cop.Length];
		var index = 0;
		for (var i = 0; i < Cop.Length; i++)
		{
			items[index++] = new SpawnPed(Cop[i].Name, Cop[i], PedType.COP);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnArmyMenu()
	{
		var items = new ExecuteItem[Army.Length];
		var index = 0;
		for (var i = 0; i < Army.Length; i++)
		{
			items[index++] = new SpawnPed(Army[i].Name, Army[i], PedType.ARMY);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnFiremanMenu()
	{
		var items = new ExecuteItem[Fireman.Length];
		var index = 0;
		for (var i = 0; i < Fireman.Length; i++)
		{
			items[index++] = new SpawnPed(Fireman[i].Name, Fireman[i], PedType.FIREMAN);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnSwatMenu()
	{
		var items = new ExecuteItem[Swat.Length];
		var index = 0;
		for (var i = 0; i < Swat.Length; i++)
		{
			items[index++] = new SpawnPed(Swat[i].Name, Swat[i], PedType.SWAT);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreatePlayerSpawnPlayerMenu()
	{
		var items = new ExecuteItem[Player0.Length + Player1.Length + Player2.Length];
		var index = 0;
		for (var i = 0; i < Player0.Length; i++)
		{
			items[index++] = new SpawnPed(Player0[i].Name, Player0[i], PedType.PLAYER_0);
		}
		for (var i = 0; i < Player1.Length; i++)
		{
			items[index++] = new SpawnPed(Player1[i].Name, Player1[i], PedType.PLAYER_1);
		}
		for (var i = 0; i < Player2.Length; i++)
		{
			items[index++] = new SpawnPed(Player2[i].Name, Player2[i], PedType.PLAYER_2);
		}
		return items;
	}

}

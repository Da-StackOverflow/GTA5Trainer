using ScriptUI;
using static Vehicle.VehicleResources;

namespace Vehicle;

public class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Vehicle OnInit");
		_controller.MainMenu.AddItem(new SubMenu("车辆系统", GetOrCreateVehicleMenu));
	}

	private ExecuteItem[] GetOrCreateSpawnCarMenu()
	{
		var items = new ExecuteItem[Car.Length];
		var index = 0;
		for (var i = 0; i < Car.Length; i++)
		{
			items[index++] = new SpawnCar(Car[i].Name, Car[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnHelicopterMenu()
	{
		var items = new ExecuteItem[Helicopter.Length];
		var index = 0;
		for (var i = 0; i < Helicopter.Length; i++)
		{
			items[index++] = new SpawnCar(Helicopter[i].Name, Helicopter[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnBikeMenu()
	{
		var items = new ExecuteItem[Bike.Length];
		var index = 0;
		for (var i = 0; i < Bike.Length; i++)
		{
			items[index++] = new SpawnCar(Bike[i].Name, Bike[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnPlaneMenu()
	{
		var items = new ExecuteItem[Plane.Length];
		var index = 0;
		for (var i = 0; i < Plane.Length; i++)
		{
			items[index++] = new SpawnCar(Plane[i].Name, Plane[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnAmphibiousAutomobileMenu()
	{
		var items = new ExecuteItem[AmphibiousAutomobile.Length];
		var index = 0;
		for (var i = 0; i < AmphibiousAutomobile.Length; i++)
		{
			items[index++] = new SpawnCar(AmphibiousAutomobile[i].Name, AmphibiousAutomobile[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnTrailerMenu()
	{
		var items = new ExecuteItem[Trailer.Length];
		var index = 0;
		for (var i = 0; i < Trailer.Length; i++)
		{
			items[index++] = new SpawnCar(Trailer[i].Name, Trailer[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnSubmarineMenu()
	{
		var items = new ExecuteItem[Submarine.Length];
		var index = 0;
		for (var i = 0; i < Submarine.Length; i++)
		{
			items[index++] = new SpawnCar(Submarine[i].Name, Submarine[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnQuadbikeMenu()
	{
		var items = new ExecuteItem[Quadbike.Length];
		var index = 0;
		for (var i = 0; i < Quadbike.Length; i++)
		{
			items[index++] = new SpawnCar(Quadbike[i].Name, Quadbike[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnAmphibiousQuadbikeMenu()
	{
		var items = new ExecuteItem[AmphibiousQuadbike.Length];
		var index = 0;
		for (var i = 0; i < AmphibiousQuadbike.Length; i++)
		{
			items[index++] = new SpawnCar(AmphibiousQuadbike[i].Name, AmphibiousQuadbike[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnBlimpMenu()
	{
		var items = new ExecuteItem[Blimp.Length];
		var index = 0;
		for (var i = 0; i < Blimp.Length; i++)
		{
			items[index++] = new SpawnCar(Blimp[i].Name, Blimp[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnBicycleMenu()
	{
		var items = new ExecuteItem[Bicycle.Length];
		var index = 0;
		for (var i = 0; i < Bicycle.Length; i++)
		{
			items[index++] = new SpawnCar(Bicycle[i].Name, Bicycle[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnTrainMenu()
	{
		var items = new ExecuteItem[Train.Length];
		var index = 0;
		for (var i = 0; i < Train.Length; i++)
		{
			items[index++] = new SpawnCar(Train[i].Name, Train[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnBoatMenu()
	{
		var items = new ExecuteItem[Boat.Length];
		var index = 0;
		for (var i = 0; i < Boat.Length; i++)
		{
			items[index++] = new SpawnCar(Boat[i].Name, Boat[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnSubmarinecarMenu()
	{
		var items = new ExecuteItem[Submarinecar.Length];
		var index = 0;
		for (var i = 0; i < Submarinecar.Length; i++)
		{
			items[index++] = new SpawnCar(Submarinecar[i].Name, Submarinecar[i]);
		}
		return items;
	}

	private ExecuteItem[] GetOrCreateSpawnVehicleMenu()
	{
		return
		[
			new SetSpawnCarAndWarpInFlag("设置生成车辆后立即进入到车里"),
			new SubMenu("生成潜水车", GetOrCreateSpawnSubmarinecarMenu),
			new SubMenu("生成汽车", GetOrCreateSpawnCarMenu),
			new SubMenu("生成直升机", GetOrCreateSpawnHelicopterMenu),
			new SubMenu("生成摩托车", GetOrCreateSpawnBikeMenu),
			new SubMenu("生成飞机", GetOrCreateSpawnPlaneMenu),
			new SubMenu("生成船", GetOrCreateSpawnBoatMenu),
			new SubMenu("生成水陆两栖车", GetOrCreateSpawnAmphibiousAutomobileMenu),
			new SubMenu("生成拖车", GetOrCreateSpawnTrailerMenu),
			new SubMenu("生成潜水艇", GetOrCreateSpawnSubmarineMenu),
			new SubMenu("生成四轮摩托车", GetOrCreateSpawnQuadbikeMenu),
			new SubMenu("生成水陆四轮摩托车", GetOrCreateSpawnAmphibiousQuadbikeMenu),
			new SubMenu("生成飞艇", GetOrCreateSpawnBlimpMenu),
			new SubMenu("生成自行车", GetOrCreateSpawnBicycleMenu),
			new SubMenu("生成火车", GetOrCreateSpawnTrainMenu),
		];
	}

	private ExecuteItem[] GetOrCreateVehicleMenu()
	{
		return
		[
			new SubMenu("生成车辆", GetOrCreateSpawnVehicleMenu),
			new GetInCar("进入瞄准的载具"),
			new RandomPaintCar("改变车辆颜色"),
			new MaxUpgradeCar("快速改车"),
			new FixCar("修理车辆"),
			new SafeBelt("安全带"),
			new InvincibleCar("车辆无敌"),
			new InvincibleWheel("防弹车轮"),
			new SetSpeed("车辆加速"),
			new VehicleRockets("车载火箭炮"),
		];
	}
}

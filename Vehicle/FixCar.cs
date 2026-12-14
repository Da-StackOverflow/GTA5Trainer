using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle;

[Trigger]
internal sealed partial class FixCar
{
	[On]
	private void Execute()
	{
		if (IS_PED_IN_ANY_VEHICLE(PlayerPed, true))
		{
			SET_VEHICLE_FIXED(GET_VEHICLE_PED_IS_USING(PlayerPed));
			return;
		}
		SetTips("请先进入车辆");
	}
}

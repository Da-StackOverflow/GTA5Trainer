using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class Teleport
{
	[Arg]
	private Vector3 _coords;

	[On]
	private void Execute()
	{
		int e = PlayerPed;
		if (IS_PED_IN_ANY_VEHICLE(e, true))
		{
			e = GET_VEHICLE_PED_IS_USING(e);
		}

		SET_ENTITY_COORDS_NO_OFFSET(e, _coords.X, _coords.Y, _coords.Z, false, false, true);
		Wait(0);
		SetTips("成功传送");
	}
}

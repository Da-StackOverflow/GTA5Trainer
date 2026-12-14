using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class GetTeleportCurrentCords
{
	[On]
	private void Execute()
	{
		int e = PlayerPed;
		if (IS_PED_IN_ANY_VEHICLE(e, true))
		{
			e = GET_VEHICLE_PED_IS_USING(e);
		}
		Vector3 coords = GET_ENTITY_COORDS(e, true);
		SetTips(coords.ToString(), 10000);
		Log.Info($"menu.AddItem(new Teleport(\"\", new Vector3({coords})));");
	}
}

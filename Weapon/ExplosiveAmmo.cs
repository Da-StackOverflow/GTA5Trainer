using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Update]
internal sealed partial class ExplosiveAmmo
{
	[Pending]
	private void Tick()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_EXPLOSIVE_AMMO_THIS_FRAME(PlayerID);
		}
	}
}

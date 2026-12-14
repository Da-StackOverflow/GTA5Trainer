using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Update]
internal sealed partial class ExplosiveMelee
{
	[Pending]
	private void Tick()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_EXPLOSIVE_MELEE_THIS_FRAME(PlayerID);
		}
	}
}

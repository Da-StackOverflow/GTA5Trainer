using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;


[Trigger]
internal sealed partial class DropCurrentWeapon
{
	[On]
	private unsafe void Execute()
	{
		uint weaponHash = 0;
		if (GET_CURRENT_PED_WEAPON(PlayerPed, &weaponHash, true))
		{
			REMOVE_WEAPON_FROM_PED(PlayerPed, weaponHash);
		}
	}
}

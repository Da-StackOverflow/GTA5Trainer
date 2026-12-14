using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Trigger]
internal sealed partial class GetWeapon
{
	[Arg]
	private readonly ItemInfo _weaponInfo;

	[On]
	private void Execute()
	{
		GIVE_WEAPON_TO_PED(PlayerPed, GET_HASH_KEY(_weaponInfo.HashKey), 9999, false, true);
	}
}

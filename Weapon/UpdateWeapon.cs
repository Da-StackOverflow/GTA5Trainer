using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Trigger]
internal sealed partial class UpdateWeapon
{
	public ItemInfo ComponentInfo { get; set; }

	[On]
	private unsafe void Execute()
	{
		uint weaponHash = 0;
		if (GET_CURRENT_PED_WEAPON(PlayerPed, &weaponHash, true))
		{
			GIVE_WEAPON_COMPONENT_TO_PED(PlayerPed, weaponHash, GET_HASH_KEY(ComponentInfo.HashKey));
		}
	}
}

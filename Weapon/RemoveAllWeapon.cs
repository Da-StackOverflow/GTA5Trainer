using ScriptUI;
using static ScriptUI.Functions;

namespace Weapon;

[Trigger]
internal sealed partial class RemoveAllWeapon
{
	[On]
	private void Execute()
	{
		REMOVE_ALL_PED_WEAPONS(PlayerPed, false);
	}
}

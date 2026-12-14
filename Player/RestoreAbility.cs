using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal partial class RestoreAbility
{
	[On]
	private void Execute()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SPECIAL_ABILITY_CHARGE_LARGE(PlayerID, true, true, 1);
		}
	}
}

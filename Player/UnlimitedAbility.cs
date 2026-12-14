using ScriptUI;
using System;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class UnlimitedAbility
{
	[Pending]
	private void Tick()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SPECIAL_ABILITY_CHARGE_LARGE(PlayerID, true, true, 1);
		}
	}
}

using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class PlayerInvincible
{
	[On]
	private void Activate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_PLAYER_INVINCIBLE(PlayerID, true);
		}
	}

	[Pending]
	private void Tick()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_PLAYER_INVINCIBLE(PlayerID, true);
		}
	}

	[Off]
	private void Deactivate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_PLAYER_INVINCIBLE(PlayerID, false);
		}
	}
}


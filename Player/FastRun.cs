using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class FastRun
{
	private int _lastPlayerPed = -1;

	[On]
	private void Activate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_RUN_SPRINT_MULTIPLIER_FOR_PLAYER(PlayerID, 1.49f);
			_lastPlayerPed = PlayerPed;
		}
	}

	[Pending]
	private void Tick()
	{
		if (_lastPlayerPed == PlayerPed)
		{
			return;
		}
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_RUN_SPRINT_MULTIPLIER_FOR_PLAYER(PlayerID, 1.49f);
			_lastPlayerPed = PlayerPed;
		}
	}

	[Off]
	private void Deactivate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_RUN_SPRINT_MULTIPLIER_FOR_PLAYER(PlayerID, 1.0f);
		}
		_lastPlayerPed = -1;
	}
}

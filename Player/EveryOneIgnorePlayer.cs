using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class EveryOneIgnorePlayer
{
	private int _lastPlayerPed = -1;

	[On]
	private void Activate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_EVERYONE_IGNORE_PLAYER(PlayerID, true);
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
			SET_EVERYONE_IGNORE_PLAYER(PlayerID, true);
			_lastPlayerPed = PlayerPed;
		}
	}

	[Off]
	private void Deactivate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_EVERYONE_IGNORE_PLAYER(PlayerID, false);
		}
		_lastPlayerPed = -1;
	}
}

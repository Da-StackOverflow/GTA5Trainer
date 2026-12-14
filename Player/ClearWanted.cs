using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class ClearWanted
{
	[On]
	private void Execute()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			CLEAR_PLAYER_WANTED_LEVEL(PlayerID);
		}
	}
}

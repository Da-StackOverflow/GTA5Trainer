using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class NeverWanted
{
	[Pending]
	private void Tick()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			CLEAR_PLAYER_WANTED_LEVEL(PlayerID);
		}
		for (int i = 1; i <= 46; i++)
		{
			SUPPRESS_CRIME_THIS_FRAME(PlayerID, i);
		}
	}
}

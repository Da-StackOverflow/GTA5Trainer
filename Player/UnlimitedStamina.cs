using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class UnlimitedStamina
{
	[Pending]
	private void Tick()
	{
		RESET_PLAYER_STAMINA(PlayerID);
	}
}

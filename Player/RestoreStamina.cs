using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class RestoreStamina
{
	[On]
	private void Execute()
	{
		RESET_PLAYER_STAMINA(PlayerID);
	}
}

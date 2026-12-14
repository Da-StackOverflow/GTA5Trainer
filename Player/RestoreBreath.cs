using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class RestoreBreath
{
	[On]
	private void Execute()
	{
		SET_PLAYER_UNDERWATER_BREATH_PERCENT_REMAINING(PlayerID, 100.0f);
	}
}

using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class UnlimitedBreath
{
	[Pending]
	private void Tick()
	{
		SET_PLAYER_UNDERWATER_BREATH_PERCENT_REMAINING(PlayerID, 100.0f);
	}
}

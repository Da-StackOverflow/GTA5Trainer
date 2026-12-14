using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class SuperJump
{
	[Pending]
	private void Tick()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_SUPER_JUMP_THIS_FRAME(PlayerID);
		}
	}
}

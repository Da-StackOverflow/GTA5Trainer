using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Update]
internal sealed partial class HideHud
{
	[Pending]
	private void Tick()
	{
		HIDE_HUD_AND_RADAR_THIS_FRAME();
	}
}

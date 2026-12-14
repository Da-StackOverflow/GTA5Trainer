using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class FallBackSkin
{
	[On]
	private void Execute()
	{
		SET_PED_DEFAULT_COMPONENT_VARIATION(PlayerPed);
		GlobalValue.SetBoolValue("Player.ChangeSkin.ChangedSkin", false);
	}
}

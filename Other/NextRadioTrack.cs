using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Trigger]
internal sealed partial class NextRadioTrack
{
	[On]
	private void Execute()
	{
		if (DOES_ENTITY_EXIST(PlayerPed) && IS_PED_IN_ANY_VEHICLE(PlayerPed, false))
		{
			SKIP_RADIO_FORWARD();
		}
	}
}

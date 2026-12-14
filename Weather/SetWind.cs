using ScriptUI;
using static ScriptUI.Functions;

namespace Weather;

[Switch]
internal sealed partial class SetWind
{
	[On]
	private void Activate()
	{
		SET_WIND(1.0f);
		SET_WIND_SPEED(11.99f);
		SET_WIND_DIRECTION(GET_ENTITY_HEADING(PlayerPed));
	}

	[Off]
	private void Deactivate()
	{
		SET_WIND(0.0f);
		SET_WIND_SPEED(0.0f);
	}
}

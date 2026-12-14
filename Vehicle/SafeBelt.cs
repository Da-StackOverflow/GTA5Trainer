using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle;

[Update]
internal sealed partial class SafeBelt
{
	[Ctor]
	private void EnableByDefault()
	{
		IsActive = true;
	}

	[Pending]
	private void Tick()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.WillFlyThruWindscreen, false);
		}
	}

	[Off]
	private void Deactivate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.WillFlyThruWindscreen, true);
		}
	}
}

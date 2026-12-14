using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Update]
internal sealed partial class DisableHurttRagdoll
{
	[Pending]
	private void Tick()
	{

		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromVehicleImpact, true);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromBulletImpact, true);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromExplosions, true);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromFire, true);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromElectrocution, true);
		}
	}

	[Off]
	private void Deactivate()
	{
		if (DOES_ENTITY_EXIST(PlayerPed))
		{
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromVehicleImpact, false);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromBulletImpact, false);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromExplosions, false);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromFire, false);
			SET_PED_CONFIG_FLAG(PlayerPed, PedConfigFlags.DontActivateRagdollFromElectrocution, false);
		}
	}
}

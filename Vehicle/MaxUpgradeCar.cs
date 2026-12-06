using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle
{
	internal sealed class MaxUpgradeCar : TriggerItem
	{
		public MaxUpgradeCar(string caption) : base(caption)
		{
		}

		private static bool EnsureNetworkControl(int veh)
		{
			if (!NETWORK_GET_ENTITY_IS_NETWORKED(veh))
			{
				return true;
			}

			if (NETWORK_HAS_CONTROL_OF_ENTITY(veh))
			{
				return true;
			}

			for (int i = 0; i < 30; i++)
			{
				NETWORK_REQUEST_CONTROL_OF_ENTITY(veh);
				if (NETWORK_HAS_CONTROL_OF_ENTITY(veh))
				{
					return true;
				}
				Wait(0);
			}
			return NETWORK_HAS_CONTROL_OF_ENTITY(veh);
		}

		protected override void OnExecute()
		{
			if (!IS_PED_IN_ANY_VEHICLE(PlayerPed, true))
			{
				SetTips("请先进入车辆");
				return;
			}

			int veh = GET_VEHICLE_PED_IS_USING(PlayerPed);
			if (!EnsureNetworkControl(veh))
			{
				SetTips("无法获取车辆控制权");
				return;
			}

			SET_VEHICLE_MOD_KIT(veh, 0);

			// Skip horn (14) — last index is often a novelty horn.
			for (int modType = 0; modType <= 49; modType++)
			{
				if (modType == 14)
				{
					continue;
				}

				int count = GET_NUM_VEHICLE_MODS(veh, modType);
				if (count > 0)
				{
					bool customTires = modType == 23 || modType == 24;
					SET_VEHICLE_MOD(veh, modType, count - 1, customTires);
				}
			}

			TOGGLE_VEHICLE_MOD(veh, 18, true); // turbo
			TOGGLE_VEHICLE_MOD(veh, 20, true); // tire smoke
			TOGGLE_VEHICLE_MOD(veh, 22, true); // xenon
			SET_VEHICLE_TYRES_CAN_BURST(veh, false);
			SET_VEHICLE_WHEELS_CAN_BREAK(veh, false);

			SET_VEHICLE_WINDOW_TINT(veh, 1);
			SET_VEHICLE_TYRE_SMOKE_COLOR(veh, 0, 0, 0);
			SET_VEHICLE_DIRT_LEVEL(veh, 0.0f);
			SET_VEHICLE_FIXED(veh);

			SET_VEHICLE_NEON_COLOUR(veh, 0, 150, 255);
			for (int i = 0; i < 4; i++)
			{
				SET_VEHICLE_NEON_ENABLED(veh, i, true);
			}

			int liveryCount = GET_VEHICLE_LIVERY_COUNT(veh);
			if (liveryCount > 1)
			{
				SET_VEHICLE_LIVERY(veh, liveryCount - 1);
			}

			int ownerHash = unchecked((int)NETWORK_HASH_FROM_PLAYER_HANDLE(PlayerID));
			DECOR_SET_INT(veh, "Veh_Modded_By_Player", ownerHash);

			SetTips("已快速满改");
		}
	}
}

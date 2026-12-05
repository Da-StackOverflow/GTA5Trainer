using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle
{
	internal sealed class SpawnCar : TriggerItem
	{
		public SpawnCar(ItemInfo carInfo) : base(carInfo.Name)
		{
			_carInfo = carInfo;
		}
		private readonly ItemInfo _carInfo;

		private static unsafe void PrepareSpawnedVehicle(int veh, uint model)
		{
			// Menyoo uses (false, true): keeps MP cars around without script-host quirks.
			SET_ENTITY_AS_MISSION_ENTITY(veh, false, true);
			SET_VEHICLE_HAS_BEEN_OWNED_BY_PLAYER(veh, true);
			SET_VEHICLE_IS_STOLEN(veh, false);
			SET_VEHICLE_NEEDS_TO_BE_HOTWIRED(veh, false);
			SET_VEHICLE_IS_CONSIDERED_BY_PLAYER(veh, true);
			SET_VEHICLE_ENGINE_ON(veh, true, true, false);
			SET_VEHICLE_DOORS_LOCKED(veh, 1);
			SET_VEHICLE_DOORS_LOCKED_FOR_PLAYER(veh, PlayerID, false);

			int ownerHash = unchecked((int)NETWORK_HASH_FROM_PLAYER_HANDLE(PlayerID));
			DECOR_SET_INT(veh, "Player_Vehicle", ownerHash);
			DECOR_SET_INT(veh, "Veh_Modded_By_Player", ownerHash);

			// Aircraft: only bit 10 — MPBitset=-1 breaks Hydra VTOL/horizontal switch.
			// Cars like Vigilante/Toreador: need the full offline mask or Online kicks you out.
			if (IS_THIS_MODEL_A_PLANE(model) || IS_THIS_MODEL_A_HELI(model))
			{
				int mpBitset = 0;
				if (DECOR_EXIST_ON(veh, "MPBitset"))
				{
					mpBitset = DECOR_GET_INT(veh, "MPBitset");
				}
				SET_BIT(&mpBitset, 10);
				DECOR_SET_INT(veh, "MPBitset", mpBitset);
			}
			else
			{
				DECOR_SET_INT(veh, "MPBitset", -1);
			}

			if (NETWORK_GET_ENTITY_IS_NETWORKED(veh))
			{
				NETWORK_REQUEST_CONTROL_OF_ENTITY(veh);
				int netId = VEH_TO_NET(veh);
				SET_NETWORK_ID_EXISTS_ON_ALL_MACHINES(netId, true);
				SET_NETWORK_ID_CAN_MIGRATE(netId, true);
			}
		}

		protected unsafe override void OnExecute()
		{
			uint model = GET_HASH_KEY(_carInfo.HashKey);
			if (IS_MODEL_IN_CDIMAGE(model) && IS_MODEL_A_VEHICLE(model))
			{
				REQUEST_MODEL(model);
				while (!HAS_MODEL_LOADED(model))
				{
					Wait(0);
				}
				Vector3 coords = GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed, 0.0f, 5.0f, 0.0f);
				float heading = GET_ENTITY_HEADING(PlayerPed);
				int veh = CREATE_VEHICLE(model, coords.X, coords.Y, coords.Z, heading, true, false, false);
				PrepareSpawnedVehicle(veh, model);

				if (!IS_THIS_MODEL_A_PLANE(model) && !IS_THIS_MODEL_A_HELI(model))
				{
					SET_VEHICLE_ON_GROUND_PROPERLY(veh, 5.0f);
				}
				SET_ENTITY_HEADING(veh, heading);

				if (GlobalValue.GetBoolValue("Vehicle.SetSpawnCarAndWarpInFlag.WrapInWhenCarSpawned"))
				{
					SET_PED_INTO_VEHICLE(PlayerPed, veh, -1);
				}

				Wait(0);
				SET_MODEL_AS_NO_LONGER_NEEDED(model);
			}
		}
	}
}

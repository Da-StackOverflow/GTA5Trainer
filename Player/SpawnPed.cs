using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class SpawnPed
{
	[Arg]
	private readonly ItemInfo _pedInfo;

	[Arg]
	private readonly PedType _pedType;

	[On]
	private unsafe void Execute()
	{
		uint model = GET_HASH_KEY(_pedInfo.HashKey);
		if (IS_MODEL_IN_CDIMAGE(model) && IS_MODEL_VALID(model))
		{
			REQUEST_MODEL(model);
			while (!HAS_MODEL_LOADED(model))
			{
				Wait(0);
			}
			Vector3 coords = GET_OFFSET_FROM_ENTITY_IN_WORLD_COORDS(PlayerPed, 0.0f, 5.0f, 0.0f);

			int ped = CREATE_PED(_pedType, model, coords.X, coords.Y, coords.Z, 0.0f, true, false);

			SET_ENTITY_HEADING(ped, GET_ENTITY_HEADING(PlayerPed));

			Wait(0);
			SET_MODEL_AS_NO_LONGER_NEEDED(model);
			SET_PED_AS_NO_LONGER_NEEDED(&ped);
		}
	}
}

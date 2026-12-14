using ScriptUI;
using static ScriptUI.Functions;

namespace Vehicle;

[Switch]
internal sealed partial class SetSpawnCarAndWarpInFlag
{
	[On]
	private void Activate()
	{
		GlobalValue.SetBoolValue("Vehicle.SetSpawnCarAndWarpInFlag.WrapInWhenCarSpawned", true);
	}

	[Off]
	private void Deactivate()
	{
		GlobalValue.SetBoolValue("Vehicle.SetSpawnCarAndWarpInFlag.WrapInWhenCarSpawned", false);
	}
}

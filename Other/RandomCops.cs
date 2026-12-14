using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Switch]
internal sealed partial class RandomCops
{
	[On]
	private void Activate()
	{
		if (CAN_CREATE_RANDOM_COPS())
		{
			SET_CREATE_RANDOM_COPS(true);
		}
	}

	[Off]
	private void Deactivate()
	{
		SET_CREATE_RANDOM_COPS(false);
	}
}

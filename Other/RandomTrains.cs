using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Switch]
internal sealed partial class RandomTrains
{
	[On]
	private void Activate()
	{
		SET_RANDOM_TRAINS(true);
	}

	[Off]
	private void Deactivate()
	{
		SET_RANDOM_TRAINS(false);
	}
}

using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Switch]
internal sealed partial class RandomBoats
{
	[On]
	private void Activate()
	{
		SET_RANDOM_BOATS(true);
	}

	[Off]
	private void Deactivate()
	{
		SET_RANDOM_BOATS(false);
	}
}

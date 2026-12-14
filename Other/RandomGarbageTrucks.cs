using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Switch]
internal sealed partial class RandomGarbageTrucks
{
	[On]
	private void Activate()
	{
		SET_GARBAGE_TRUCKS(true);
	}

	[Off]
	private void Deactivate()
	{
		SET_GARBAGE_TRUCKS(false);
	}
}

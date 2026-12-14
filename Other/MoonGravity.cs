using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Switch]
internal sealed partial class MoonGravity
{
	[On]
	private void Activate()
	{
		SET_GRAVITY_LEVEL(2);
	}

	[Off]
	private void Deactivate()
	{
		SET_GRAVITY_LEVEL(0);
	}
}

using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Switch]
internal sealed partial class BigMiniMap
{
	[On]
	private void Activate()
	{
		SET_BIGMAP_ACTIVE(true, false);
	}

	[Off]
	private void Deactivate()
	{
		SET_BIGMAP_ACTIVE(false, false);
	}
}

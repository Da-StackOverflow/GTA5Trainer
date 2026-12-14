using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Trigger]
internal sealed partial class TimeModify
{
	[Arg]
	private readonly int _hour;

	[On]
	private void Execute()
	{
		int h = GET_CLOCK_HOURS();
		h += _hour;
		h += 24;
		h %= 24;
		int m = GET_CLOCK_MINUTES();
		SET_CLOCK_TIME(h, m, 0);
		SetTips($"{h:D2}:{m:D2}");
	}
}

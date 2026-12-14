using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Update]
internal sealed partial class TimeSynced
{
	[Pending]
	private void Tick()
	{
		var now = System.DateTime.Now;
		SET_CLOCK_TIME(now.Hour, now.Minute, now.Second);
	}
}

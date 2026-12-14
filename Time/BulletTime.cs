using ScriptUI;
using static ScriptUI.Functions;

namespace Time;

[Update]
internal sealed partial class BulletTime
{
	[Arg]
	private readonly float _timeScale;

	[On]
	private void Activate()
	{
		SET_TIME_SCALE(_timeScale);
		GlobalValue.SetFloatValue("Time.BulletTime", _timeScale);
	}

	[Off]
	private void Deactivate()
	{
		SET_TIME_SCALE(1.0f);
		GlobalValue.DeleteFloatValue("Time.BulletTime");
	}

	[Pending]
	private void Tick()
	{
		var scale = GlobalValue.GetFloatValue("Time.BulletTime", 1.0f);
		if(scale != _timeScale)
		{
			IsActive = false;
		}
	}
}

using ScriptUI;
using static ScriptUI.Functions;

namespace Other;

[Trigger]
internal partial class AchieveAllAchievements
{
	[On]
	private void Execute()
	{
		for (int i = 1; i <= 77; i++)
		{
			if (!HAS_ACHIEVEMENT_BEEN_PASSED(i))
			{
				GIVE_ACHIEVEMENT_TO_PLAYER(i);
			}
		}
	}
}

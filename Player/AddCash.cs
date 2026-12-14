using ScriptUI;
using static ScriptUI.Functions;

namespace Player;

[Trigger]
internal sealed partial class AddCash
{
	[Arg]
	private readonly int _player;

	[Arg]
	private readonly int _cash;

	[On]
	private void Execute()
	{
		switch (_player)
		{
			case 0:
			{
				SetCash("SP0_TOTAL_CASH");
				break;
			}
			case 1:
			{
				SetCash("SP1_TOTAL_CASH");
				break;
			}
			case 2:
			{
				SetCash("SP2_TOTAL_CASH");
				break;
			}
		}

	}
	private unsafe void SetCash(string hashKey)
	{
		uint hash = GET_HASH_KEY(hashKey);
		int val;
		STAT_GET_INT(hash, &val, -1);
		val += _cash;
		STAT_SET_INT(hash, val, true);
	}
}

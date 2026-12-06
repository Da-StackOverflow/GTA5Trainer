using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed class MaxPlayerStats : TriggerItem
	{
		private static readonly string[] Skills =
		{
			"SPECIAL_ABILITY",
			"SPECIAL_ABILITY_UNLOCKED",
			"STAMINA",
			"SHOOTING_ABILITY",
			"STRENGTH",
			"STEALTH_ABILITY",
			"FLYING_ABILITY",
			"WHEELIE_ABILITY",
			"LUNG_CAPACITY",
		};

		private static bool _progressRaised;

		public MaxPlayerStats(string caption) : base(caption)
		{
		}

		protected override void OnExecute()
		{
			if (!_progressRaised)
			{
				RaiseProgress();
				_progressRaised = true;
			}
			for (int player = 0; player < 3; player++)
			{
				// 轮盘按潜水总秒数 / 30 计算。这个记录是总秒数，不是日期。
				uint underwater = GET_HASH_KEY("SP" + player + "_TIME_UNDERWATER");
				STAT_SET_INT(underwater, 10000000, true);
				STAT_INCREMENT(underwater, 10000000f);
			}
			ApplySkills();
			Save();
			SetTips("技能轮盘已设为满级");
		}

		private static void ApplySkills()
		{
			for (int player = 0; player < 3; player++)
			{
				for (int i = 0; i < Skills.Length; i++)
				{
					STAT_SET_INT(GET_HASH_KEY("SP" + player + "_" + Skills[i]), 100, true);
				}
			}
		}

		// 暂停菜单的轮盘按这些记录计算，不看直接写入的技能值。
		private static void RaiseProgress()
		{
			for (int player = 0; player < 3; player++)
			{
				string prefix = "SP" + player + "_";
				RaiseFloat(prefix + "DIST_RUNNING", 30000f);
				RaiseFloat(prefix + "DIST_WALK_ST", 6000f);
				RaiseInt(prefix + "UNARMED_HITS", 3000);
				RaiseInt(prefix + "NUMBER_NEAR_MISS", 6000);
				RaiseInt(prefix + "PLANE_LANDINGS", 120);
				RaiseInt(prefix + "KILLS_STEALTH", 200);
				RaiseInt(prefix + "HITS_MISSION", 5000);
				RaiseHits(prefix);
			}
		}

		private static unsafe void RaiseHits(string prefix)
		{
			uint missionHash = GET_HASH_KEY(prefix + "HITS_MISSION");
			uint pedHash = GET_HASH_KEY(prefix + "HITS_PEDS_VEHICLES");
			int mission = 0;
			int peds = 0;
			STAT_GET_INT(missionHash, &mission, -1);
			STAT_GET_INT(pedHash, &peds, -1);
			int needed = mission + 8000;
			if (peds < needed)
			{
				STAT_SET_INT(pedHash, needed, true);
			}
		}

		private static unsafe void RaiseFloat(string stat, float add)
		{
			uint hash = GET_HASH_KEY(stat);
			float value = 0f;
			STAT_GET_FLOAT(hash, &value, unchecked((uint)-1));
			STAT_SET_FLOAT(hash, value + add, true);
		}

		private static unsafe void RaiseInt(string stat, int add)
		{
			uint hash = GET_HASH_KEY(stat);
			int value = 0;
			STAT_GET_INT(hash, &value, -1);
			STAT_SET_INT(hash, value + add, true);
		}

		private static void Save()
		{
			if (!STAT_SAVE_PENDING() && !STAT_SAVE_PENDING_OR_REQUESTED())
			{
				STAT_SAVE(0, false, 3, false);
			}
		}
	}
}

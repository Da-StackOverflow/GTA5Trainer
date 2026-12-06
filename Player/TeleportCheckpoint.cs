using System;
using ScriptUI;
using static ScriptUI.Functions;

namespace Player
{
	internal sealed class TeleportCheckpoint : TriggerItem
	{
		private const int SpriteStandard = 1;
		private const int SpriteRaceFinish = 38;
		private const int SpriteDollar = 108;
		private const int SpriteOffRoadFinish = 127;
		private const int SpriteCrateDrop = 306;

		public TeleportCheckpoint(string caption) : base(caption)
		{
		}

		protected unsafe override void OnExecute()
		{
			if (!TryGetCheckpointCoord(out Vector3 coords))
			{
				SetTips("没有找到任务或赛车检查点");
				return;
			}

			coords = MoveToward(coords, GET_ENTITY_COORDS(PlayerPed, true), 4.0f);

			int e = PlayerPed;
			if (IS_PED_IN_ANY_VEHICLE(e, true))
			{
				e = GET_VEHICLE_PED_IS_USING(e);
			}

			if (Math.Abs(coords.Z) < 0.01f)
			{
				bool groundFound = false;
				var length = PlayerResources.GroundCheckHeight.Length;
				for (int i = 0; i < length; i++)
				{
					SET_ENTITY_COORDS_NO_OFFSET(e, coords.X, coords.Y, PlayerResources.GroundCheckHeight[i], false, false, true);
					Wait(100);
					if (GET_GROUND_Z_FOR_3D_COORD(coords.X, coords.Y, PlayerResources.GroundCheckHeight[i], &coords.Z, false, false))
					{
						groundFound = true;
						coords.Z += 1.0f;
						break;
					}
				}

				if (!groundFound)
				{
					coords.Z = 1000.0f;
					GIVE_WEAPON_TO_PED(PlayerPed, 0xFBAB5776, 1, false, false);
				}
			}
			else
			{
				coords.Z += 1.0f;
			}

			SET_ENTITY_COORDS_NO_OFFSET(e, coords.X, coords.Y, coords.Z, false, false, true);
			Wait(0);
			SetTips("成功传送");
		}

		// 圆标是当前检查点，旗帜是终点。先找圆标，避免赛车直接跳到终点。
		private static bool TryGetCheckpointCoord(out Vector3 coords)
		{
			if (TryFind(SpriteStandard, BlipMatch.Objective, out coords))
			{
				return true;
			}
			if (TryFind(SpriteDollar, BlipMatch.Objective, out coords))
			{
				return true;
			}
			if (TryFind(SpriteCrateDrop, BlipMatch.Any, out coords))
			{
				return true;
			}
			if (TryFind(SpriteRaceFinish, BlipMatch.RaceFinish, out coords))
			{
				return true;
			}
			if (TryFind(SpriteOffRoadFinish, BlipMatch.RaceFinish, out coords))
			{
				return true;
			}
			return false;
		}

		private enum BlipMatch
		{
			Objective,
			RaceFinish,
			Any,
		}

		private const int MaxBlips = 24;
		private const float MovingBlipDistance = 1.0f;

		private static bool IsMatch(int blip, BlipMatch match)
		{
			int type = GET_BLIP_INFO_ID_TYPE(blip);
			// 1 载具、2 行人、3 物体。对手标记挂在车上，检查点是坐标。
			if (type == 1 || type == 2 || type == 3)
			{
				return false;
			}

			int color = GET_BLIP_COLOUR(blip);
			bool route = DOES_BLIP_HAVE_GPS_ROUTE(blip);
			switch (match)
			{
				case BlipMatch.Objective:
					if (color == 5 || color == 60 || color == 66)
					{
						return true;
					}
					return (color == 0 || color == 2 || color == 3) && route;
				case BlipMatch.RaceFinish:
					return color == 0 || route;
				default:
					return true;
			}
		}

		private static Vector3 MoveToward(Vector3 coords, Vector3 target, float distance)
		{
			float dx = target.X - coords.X;
			float dy = target.Y - coords.Y;
			float dz = target.Z - coords.Z;
			float dist = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
			if (dist <= distance + 2.0f || dist < 0.01f)
			{
				return coords;
			}

			float scale = distance / dist;
			return new Vector3(coords.X + dx * scale, coords.Y + dy * scale, coords.Z + dz * scale);
		}

		private static Vector3 ReadBlipCoord(int blip)
		{
			Vector3 blipCoord = GET_BLIP_COORDS(blip);
			if (blipCoord.X == 0.0f && blipCoord.Y == 0.0f && blipCoord.Z == 0.0f)
			{
				blipCoord = GET_BLIP_INFO_ID_COORD(blip);
			}
			return blipCoord;
		}

		private static void GetTravelForward(out Vector3 forward)
		{
			int entity = PlayerPed;
			if (IS_PED_IN_ANY_VEHICLE(entity, true))
			{
				entity = GET_VEHICLE_PED_IS_USING(entity);
			}

			Vector3 velocity = GET_ENTITY_SPEED_VECTOR(entity, false);
			float speed = (float)Math.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y + velocity.Z * velocity.Z);
			if (speed > 3.0f)
			{
				forward = new Vector3(velocity.X / speed, velocity.Y / speed, velocity.Z / speed);
				return;
			}

			forward = GET_ENTITY_FORWARD_VECTOR(entity);
		}

		private static bool IsBehind(Vector3 player, Vector3 forward, Vector3 coord)
		{
			float dx = coord.X - player.X;
			float dy = coord.Y - player.Y;
			float dz = coord.Z - player.Z;
			float dist = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
			if (dist < 0.01f)
			{
				return false;
			}

			float dot = (dx * forward.X + dy * forward.Y + dz * forward.Z) / dist;
			return dot < -0.35f;
		}

		private static bool TryFind(int sprite, BlipMatch match, out Vector3 coords)
		{
			coords = new Vector3();
			int[] blips = new int[MaxBlips];
			int count = 0;

			for (int blip = GET_FIRST_BLIP_INFO_ID(sprite); DOES_BLIP_EXIST(blip); blip = GET_NEXT_BLIP_INFO_ID(sprite))
			{
				if (!IsMatch(blip, match))
				{
					continue;
				}

				if (count >= MaxBlips)
				{
					break;
				}

				blips[count] = blip;
				count++;
			}

			if (count == 0)
			{
				return false;
			}

			// 对手标记会跟着车移动，检查点不会。隔一小段时间丢掉移动中的标记。
			if (match == BlipMatch.Objective)
			{
				Vector3[] before = new Vector3[count];
				for (int i = 0; i < count; i++)
				{
					before[i] = ReadBlipCoord(blips[i]);
				}

				Wait(200);

				int write = 0;
				for (int i = 0; i < count; i++)
				{
					if (!DOES_BLIP_EXIST(blips[i]))
					{
						continue;
					}

					Vector3 after = ReadBlipCoord(blips[i]);
					if (VDIST(before[i].X, before[i].Y, before[i].Z, after.X, after.Y, after.Z) > MovingBlipDistance)
					{
						continue;
					}

					blips[write] = blips[i];
					write++;
				}
				count = write;
			}

			if (count == 0)
			{
				return false;
			}

			bool found = false;
			bool foundNotBehind = false;
			float bestDist = float.MaxValue;
			Vector3 player = GET_ENTITY_COORDS(PlayerPed, true);
			GetTravelForward(out Vector3 forward);

			for (int i = 0; i < count; i++)
			{
				int blip = blips[i];
				Vector3 blipCoord = ReadBlipCoord(blip);
				bool behind = IsBehind(player, forward, blipCoord);
				float z = Math.Abs(blipCoord.Z) < 0.01f ? player.Z : blipCoord.Z;
				float dist = VDIST(player.X, player.Y, player.Z, blipCoord.X, blipCoord.Y, z);
				// 有不在身后的检查点时，只在那些点里选最近的，避免跳过当前检查点。
				bool better;
				if (!behind && !foundNotBehind)
				{
					better = true;
				}
				else if (behind && foundNotBehind)
				{
					better = false;
				}
				else
				{
					better = !found || dist < bestDist;
				}

				if (!better)
				{
					continue;
				}

				found = true;
				foundNotBehind = !behind;
				bestDist = dist;
				coords = blipCoord;
			}

			return found;
		}
	}
}

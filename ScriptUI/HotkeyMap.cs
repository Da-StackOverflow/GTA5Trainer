using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ScriptUI
{
	internal static class HotkeyMap
	{
		private const string FileName = "GTA5TrainerHotkeys.txt";
		// 子域 ApplicationBase 就是 GTA5Trainer 脚本目录，和 TrainerScript 放在一起。
		private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);

		private static readonly Dictionary<string, uint> Saved = [];
		private static readonly Dictionary<uint, ExecuteItem> ByKey = [];
		private static bool _loaded;

		internal static void Restore(ExecuteItem item)
		{
			EnsureLoaded();
			if (item.HasStorage && Saved.TryGetValue(item.StorageId, out uint key))
			{
				Bind(item, (KeyCode)key, false);
			}
		}

		internal static ExecuteItem Find(KeyCode key)
		{
			ByKey.TryGetValue((uint)key, out ExecuteItem item);
			return item;
		}

		internal static void Bind(ExecuteItem item, KeyCode key, bool save)
		{
			uint id = (uint)key;
			if (item.Hotkey is KeyCode old)
			{
				ByKey.Remove((uint)old);
			}
			if (ByKey.TryGetValue(id, out ExecuteItem other) && !ReferenceEquals(other, item))
			{
				other.AssignHotkey(null);
				if (other.HasStorage)
				{
					Saved.Remove(other.StorageId);
				}
			}
			item.AssignHotkey(key);
			ByKey[id] = item;
			if (item.HasStorage)
			{
				Saved[item.StorageId] = id;
			}
			if (save)
			{
				Write();
			}
		}

		internal static void Unbind(ExecuteItem item, bool save)
		{
			if (item.Hotkey is KeyCode old)
			{
				ByKey.Remove((uint)old);
			}
			item.AssignHotkey(null);
			if (item.HasStorage)
			{
				Saved.Remove(item.StorageId);
			}
			if (save)
			{
				Write();
			}
		}

		internal static string KeyName(KeyCode key)
		{
			uint value = (uint)key;
			if (value >= (uint)KeyCode.F1 && value <= (uint)KeyCode.F12)
			{
				return "F" + (value - (uint)KeyCode.F1 + 1);
			}
			if (value >= (uint)KeyCode.Num0 && value <= (uint)KeyCode.Num9)
			{
				return "N" + (value - (uint)KeyCode.Num0);
			}
			if (value >= (uint)KeyCode.A && value <= (uint)KeyCode.Z)
			{
				return ((char)value).ToString();
			}
			if (value >= (uint)KeyCode._0 && value <= (uint)KeyCode._9)
			{
				return ((char)value).ToString();
			}
			switch (key)
			{
				case KeyCode.Space: return "空格";
				case KeyCode.Tab: return "Tab";
				case KeyCode.Esc: return "Esc";
				case KeyCode.Return: return "回车";
				case KeyCode.Shift: return "Shift";
				case KeyCode.Ctrl: return "Ctrl";
				case KeyCode.Back: return "退格";
				case KeyCode.Del: return "Del";
				case KeyCode.Ins: return "Ins";
				case KeyCode.Home: return "Home";
				case KeyCode.End: return "End";
				case KeyCode.Left: return "左";
				case KeyCode.Up: return "上";
				case KeyCode.Right: return "右";
				case KeyCode.Down: return "下";
				case KeyCode.Mul: return "N*";
				case KeyCode.Add: return "N+";
				case KeyCode.Sub: return "N-";
				case KeyCode.Div: return "N/";
				case KeyCode.Dot: return "N.";
				case KeyCode.NumLock: return "Num";
				default: return value.ToString();
			}
		}

		private static void MoveLegacyFile()
		{
			string legacy = Path.GetFullPath(FileName);
			if (string.Equals(legacy, Path.GetFullPath(FilePath), StringComparison.OrdinalIgnoreCase) || !File.Exists(legacy) || File.Exists(FilePath))
			{
				return;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
			File.Copy(legacy, FilePath, false);
			File.Delete(legacy);
		}

		private static void EnsureLoaded()
		{
			if (_loaded)
			{
				return;
			}
			_loaded = true;
			try
			{
				MoveLegacyFile();
				if (!File.Exists(FilePath))
				{
					return;
				}
				string[] lines = File.ReadAllLines(FilePath, Encoding.UTF8);
				for (int i = 0; i < lines.Length; i++)
				{
					string line = lines[i];
					if (line.Length == 0)
					{
						continue;
					}
					string[] parts = line.Split('\t');
					if (parts.Length < 3 || !uint.TryParse(parts[parts.Length - 1], out uint key))
					{
						continue;
					}
					string id = string.Join("\t", parts, 0, parts.Length - 1);
					Saved[id] = key;
				}
			}
			catch (Exception e)
			{
				Log.Error(e.ToString());
			}
		}

		private static void Write()
		{
			try
			{
				var text = new StringBuilder();
				foreach (KeyValuePair<string, uint> pair in Saved)
				{
					text.Append(pair.Key);
					text.Append('\t');
					text.Append(pair.Value);
					text.Append('\n');
				}
				File.WriteAllText(FilePath, text.ToString(), Encoding.UTF8);
			}
			catch (Exception e)
			{
				Log.Error(e.ToString());
			}
		}
	}
}

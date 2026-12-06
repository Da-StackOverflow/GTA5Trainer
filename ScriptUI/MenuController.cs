using Bridge;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace ScriptUI
{
	public sealed class MenuController : AController
	{
		private readonly Stack<AMenu> _menuStack = [];
		private readonly Dictionary<string, AMenu> _menuList = [];
		private readonly List<IUpdate> _updateList = [];
		private long _nextCanInputTime;
		private long _statusTextMaxTicks;
		private readonly byte[] _statusTextBytes = new byte[256];

		private static MenuController _instance;
		internal static MenuController Instance { get => _instance; }

		private readonly Menu _mainMenu;
		public Menu MainMenu => _mainMenu;
		private bool _menusReady;
		private bool _hotkeyHintShown;
		private bool _num7WasDown;
		private bool _num7PressedLatch;
		private bool _swallowNum7;
		private ExecuteItem _rebindItem;
		private KeyCode? _rebindKey;
		private readonly Queue<ExecuteItem> _hotkeyQueue = [];
		private readonly object _hotkeyGate = new();

		private MenuController()
		{
			_instance = this;
			_nextCanInputTime = 0;
			_statusTextMaxTicks = 0;
			_mainMenu = new Menu("内置修改器 by Da");
		}

		~MenuController()
		{
			OnRelease(false);
		}

		public override void Dispose()
		{
			OnRelease(true);
		}

		private bool _isDisposed = false;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void OnRelease(bool isDisposeCall)
		{
			if (_isDisposed)
			{
				return;
			}
			Native.Release();
			if (isDisposeCall)
			{
				GC.SuppressFinalize(this);
			}
			_isDisposed = true;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void PushMenu(AMenu menu)
		{
			if (menu is not null)
			{
				_menuStack.Push(menu);
				menu.SetDirty();
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void PopMenu()
		{
			_menuStack.Pop();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Register(AMenu menu)
		{
			if (_menuList.ContainsKey(menu.Caption.Text))
			{
				Log.Error($"Menu {menu.Caption.Text} already exists!");
			}
			_menuList[menu.Caption.Text] = menu;
			if(menu is IUpdate update)
			{
				_updateList.Add(update);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool TryGetMenu<T>(string caption, out T menu) where T : AMenu
		{
			var result = _menuList.TryGetValue(caption, out var m);
			if (result)
			{
				menu = m as T;
			}
			else {
				menu = null;
			}
			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public AMenu GetShowingMenu()
		{
			return _menuStack.Count > 0 ? _menuStack.Peek() : null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetTips(string text, long ms = 3000)
		{
			var count = System.Text.Encoding.UTF8.GetBytes(text, 0, text.Length, _statusTextBytes, 0);
			if(count < _statusTextBytes.Length)
			{
				_statusTextBytes[count] = 0;
			}
			else
			{
				_statusTextBytes[_statusTextBytes.Length - 1] = 0;
			}
			_statusTextMaxTicks = Time.Now + ms;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe void DrawTips()
		{
			if (Time.Now < _statusTextMaxTicks)
			{
				Functions.SET_TEXT_FONT(0);
				Functions.SET_TEXT_SCALE(0.0f, 0.5f);
				Functions.SET_TEXT_COLOR(255, 255, 255, 255);
				Functions.SET_TEXT_OUTLINE();
				Functions.BEGIN_TEXT_COMMAND_DISPLAY_TEXT("STRING");
				Functions.SET_TEXT_CENTRE(false);
				Functions.SET_TEXT_JUSTIFICATION(0);
				fixed (byte* ptr = _statusTextBytes)
				{
					Functions.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME(ptr);
				}
				Functions.END_TEXT_COMMAND_DISPLAY_TEXT(0.5f, 0.5f);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SetInputWaitTime(long ms)
		{
			if (ms <= 0)
			{
				return;
			}
			_nextCanInputTime = Time.Now + ms;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool IsInputIsOnWait()
		{
			return _nextCanInputTime > Time.Now;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ProcessUI()
		{
			GetShowingMenu()?.OnDraw();
			DrawTips();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ProcessInput()
		{
			bool num7Down = Input.IsKeyDown(KeyCode.Num7);
			if (num7Down && !_num7WasDown)
			{
				_num7PressedLatch = true;
			}
			_num7WasDown = num7Down;

			if (_rebindItem != null)
			{
				if (_rebindKey is KeyCode key)
				{
					FinishRebind(key);
				}
				return;
			}

			if (IsInputIsOnWait())
			{
				return;
			}

			if (Input.MenuSwitchPressed())
			{
				if (_menuStack.Count == 0)
				{
					PushMenu(_mainMenu);
					if (!_hotkeyHintShown)
					{
						_hotkeyHintShown = true;
						SetTips("选中功能后按小键盘7设置快捷键");
					}
				}
				else
				{
					_menuStack.Clear();
				}
				SetInputWaitTime(300);
				return;
			}

			var menu = GetShowingMenu();
			if (menu is null)
			{
				_num7PressedLatch = false;
				return;
			}
			if (_num7PressedLatch)
			{
				_num7PressedLatch = false;
				StartRebind(menu);
				return;
			}
			var waitTime = ExcuteInput(menu);
			SetInputWaitTime(waitTime);
		}

		private void StartRebind(AMenu menu)
		{
			ExecuteItem item = menu.GetSelectedItem();
			if (item is null)
			{
				SetTips("当前没有功能");
				SetInputWaitTime(200);
				return;
			}
			_rebindItem = item;
			_rebindKey = null;
			_num7PressedLatch = false;
			_swallowNum7 = true;
			SetTips("请按快捷键，小键盘0取消，再按小键盘7清除");
			SetInputWaitTime(200);
		}

		private void FinishRebind(KeyCode key)
		{
			ExecuteItem item = _rebindItem;
			_rebindItem = null;
			_rebindKey = null;
			_num7PressedLatch = false;
			_swallowNum7 = false;
			SetInputWaitTime(200);
			if (key == KeyCode.Num0)
			{
				SetTips("已取消");
				return;
			}
			if (key == KeyCode.Num7)
			{
				HotkeyMap.Unbind(item, true);
				SetTips("已清除快捷键");
				return;
			}
			if (key == KeyCode.F5)
			{
				SetTips("F5 用于开关菜单");
				SetInputWaitTime(300);
				return;
			}
			ExecuteItem other = HotkeyMap.Find(key);
			HotkeyMap.Bind(item, key, true);
			string name = HotkeyMap.KeyName(key);
			if (other != null && !ReferenceEquals(other, item))
			{
				SetTips($"已绑定 {name}，并取消了{other.Text}");
			}
			else
			{
				SetTips($"已绑定 {name}");
			}
		}

		private void EnsureAllMenus()
		{
			if (_menusReady)
			{
				return;
			}
			_menusReady = true;
			var queue = new Queue<Menu>();
			var seen = new HashSet<string>();
			queue.Enqueue(_mainMenu);
			while (queue.Count > 0)
			{
				Menu menu = queue.Dequeue();
				if (!seen.Add(menu.Caption.Text))
				{
					continue;
				}
				menu.CollectChildMenus(queue);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private int ExcuteInput(AMenu menu)
		{
			if (Input.IsAccept())
			{
				menu.OnInput(KeyCode.Return);
				return 100;
			}
			if (Input.IsBack())
			{
				PopMenu();
				GetShowingMenu()?.SetDirty();
				return 100;
			}
			if (Input.IsUp())
			{
				menu.OnInput(KeyCode.Up);
				return 100;
			}
			if (Input.IsDown())
			{
				menu.OnInput(KeyCode.Down);
				return 100;
			}
			if (Input.IsLeft())
			{
				menu.OnInput(KeyCode.Left);
				return 100;
			}
			if (Input.IsRight())
			{
				menu.OnInput(KeyCode.Right);
				return 100;
			}
			return 50;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void ProcessScript()
		{
			var length = _updateList.Count;
			for (int i = 0; i < length; i++)
			{
				_updateList[i].Update();
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected override void Update()
		{
			if (_isReload)
			{
				SetTips("脚本重载成功!");
				_isReload = false;
			}
			EnsureAllMenus();
			RunHotkeys();
			ProcessUI();
			ProcessInput();
			ProcessScript();
		}

		private void RunHotkeys()
		{
			while (true)
			{
				ExecuteItem item;
				lock (_hotkeyGate)
				{
					if (_hotkeyQueue.Count == 0)
					{
						return;
					}
					item = _hotkeyQueue.Dequeue();
				}
				item.Execute();
			}
		}

		private void EnqueueHotkey(ExecuteItem item)
		{
			lock (_hotkeyGate)
			{
				if (_hotkeyQueue.Count < 4)
				{
					_hotkeyQueue.Enqueue(item);
				}
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected override void OnInput(uint key, bool isUpNow)
		{
			if (isUpNow)
			{
				Input.OnKeyUp(key);
				if (key == (uint)KeyCode.Num7)
				{
					_swallowNum7 = false;
				}
				return;
			}

			bool wasDown = key < 255 && Input.IsKeyDown((KeyCode)key);
			Input.OnKeyDown(key);
			if (wasDown)
			{
				return;
			}
			if (_rebindItem != null)
			{
				if (_swallowNum7 && key == (uint)KeyCode.Num7)
				{
					return;
				}
				if (_rebindKey is null)
				{
					_rebindKey = (KeyCode)key;
				}
				return;
			}
			if (GetShowingMenu() is null)
			{
				ExecuteItem item = HotkeyMap.Find((KeyCode)key);
				if (item != null)
				{
					EnqueueHotkey(item);
				}
			}
		}
	}
}

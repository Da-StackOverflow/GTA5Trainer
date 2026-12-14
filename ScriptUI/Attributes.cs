using System;

namespace ScriptUI;

/// <summary>
/// 代表TriggerItem的代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class TriggerAttribute : Attribute;

/// <summary>
/// 代表SwitchItem的代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class SwitchAttribute : Attribute;

/// <summary>
/// 代表UpdatableItem的代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class UpdateAttribute : Attribute;

/// <summary>
/// 代表MenuItem的 构造函数参数 代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
public class ArgAttribute : Attribute;

/// <summary>
/// 代表MenuItem的 构造函数 代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class CtorAttribute : Attribute;

/// <summary>
/// 代表TriggerItem、SwitchItem、UpdatableItem的 单次执行、开启触发 代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class OnAttribute : Attribute;

/// <summary>
/// 代表SwitchItem、UpdatableItem的 关闭触发 代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class OffAttribute : Attribute;

/// <summary>
/// 代表UpdatableItem的 每帧执行 代码生成标志
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class PendingAttribute : Attribute;
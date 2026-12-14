using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace CodeGenerator;

[Generator]
public sealed class ScriptUIItemGenerator : IIncrementalGenerator
{
    private const string TriggerAttr = "ScriptUI.TriggerAttribute";
    private const string SwitchAttr = "ScriptUI.SwitchAttribute";
    private const string UpdateAttr = "ScriptUI.UpdateAttribute";
    private const string ArgAttr = "ScriptUI.ArgAttribute";
    private const string CtorAttr = "ScriptUI.CtorAttribute";
    private const string OnAttr = "ScriptUI.OnAttribute";
    private const string OffAttr = "ScriptUI.OffAttribute";
    private const string PendingAttr = "ScriptUI.PendingAttribute";

    private static readonly DiagnosticDescriptor MustBePartial = new(
        id: "SUI001",
        title: "ScriptUI item class must be partial",
        messageFormat: "Class '{0}' marked with [{1}] must be declared as partial",
        category: "ScriptUI",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "TriggerAttribute, SwitchAttribute, and UpdateAttribute require a partial class so the generator can emit the base type and lifecycle overrides.");

    private static readonly DiagnosticDescriptor LifecycleMustBeParameterless = new(
        id: "SUI002",
        title: "ScriptUI lifecycle method must be parameterless",
        messageFormat: "Method '{0}' marked with [{1}] must have no parameters (return values are allowed)",
        category: "ScriptUI",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "CtorAttribute, OnAttribute, OffAttribute, and PendingAttribute methods are invoked by generated code with no arguments.");

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<INamedTypeSymbol> trigger = ClassesWithAttribute(context, TriggerAttr);
        IncrementalValuesProvider<INamedTypeSymbol> switchItems = ClassesWithAttribute(context, SwitchAttr);
        IncrementalValuesProvider<INamedTypeSymbol> update = ClassesWithAttribute(context, UpdateAttr);

        context.RegisterSourceOutput(trigger, (spc, symbol) => Emit(spc, symbol, ItemKind.Trigger));
        context.RegisterSourceOutput(switchItems, (spc, symbol) => Emit(spc, symbol, ItemKind.Switch));
        context.RegisterSourceOutput(update, (spc, symbol) => Emit(spc, symbol, ItemKind.Update));
    }

    private static IncrementalValuesProvider<INamedTypeSymbol> ClassesWithAttribute(
        IncrementalGeneratorInitializationContext context,
        string attributeMetadataName)
    {
        return context.SyntaxProvider
            .ForAttributeWithMetadataName(
                attributeMetadataName,
                static (node, _) => node is ClassDeclarationSyntax,
                static (ctx, _) => ctx.TargetSymbol as INamedTypeSymbol)
            .Where(static s => s is not null)!;
    }

    private enum ItemKind
    {
        Trigger,
        Switch,
        Update
    }

    private static void Emit(SourceProductionContext context, INamedTypeSymbol symbol, ItemKind kind)
    {
        if (symbol == null)
        {
            return;
        }

        string attrName = kind switch
        {
            ItemKind.Trigger => "Trigger",
            ItemKind.Switch => "Switch",
            ItemKind.Update => "Update",
            _ => "Trigger"
        };

        if (!TryGetPartialClassLocation(symbol, out Location location))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                MustBePartial,
                location ?? symbol.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                attrName));
            return;
        }

        string baseType = kind switch
        {
            ItemKind.Trigger => "global::ScriptUI.TriggerItem",
            ItemKind.Switch => "global::ScriptUI.SwitchItem",
            ItemKind.Update => "global::ScriptUI.UpdateableItem",
            _ => "global::ScriptUI.TriggerItem"
        };

        ImmutableArray<ISymbol> members = symbol.GetMembers();
        List<(string FieldName, string ParamName, string TypeName)> args = new();
        List<string> ctorMethods = new();
        List<string> onMethods = new();
        List<string> offMethods = new();
        List<string> pendingMethods = new();
        bool unsafeOn = false;
        bool unsafeOff = false;
        bool unsafePending = false;
        bool hasLifecycleError = false;

        foreach (ISymbol member in members)
        {
            if (member is IFieldSymbol field && HasAttribute(field, ArgAttr))
            {
                args.Add((field.Name, ToParamName(field.Name), field.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));
            }
            else if (member is IPropertySymbol prop && HasAttribute(prop, ArgAttr))
            {
                args.Add((prop.Name, ToParamName(prop.Name), prop.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));
            }
            else if (member is IMethodSymbol method)
            {
                if (HasAttribute(method, CtorAttr)
                    && ValidateParameterless(context, method, "Ctor", ref hasLifecycleError))
                {
                    ctorMethods.Add(method.Name);
                }
                if (HasAttribute(method, OnAttr)
                    && ValidateParameterless(context, method, "On", ref hasLifecycleError))
                {
                    onMethods.Add(method.Name);
                    unsafeOn |= method.IsUnsafe();
                }
                if (HasAttribute(method, OffAttr)
                    && ValidateParameterless(context, method, "Off", ref hasLifecycleError))
                {
                    offMethods.Add(method.Name);
                    unsafeOff |= method.IsUnsafe();
                }
                if (HasAttribute(method, PendingAttr)
                    && ValidateParameterless(context, method, "Pending", ref hasLifecycleError))
                {
                    pendingMethods.Add(method.Name);
                    unsafePending |= method.IsUnsafe();
                }
            }
        }

        if (hasLifecycleError)
        {
            return;
        }

        string ns = symbol.ContainingNamespace.IsGlobalNamespace
            ? null
            : symbol.ContainingNamespace.ToDisplayString();
        string className = symbol.Name;
        string hintName = ns == null ? $"{className}.g.cs" : $"{ns}.{className}.g.cs";

        var sb = new StringBuilder();
        sb.AppendLine("// <auto-generated />");
        sb.AppendLine("#nullable disable");
        sb.AppendLine();
        if (ns != null)
        {
            sb.Append("namespace ").Append(ns).AppendLine(";");
            sb.AppendLine();
        }

        sb.Append("partial class ").Append(className).Append(" : ").Append(baseType).AppendLine();
        sb.AppendLine("{");

        // ctor
        sb.Append("    public ").Append(className).Append("(string caption");
        foreach (var arg in args)
        {
            sb.Append(", ").Append(arg.TypeName).Append(' ').Append(arg.ParamName);
        }
        sb.AppendLine(") : base(caption)");
        sb.AppendLine("    {");
        foreach (var arg in args)
        {
            sb.Append("        ").Append(arg.FieldName).Append(" = ").Append(arg.ParamName).AppendLine(";");
        }
        foreach (string ctor in ctorMethods)
        {
            sb.Append("        ").Append(ctor).AppendLine("();");
        }
        sb.AppendLine("    }");
        sb.AppendLine();

        switch (kind)
        {
            case ItemKind.Trigger:
                AppendOverride(sb, "OnExecute", onMethods, unsafeOn);
                break;
            case ItemKind.Switch:
                AppendOverride(sb, "OnActive", onMethods, unsafeOn);
                AppendOverride(sb, "OnInactive", offMethods, unsafeOff);
                break;
            case ItemKind.Update:
                if (onMethods.Count > 0)
                {
                    AppendOverride(sb, "OnActive", onMethods, unsafeOn);
                }
                if (offMethods.Count > 0)
                {
                    AppendOverride(sb, "OnInactive", offMethods, unsafeOff);
                }
                AppendOverride(sb, "OnUpdate", pendingMethods, unsafePending);
                break;
        }

        sb.AppendLine("}");

        context.AddSource(hintName, SourceText.From(sb.ToString(), Encoding.UTF8));
    }

    private static void AppendOverride(StringBuilder sb, string methodName, List<string> calls, bool isUnsafe)
    {
        sb.Append("    protected ");
        if (isUnsafe)
        {
            sb.Append("unsafe ");
        }
        sb.Append("override void ").Append(methodName).AppendLine("()");
        sb.AppendLine("    {");
        foreach (string call in calls)
        {
            sb.Append("        ").Append(call).AppendLine("();");
        }
        sb.AppendLine("    }");
        sb.AppendLine();
    }

    private static bool HasAttribute(ISymbol symbol, string metadataName)
    {
        foreach (AttributeData attr in symbol.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == metadataName)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Returns true when every user declaration of the class is partial.
    /// </summary>
    private static bool TryGetPartialClassLocation(INamedTypeSymbol symbol, out Location location)
    {
        location = null;
        bool anyDeclaration = false;
        bool allPartial = true;

        foreach (SyntaxReference reference in symbol.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax() is not ClassDeclarationSyntax syntax)
            {
                continue;
            }

            anyDeclaration = true;
            location ??= syntax.Identifier.GetLocation();
            if (!syntax.Modifiers.Any(m => m.IsKind(SyntaxKind.PartialKeyword)))
            {
                allPartial = false;
                location = syntax.Identifier.GetLocation();
            }
        }

        return anyDeclaration && allPartial;
    }

    private static bool ValidateParameterless(
        SourceProductionContext context,
        IMethodSymbol method,
        string attrName,
        ref bool hasError)
    {
        if (method.Parameters.Length == 0)
        {
            return true;
        }

        hasError = true;
        context.ReportDiagnostic(Diagnostic.Create(
            LifecycleMustBeParameterless,
            method.Locations.FirstOrDefault() ?? Location.None,
            method.Name,
            attrName));
        return false;
    }

    private static string ToParamName(string memberName)
    {
        string name = memberName.TrimStart('_');
        if (name.Length == 0)
        {
            return "arg";
        }
        if (char.IsUpper(name[0]))
        {
            name = char.ToLowerInvariant(name[0]) + name.Substring(1);
        }
        return name;
    }
}

internal static class MethodSymbolExtensions
{
    public static bool IsUnsafe(this IMethodSymbol method)
    {
        // Roslyn exposes unsafe via declaring syntax or return/ref types; check syntax refs.
        foreach (SyntaxReference reference in method.DeclaringSyntaxReferences)
        {
            if (reference.GetSyntax() is MethodDeclarationSyntax syntax
                && syntax.Modifiers.Any(m => m.IsKind(SyntaxKind.UnsafeKeyword)))
            {
                return true;
            }
        }
        return false;
    }
}

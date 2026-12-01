using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Generator;

[Generator]
public class DayListGenerator : IIncrementalGenerator
{
    private const string DayBaseAttribute = // lang=cs
    $$"""
      {{Common.Header}}
      #nullable enable
      namespace {{nameof(DayListGenerator)}};
      [global::System.AttributeUsage(System.AttributeTargets.Class)]
      [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
      [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
      [global::System.CodeDom.Compiler.GeneratedCode("{{ThisAssembly.Title}}", "{{ThisAssembly.Version}}")]
      public sealed class {{nameof(DayBaseAttribute)}} : global::System.Attribute
      {}
      #nullable restore
      """;

    private const string DayAttribute = // lang=cs
      $$"""
        {{Common.Header}}
        #nullable enable
        namespace {{nameof(DayListGenerator)}};
        [global::System.AttributeUsage(System.AttributeTargets.Class)]
        [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
        [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        [global::System.CodeDom.Compiler.GeneratedCode("{{ThisAssembly.Title}}", "{{ThisAssembly.Version}}")]
        public sealed class {{nameof(DayAttribute)}}(int day) : global::System.Attribute
        {
            public int Day { get; } = day;
        }
        #nullable restore
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx => ctx.AddSource(
            "DayBaseAttribute.g.cs",
            SourceText.From(DayBaseAttribute, Encoding.UTF8)
        ));
        context.RegisterPostInitializationOutput(ctx => ctx.AddSource(
            "DayAttribute.g.cs",
            SourceText.From(DayAttribute, Encoding.UTF8)
        ));

        var baseClass = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                $"{nameof(DayListGenerator)}.{nameof(DayBaseAttribute)}",
                predicate: static (node, _) => node is ClassDeclarationSyntax,
                transform: GetBaseClass
            )
            .Where(static c => c is not null)
            .Select(static (c, _) => c!)
            .Collect();

        var days = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                $"{nameof(DayListGenerator)}.{nameof(DayAttribute)}",
                predicate: static (node, _) => node is ClassDeclarationSyntax,
                transform: GetDayClass
            )
            .Where(static c => c is not null)
            .Select(static (c, _) => c!)
            .Collect();

        var combined = baseClass.Combine(days);

        context.RegisterSourceOutput(combined, static (ctx, data) =>
        {
            var (bases, days) = data;
            GenerateCode(ctx, bases, days);
        });
    }

    private static void GenerateCode(SourceProductionContext ctx, ImmutableArray<INamedTypeSymbol> bases, ImmutableArray<DayData> days)
    {
        if (bases is not [var baseClass])
        {
            throw new InvalidOperationException("There can be only one base class");
        }

        var baseName = baseClass.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        var sb = new StringBuilder();
        var numSb = new StringBuilder();

        foreach (var day in days)
        {
            var inherits = false;
            for (var current = day.Symbol.BaseType; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current, baseClass))
                {
                    inherits = true;
                    break;
                }
            }

            var fullName = day.Symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

            if (inherits)
            {
                sb.AppendLine($"""  ["{day.ClassName}"] = () => new {fullName}(),""");
                numSb.AppendLine($"""  ["{day.ClassName}"] = {day.Day},""");
            }
            else
            {
                sb.AppendLine($"    // Class {fullName} does not inherit from {baseName}");
                numSb.AppendLine($"    // Class {fullName} does not inherit from {baseName}");
            }
        }

        var code = // lang=cs
            $$"""
              {{Common.Header}}
              #nullable enable
              
              namespace {{nameof(DayListGenerator)}};
              
              [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
              [global::System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
              [global::System.CodeDom.Compiler.GeneratedCode("{{ThisAssembly.Title}}", "{{ThisAssembly.Version}}")]
              public static class DaysList
              {
                  public static global::System.Collections.Frozen.FrozenDictionary<string, global::System.Func<{{baseName}}>> Constructors = global::System.Collections.Frozen.FrozenDictionary.ToFrozenDictionary(new global::System.Collections.Generic.Dictionary<string, global::System.Func<{{baseName}}>>() {
                  {{sb}}
                  });
                  
                  public static global::System.Collections.Frozen.FrozenDictionary<string, int> Numbers = global::System.Collections.Frozen.FrozenDictionary.ToFrozenDictionary(new global::System.Collections.Generic.Dictionary<string, int>() {
                  {{numSb}}
                  });
              }
              #nullable restore
              """;

        ctx.AddSource("DaysList.g.cs", SourceText.From(code, Encoding.UTF8));
    }

    private static DayData? GetDayClass(GeneratorAttributeSyntaxContext ctx, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var attr = ctx.Attributes
            .SingleOrDefault(a => a.AttributeClass?.Name.ToString() == nameof(DayAttribute));

        if (attr is null || ctx.TargetSymbol is not INamedTypeSymbol type)
        {
            return null;
        }

        var name = ctx.TargetSymbol.Name;
        var day = attr.ConstructorArguments.First().Value as int?;

        return day is int d
            ? new(name, d, type)
            : null;
    }

    private static INamedTypeSymbol? GetBaseClass(GeneratorAttributeSyntaxContext ctx, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        return ctx.TargetSymbol is INamedTypeSymbol { IsAbstract: true } type
            ? type
            : null;
    }

    private record DayData(string ClassName, int Day, INamedTypeSymbol Symbol);
    private record BaseDayData(string ClassName, string Namespace, bool IsGlobalNamespace);
}

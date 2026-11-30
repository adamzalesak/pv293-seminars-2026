using System.Reflection;
using System.Text.RegularExpressions;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Kofi.Catalog.Tests.Architecture;

public class CleanArchitectureTests
{
    private static readonly Assembly Implementation = Assembly.Load("Kofi.Catalog");

    private static readonly ArchUnitNET.Domain.Architecture Model = new ArchLoader()
        .LoadAssemblyIncludingDependencies(Implementation)
        .Build();

    // Catalog is cut into slices, not layers; only its data stays apart.
    [Theory]
    [InlineData("Models", "Features")]
    [InlineData("Models", "Persistence")]
    [InlineData("Models", "EventHandlers")]
    public void Layers_follow_the_dependency_direction(string source, string forbidden)
    {
        Types()
            .That()
            .Are(Layer(source))
            .Should()
            .NotDependOnAny(Layer(forbidden))
            .Check(Model);
    }

    [Theory]
    [InlineData(@"^(Microsoft\.EntityFrameworkCore|Npgsql\.EntityFrameworkCore)(\.|$)")]
    [InlineData(@"^Microsoft\.AspNetCore(\.|$)")]
    public void Models_do_not_depend_on_persistence_or_web_frameworks(string frameworkNamespace)
    {
        Types()
            .That()
            .Are(Layer("Models"))
            .Should()
            .NotDependOnAny(Types().That().ResideInNamespaceMatching(frameworkNamespace))
            .Check(Model);
    }

    // A slice is everything named after its use case; it changes on its own.
    [Theory]
    [InlineData("CreateProduct")]
    [InlineData("UpdateProduct")]
    [InlineData("ChangeProductPrice")]
    [InlineData("ActivateProduct")]
    [InlineData("DeactivateProduct")]
    [InlineData("DiscontinueProduct")]
    [InlineData("GetProduct")]
    [InlineData("SearchProducts")]
    public void Slices_do_not_depend_on_each_other(string slice)
    {
        string[] slices =
        [
            "CreateProduct", "UpdateProduct", "ChangeProductPrice", "ActivateProduct", "DeactivateProduct",
            "DiscontinueProduct", "GetProduct", "SearchProducts",
        ];
        foreach (var other in slices.Where(s => s != slice))
        {
            Types()
                .That()
                .Are(Layer("Features"))
                .And()
                .HaveNameStartingWith(slice)
                .Should()
                .NotDependOnAny(Types().That().Are(Layer("Features")).And().HaveNameStartingWith(other))
                .Check(Model);
        }
    }

    private static ArchUnitNET.Domain.IObjectProvider<ArchUnitNET.Domain.IType> Layer(string name) =>
        Types()
            .That()
            .ResideInAssembly(Implementation)
            .And()
            .ResideInNamespaceMatching("^" + Regex.Escape("Kofi.Catalog." + name) + @"(\.|$)")
            .As(name);
}

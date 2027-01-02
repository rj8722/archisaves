using ArchiSaves.Core.Games;
using ArchiSaves.Games.Windows;
using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace ArchiSaves.Games.Tests;

public class GSDArchitectureTests
{
    private static readonly Architecture Architecture = new ArchLoader().LoadAssemblies(
        typeof(_TestGame).Assembly
    ).Build();

    private readonly IObjectProvider<Class> saveHandlerClasses = Classes()
            .That().AreAssignableTo(typeof(IGameSaveDefinitions));

    [Fact]
    public void EnforcePublicRule()
    {
        IArchRule publicRule = Classes()
            .That().Are(saveHandlerClasses)
            .Should().BePublic();

        publicRule.Check(Architecture);
    }

    [Fact]
    public void EnforceAttributeRule()
    {
        IArchRule attributeRule = Classes()
            .That().Are(saveHandlerClasses)
            .Should().HaveAnyAttributes(typeof(SaveHandlerAttribute));

        attributeRule.Check(Architecture);
    }

    [Fact]
    public void EnforcePrivateNestedClassesRule()
    {
        var gsdClasses = saveHandlerClasses.GetObjects(Architecture);
        IArchRule nestedPrivateRule = Classes()
            .That().AreNested()
            .And().FollowCustomPredicate(new ArchUnitNET.Fluent.Predicates.SimplePredicate<Class>(
            c => gsdClasses.Any(p => c.FullName.StartsWith(p.FullName + "+")),
            "nested in a SaveHandler"))
            .Should().BePrivate();

        nestedPrivateRule.Check(Architecture);
    }
}

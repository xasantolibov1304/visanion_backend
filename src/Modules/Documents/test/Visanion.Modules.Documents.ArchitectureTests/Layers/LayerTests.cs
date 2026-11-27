namespace Visanion.Modules.Documents.ArchitectureTests.Layers;

using System.Reflection;
using NetArchTest.Rules;

public class LayerTests : BaseTest
{
    [Fact]
    public void Domain_DoesNotDependOnOtherLayersOrFrameworks() =>
        AssertNoDependency(
            DomainAssembly,
            ApplicationNamespace,
            InfrastructureNamespace,
            PresentationNamespace,
            "Microsoft.EntityFrameworkCore",
            "Dapper",
            "Amazon");

    [Fact]
    public void Application_DoesNotDependOnInfrastructurePresentationOrPersistenceFrameworks() =>
        AssertNoDependency(
            ApplicationAssembly,
            InfrastructureNamespace,
            PresentationNamespace,
            "Microsoft.EntityFrameworkCore",
            "Microsoft.AspNetCore",
            "Npgsql",
            "Hangfire",
            "Amazon",
            "System.Net.Http");

    [Fact]
    public void Presentation_DoesNotDependOnInfrastructure() =>
        AssertNoDependency(PresentationAssembly, InfrastructureNamespace, "Microsoft.EntityFrameworkCore");

    private static void AssertNoDependency(Assembly assembly, params string[] forbiddenNamespaces)
    {
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbiddenNamespaces)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}

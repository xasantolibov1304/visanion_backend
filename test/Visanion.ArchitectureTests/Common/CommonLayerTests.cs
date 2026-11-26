namespace Visanion.ArchitectureTests.Common;

using System.Reflection;
using NetArchTest.Rules;

public class CommonLayerTests
{
    private const string ApplicationNamespace = "Visanion.Common.Application";
    private const string InfrastructureNamespace = "Visanion.Common.Infrastructure";
    private const string PresentationNamespace = "Visanion.Common.Presentation";

    [Fact]
    public void Domain_DoesNotDependOnOuterLayers() =>
        AssertNoDependency(
            Visanion.Common.Domain.AssemblyReference.Assembly,
            ApplicationNamespace,
            InfrastructureNamespace,
            PresentationNamespace);

    [Fact]
    public void Application_DoesNotDependOnInfrastructureOrPresentation() =>
        AssertNoDependency(
            Visanion.Common.Application.AssemblyReference.Assembly,
            InfrastructureNamespace,
            PresentationNamespace);

    [Fact]
    public void Presentation_DoesNotDependOnInfrastructure() =>
        AssertNoDependency(
            Visanion.Common.Presentation.AssemblyReference.Assembly,
            InfrastructureNamespace);

    [Fact]
    public void Application_DoesNotDependOnAspNetCore() =>
        AssertNoDependency(
            Visanion.Common.Application.AssemblyReference.Assembly,
            "Microsoft.AspNetCore");

    [Fact]
    public void Application_DoesNotDependOnPersistenceOrJobs() =>
        AssertNoDependency(
            Visanion.Common.Application.AssemblyReference.Assembly,
            "Microsoft.EntityFrameworkCore",
            "Npgsql",
            "Hangfire");

    [Fact]
    public void Domain_DoesNotDependOnEntityFrameworkCore() =>
        AssertNoDependency(
            Visanion.Common.Domain.AssemblyReference.Assembly,
            "Microsoft.EntityFrameworkCore");

    private static void AssertNoDependency(Assembly assembly, params string[] forbiddenNamespaces)
    {
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbiddenNamespaces)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}

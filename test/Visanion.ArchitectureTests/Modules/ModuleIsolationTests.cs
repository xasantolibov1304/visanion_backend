namespace Visanion.ArchitectureTests.Modules;

using NetArchTest.Rules;

public class ModuleIsolationTests : BaseTest
{
    public static TheoryData<string> AllModules => [.. Modules];

    [Theory]
    [MemberData(nameof(AllModules))]
    public void Module_DoesNotDependOnAnotherModulesLayers(string module)
    {
        string[] otherModuleLayers =
        [
            .. Modules
                .Where(other => other != module)
                .SelectMany(other => Layers.Select(layer => $"{ModulesNamespace}.{other}.{layer}"))
        ];

        var result = Types.InAssemblies(ModuleAssemblies(module))
            .ShouldNot()
            .HaveDependencyOnAny(otherModuleLayers)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}

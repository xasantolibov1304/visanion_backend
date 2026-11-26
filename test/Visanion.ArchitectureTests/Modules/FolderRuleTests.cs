namespace Visanion.ArchitectureTests.Modules;

using System.Runtime.CompilerServices;

public class FolderRuleTests : BaseTest
{
    private const string ErrorsSuffix = "Errors";
    private const string RepositorySuffix = "Repository";
    private const string ConfigurationSuffix = "Configuration";

    public static TheoryData<string> AllModules => [.. Modules];

    [Theory]
    [MemberData(nameof(AllModules))]
    public void DomainFolder_HoldsOneAggregateWithItsErrorsRepositoryAndEnums(string module)
    {
        List<string> violations = [];
        var folders = DomainFolders(module).ToList();

        Assert.NotEmpty(folders);

        foreach (var folder in folders)
        {
            var entities = folder.Where(IsEntity).ToList();
            if (entities.Count != 1)
            {
                violations.Add($"{folder.Key} has {entities.Count} entities");
                continue;
            }

            var entity = entities[0].Name;
            violations.AddRange(folder
                .Where(type => !IsEntity(type) && !BelongsToAggregate(type, entity))
                .Select(type => type.FullName!));
        }

        Assert.Empty(violations);
    }

    [Theory]
    [MemberData(nameof(AllModules))]
    public void InfrastructureAggregateFolder_HoldsOnlyConfigurationsAndRepositories(string module)
    {
        var aggregateFolders = DomainFolders(module).Select(folder => folder.Key[(folder.Key.LastIndexOf('.') + 1)..]).ToHashSet();
        var infrastructureNamespace = $"{ModulesNamespace}.{module}.Infrastructure";

        var violations = ConcreteTypes(ModuleAssembly(module, "Infrastructure"))
            .Where(type => type.Namespace is { } ns
                           && ns.StartsWith(infrastructureNamespace + ".", StringComparison.Ordinal)
                           && aggregateFolders.Contains(ns[(infrastructureNamespace.Length + 1)..]))
            .Where(type => !type.Name.EndsWith(ConfigurationSuffix, StringComparison.Ordinal)
                           && !type.Name.EndsWith(RepositorySuffix, StringComparison.Ordinal))
            .Select(type => type.FullName);

        Assert.Empty(violations);
    }

    private static IEnumerable<IGrouping<string, Type>> DomainFolders(string module)
    {
        var domainNamespace = $"{ModulesNamespace}.{module}.Domain";

        return ConcreteTypes(ModuleAssembly(module, "Domain"))
            .Where(type => type.Namespace is { } ns && ns.StartsWith(domainNamespace + ".", StringComparison.Ordinal))
            .GroupBy(type => type.Namespace!);
    }

    private static IEnumerable<Type> ConcreteTypes(System.Reflection.Assembly assembly) =>
        assembly.GetTypes().Where(type => !type.IsNested && !type.IsDefined(typeof(CompilerGeneratedAttribute), false));

    private static bool IsEntity(Type type) => type is { IsClass: true, IsAbstract: false };

    private static bool BelongsToAggregate(Type type, string entity) =>
        type.IsEnum
        || (type is { IsClass: true, IsAbstract: true, IsSealed: true } && type.Name == entity + ErrorsSuffix)
        || (type.IsInterface && type.Name == $"I{entity}{RepositorySuffix}");
}

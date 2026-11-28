namespace Visanion.ArchitectureTests;

using System.Reflection;

public abstract class BaseTest
{
    protected const string ModulesNamespace = "Visanion.Modules";

    protected static readonly string[] Modules = ["Users", "Catalog", "Interviews", "Billing", "Documents", "Audit"];

    protected static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Presentation"];

    protected static Assembly ModuleAssembly(string module, string layer) =>
        Assembly.Load($"{ModulesNamespace}.{module}.{layer}");

    protected static IEnumerable<Assembly> ModuleAssemblies(string module) =>
        Layers.Select(layer => ModuleAssembly(module, layer));
}

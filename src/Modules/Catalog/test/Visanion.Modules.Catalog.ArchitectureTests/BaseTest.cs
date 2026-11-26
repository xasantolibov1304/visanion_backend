namespace Visanion.Modules.Catalog.ArchitectureTests;

using System.Reflection;

public abstract class BaseTest
{
    protected const string DomainNamespace = "Visanion.Modules.Catalog.Domain";
    protected const string ApplicationNamespace = "Visanion.Modules.Catalog.Application";
    protected const string InfrastructureNamespace = "Visanion.Modules.Catalog.Infrastructure";
    protected const string PresentationNamespace = "Visanion.Modules.Catalog.Presentation";

    protected static readonly Assembly DomainAssembly = Domain.AssemblyReference.Assembly;
    protected static readonly Assembly ApplicationAssembly = Application.AssemblyReference.Assembly;
    protected static readonly Assembly InfrastructureAssembly = Infrastructure.AssemblyReference.Assembly;
    protected static readonly Assembly PresentationAssembly = Presentation.AssemblyReference.Assembly;
}

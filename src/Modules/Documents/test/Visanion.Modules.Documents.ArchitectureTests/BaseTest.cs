namespace Visanion.Modules.Documents.ArchitectureTests;

using System.Reflection;

public abstract class BaseTest
{
    protected const string DomainNamespace = "Visanion.Modules.Documents.Domain";
    protected const string ApplicationNamespace = "Visanion.Modules.Documents.Application";
    protected const string InfrastructureNamespace = "Visanion.Modules.Documents.Infrastructure";
    protected const string PresentationNamespace = "Visanion.Modules.Documents.Presentation";

    protected static readonly Assembly DomainAssembly = Domain.AssemblyReference.Assembly;
    protected static readonly Assembly ApplicationAssembly = Application.AssemblyReference.Assembly;
    protected static readonly Assembly InfrastructureAssembly = Infrastructure.AssemblyReference.Assembly;
    protected static readonly Assembly PresentationAssembly = Presentation.AssemblyReference.Assembly;
}

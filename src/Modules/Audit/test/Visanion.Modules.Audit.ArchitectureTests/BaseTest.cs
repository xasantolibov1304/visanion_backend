namespace Visanion.Modules.Audit.ArchitectureTests;

using System.Reflection;

public abstract class BaseTest
{
    protected const string DomainNamespace = "Visanion.Modules.Audit.Domain";
    protected const string ApplicationNamespace = "Visanion.Modules.Audit.Application";
    protected const string InfrastructureNamespace = "Visanion.Modules.Audit.Infrastructure";
    protected const string PresentationNamespace = "Visanion.Modules.Audit.Presentation";

    protected static readonly Assembly DomainAssembly = Domain.AssemblyReference.Assembly;
    protected static readonly Assembly ApplicationAssembly = Application.AssemblyReference.Assembly;
    protected static readonly Assembly InfrastructureAssembly = Infrastructure.AssemblyReference.Assembly;
    protected static readonly Assembly PresentationAssembly = Presentation.AssemblyReference.Assembly;
}

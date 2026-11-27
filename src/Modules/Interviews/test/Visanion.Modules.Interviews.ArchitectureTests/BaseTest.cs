namespace Visanion.Modules.Interviews.ArchitectureTests;

using System.Reflection;

public abstract class BaseTest
{
    protected const string DomainNamespace = "Visanion.Modules.Interviews.Domain";
    protected const string ApplicationNamespace = "Visanion.Modules.Interviews.Application";
    protected const string InfrastructureNamespace = "Visanion.Modules.Interviews.Infrastructure";
    protected const string PresentationNamespace = "Visanion.Modules.Interviews.Presentation";

    protected static readonly Assembly DomainAssembly = Domain.AssemblyReference.Assembly;
    protected static readonly Assembly ApplicationAssembly = Application.AssemblyReference.Assembly;
    protected static readonly Assembly InfrastructureAssembly = Infrastructure.AssemblyReference.Assembly;
    protected static readonly Assembly PresentationAssembly = Presentation.AssemblyReference.Assembly;
}

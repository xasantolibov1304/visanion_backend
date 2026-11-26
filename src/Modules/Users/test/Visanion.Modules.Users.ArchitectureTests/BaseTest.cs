namespace Visanion.Modules.Users.ArchitectureTests;

using System.Reflection;

public abstract class BaseTest
{
    protected const string DomainNamespace = "Visanion.Modules.Users.Domain";
    protected const string ApplicationNamespace = "Visanion.Modules.Users.Application";
    protected const string InfrastructureNamespace = "Visanion.Modules.Users.Infrastructure";
    protected const string PresentationNamespace = "Visanion.Modules.Users.Presentation";

    protected static readonly Assembly DomainAssembly = Domain.AssemblyReference.Assembly;
    protected static readonly Assembly ApplicationAssembly = Application.AssemblyReference.Assembly;
    protected static readonly Assembly InfrastructureAssembly = Infrastructure.AssemblyReference.Assembly;
    protected static readonly Assembly PresentationAssembly = Presentation.AssemblyReference.Assembly;
}

namespace Visanion.Modules.Billing.ArchitectureTests;

using System.Reflection;

public abstract class BaseTest
{
    protected const string DomainNamespace = "Visanion.Modules.Billing.Domain";
    protected const string ApplicationNamespace = "Visanion.Modules.Billing.Application";
    protected const string InfrastructureNamespace = "Visanion.Modules.Billing.Infrastructure";
    protected const string PresentationNamespace = "Visanion.Modules.Billing.Presentation";

    protected static readonly Assembly DomainAssembly = Domain.AssemblyReference.Assembly;
    protected static readonly Assembly ApplicationAssembly = Application.AssemblyReference.Assembly;
    protected static readonly Assembly InfrastructureAssembly = Infrastructure.AssemblyReference.Assembly;
    protected static readonly Assembly PresentationAssembly = Presentation.AssemblyReference.Assembly;
}

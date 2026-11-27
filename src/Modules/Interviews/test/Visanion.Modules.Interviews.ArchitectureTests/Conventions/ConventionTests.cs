namespace Visanion.Modules.Interviews.ArchitectureTests.Conventions;

using FluentValidation;
using MediatR;
using NetArchTest.Rules;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Presentation.Endpoints;

public class ConventionTests : BaseTest
{
    [Fact]
    public void Commands_AreSealedAndNamedCommand() =>
        AssertConvention(
            Types.InAssembly(ApplicationAssembly).That().ImplementInterface(typeof(IBaseCommand)),
            types => types.BeSealed().And().HaveNameEndingWith("Command", StringComparison.Ordinal));

    [Fact]
    public void Queries_AreSealedAndNamedQuery() =>
        AssertConvention(
            Types.InAssembly(ApplicationAssembly)
                .That().ImplementInterface(typeof(IQuery<>))
                .Or().ImplementInterface(typeof(IPagedListQuery<>)),
            types => types.BeSealed().And().HaveNameEndingWith("Query", StringComparison.Ordinal));

    [Fact]
    public void Handlers_AreSealedInternalAndNamedHandler() =>
        AssertConvention(
            Types.InAssembly(ApplicationAssembly)
                .That().ImplementInterface(typeof(IRequestHandler<,>))
                .Or().ImplementInterface(typeof(IStreamRequestHandler<,>)),
            types => types.BeSealed().And().NotBePublic().And().HaveNameEndingWith("Handler", StringComparison.Ordinal));

    [Fact]
    public void Validators_AreSealedInternalAndNamedValidator() =>
        AssertConvention(
            Types.InAssembly(ApplicationAssembly).That().Inherit(typeof(AbstractValidator<>)),
            types => types.BeSealed().And().NotBePublic().And().HaveNameEndingWith("Validator", StringComparison.Ordinal));

    [Fact]
    public void Endpoints_AreSealedAndInternal() =>
        AssertConvention(
            Types.InAssembly(PresentationAssembly).That().ImplementInterface(typeof(IEndpoint)),
            types => types.BeSealed().And().NotBePublic());

    private static void AssertConvention(PredicateList types, Func<Conditions, ConditionList> rule)
    {
        Assert.NotEmpty(types.GetTypes());

        var result = rule(types.Should()).GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}

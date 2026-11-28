namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Modules.Interviews.Application.Interviews.DeleteInterviewsDataForUser;

public class DeleteInterviewsDataForUserCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_DeletesOnlyTheUsersInterviews()
    {
        var userId = Guid.NewGuid();
        _interviews.AddInProgress(userId);
        var other = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Handler().Handle(new DeleteInterviewsDataForUserCommand(userId), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(other, Assert.Single(_interviews.Interviews));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheUserHasNoInterviews_Succeeds()
    {
        var result = await Handler().Handle(new DeleteInterviewsDataForUserCommand(Guid.NewGuid()), default);

        Assert.True(result.IsSuccess);
    }

    private DeleteInterviewsDataForUserCommandHandler Handler() => new(_unitOfWork, _interviews);
}

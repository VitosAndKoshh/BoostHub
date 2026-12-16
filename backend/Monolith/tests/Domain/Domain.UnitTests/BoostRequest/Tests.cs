using Core.Domain.Abstractions;
using Core.Domain.BoostRequest;
using Core.Domain.ValueObjects;
using Core.Domain.ValueObjects.Rating;

namespace Domain.UnitTests.Entities.BoostRequest;

public class Tests
{
    private static BoostRequestEntity CreateRequest() => BoostRequestEntity.Create(
        Guid.NewGuid(),
        Guid.NewGuid(),
        RatingRange.Create(RatingValue.Create(1, UnitId()), RatingValue.Create(5, UnitId())),
        Price.Create(10),
        " description ",
        MaxCompletionDuration.Create(TimeSpan.FromHours(2)));

    private static Guid UnitId() => TestUnitId;
    private static readonly Guid TestUnitId = Guid.NewGuid();

    [Fact]
    public void Create_ShouldInitializeOpenRequestAndTrimDescription()
    {
        var start = DateTimeOffset.UtcNow;
        var request = CreateRequest();

        Assert.NotEqual(Guid.Empty, request.Id);
        Assert.Equal(BoostRequestStatus.Open, request.Status);
        Assert.Equal("description", request.Description);
        Assert.InRange(request.RequestedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyCustomerId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoostRequestEntity.Create(
            Guid.Empty, Guid.NewGuid(), ValidRange(), Price.Create(1), "description",
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(BoostRequestErrors.InvalidCustomerId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyGameId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoostRequestEntity.Create(
            Guid.NewGuid(), Guid.Empty, ValidRange(), Price.Create(1), "description",
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(BoostRequestErrors.InvalidGameId, exception.Error);
    }

    [Fact]
    public void Create_WithNullPrice_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoostRequestEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), ValidRange(), null!, "description",
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(BoostRequestErrors.InvalidPrice, exception.Error);
    }

    [Fact]
    public void Create_WithNullRatingRange_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoostRequestEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), null!, Price.Create(1), "description",
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(BoostRequestErrors.InvalidRatingRange, exception.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyDescription_ShouldThrowExpectedError(string description)
    {
        var exception = Assert.Throws<DomainException>(() => BoostRequestEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), ValidRange(), Price.Create(1), description,
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(BoostRequestErrors.InvalidDescription, exception.Error);
    }

    [Fact]
    public void Create_WithNullDuration_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoostRequestEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), ValidRange(), Price.Create(1), "description", null!));

        Assert.Equal(BoostRequestErrors.InvalidMaxCompletionDuration, exception.Error);
    }

    [Fact]
    public void Close_ShouldChangeOpenRequestToClosed()
    {
        var request = CreateRequest();

        request.Close();

        Assert.Equal(BoostRequestStatus.Closed, request.Status);
    }

    [Fact]
    public void Cancel_ShouldChangeOpenRequestToCancelled()
    {
        var request = CreateRequest();

        request.Cancel();

        Assert.Equal(BoostRequestStatus.Cancelled, request.Status);
    }

    [Fact]
    public void Close_AfterCancellation_ShouldThrowExpectedError()
    {
        var request = CreateRequest();
        request.Cancel();

        var exception = Assert.Throws<DomainException>(() => request.Close());

        Assert.Equal(BoostRequestErrors.RequestAlreadyCancelled, exception.Error);
    }

    [Fact]
    public void Cancel_AfterClosing_ShouldThrowExpectedError()
    {
        var request = CreateRequest();
        request.Close();

        var exception = Assert.Throws<DomainException>(() => request.Cancel());

        Assert.Equal(BoostRequestErrors.RequestAlreadyClosed, exception.Error);
    }

    private static RatingRange ValidRange() => RatingRange.Create(
        RatingValue.Create(1, TestUnitId), RatingValue.Create(5, TestUnitId));
}

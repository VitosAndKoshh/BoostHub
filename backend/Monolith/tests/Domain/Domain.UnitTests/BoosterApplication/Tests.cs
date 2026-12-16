using Core.Domain.Abstractions;
using Core.Domain.Booster;

namespace Domain.UnitTests.Entities.BoosterApplication;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializePendingApplication()
    {
        var boosterId = Guid.NewGuid();
        var start = DateTimeOffset.UtcNow;

        var application = BoosterApplicationEntity.Create(boosterId);

        Assert.NotEqual(Guid.Empty, application.Id);
        Assert.Equal(boosterId, application.BoosterId);
        Assert.Equal(BoosterApplicationStatus.Pending, application.Status);
        Assert.Null(application.ReviewedAt);
        Assert.Null(application.ReviewedByUserId);
        Assert.Null(application.RejectionReason);
        Assert.InRange(application.AppliedAt, start, DateTimeOffset.UtcNow);
        Assert.InRange(application.CreatedAt, start, DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyBoosterId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => BoosterApplicationEntity.Create(Guid.Empty));

        Assert.Equal(BoosterErrors.InvalidBoosterId, exception.Error);
    }

    [Fact]
    public void Approve_ShouldSetApprovedStateAndReviewer()
    {
        var application = BoosterApplicationEntity.Create(Guid.NewGuid());
        var reviewerId = Guid.NewGuid();

        application.Approve(reviewerId);

        Assert.Equal(BoosterApplicationStatus.Approved, application.Status);
        Assert.Equal(reviewerId, application.ReviewedByUserId);
        Assert.NotNull(application.ReviewedAt);
        Assert.Null(application.RejectionReason);
    }

    [Fact]
    public void Reject_ShouldSetRejectedStateAndTrimReason()
    {
        var application = BoosterApplicationEntity.Create(Guid.NewGuid());
        var reviewerId = Guid.NewGuid();

        application.Reject(reviewerId, " reason ");

        Assert.Equal(BoosterApplicationStatus.Rejected, application.Status);
        Assert.Equal(reviewerId, application.ReviewedByUserId);
        Assert.Equal("reason", application.RejectionReason);
        Assert.NotNull(application.ReviewedAt);
    }

    [Fact]
    public void Approve_WithEmptyReviewerId_ShouldThrowExpectedError()
    {
        var application = BoosterApplicationEntity.Create(Guid.NewGuid());

        var exception = Assert.Throws<DomainException>(() => application.Approve(Guid.Empty));

        Assert.Equal(BoosterErrors.InvalidReviewerUserId, exception.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Reject_WithEmptyReason_ShouldThrowExpectedError(string reason)
    {
        var application = BoosterApplicationEntity.Create(Guid.NewGuid());

        var exception = Assert.Throws<DomainException>(() => application.Reject(Guid.NewGuid(), reason));

        Assert.Equal(BoosterErrors.InvalidRejectionReason, exception.Error);
    }

    [Fact]
    public void Reject_AfterApproval_ShouldThrowExpectedError()
    {
        var application = BoosterApplicationEntity.Create(Guid.NewGuid());
        application.Approve(Guid.NewGuid());

        var exception = Assert.Throws<DomainException>(() => application.Reject(Guid.NewGuid(), "reason"));

        Assert.Equal(BoosterErrors.AlreadyReviewed, exception.Error);
    }
}

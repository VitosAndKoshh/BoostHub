using Core.Domain.Abstractions;
using Core.Domain.Offer;
using Core.Domain.ValueObjects;

namespace Domain.UnitTests.Entities.Offer;

public class Tests
{
    private static OfferEntity CreateOffer() => OfferEntity.Create(
        Guid.NewGuid(), Guid.NewGuid(), Price.Create(10), " description ",
        MaxCompletionDuration.Create(TimeSpan.FromHours(1)));

    [Fact]
    public void Create_ShouldInitializePendingOfferAndTrimDescription()
    {
        var offer = CreateOffer();

        Assert.NotEqual(Guid.Empty, offer.Id);
        Assert.Equal(OfferStatus.Pending, offer.Status);
        Assert.Equal("description", offer.Description);
    }

    [Fact]
    public void Create_WithEmptyBoostRequestId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OfferEntity.Create(
            Guid.Empty, Guid.NewGuid(), Price.Create(1), "description",
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OfferErrors.InvalidBoostRequestId, exception.Error);
    }

    [Fact]
    public void Create_WithEmptyBoosterId_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OfferEntity.Create(
            Guid.NewGuid(), Guid.Empty, Price.Create(1), "description",
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OfferErrors.InvalidBoosterId, exception.Error);
    }

    [Fact]
    public void Create_WithNullPrice_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OfferEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), null!, "description",
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OfferErrors.InvalidPrice, exception.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithEmptyDescription_ShouldThrowExpectedError(string description)
    {
        var exception = Assert.Throws<DomainException>(() => OfferEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), Price.Create(1), description,
            MaxCompletionDuration.Create(TimeSpan.FromHours(1))));

        Assert.Equal(OfferErrors.InvalidDescription, exception.Error);
    }

    [Fact]
    public void Create_WithNullDuration_ShouldThrowExpectedError()
    {
        var exception = Assert.Throws<DomainException>(() => OfferEntity.Create(
            Guid.NewGuid(), Guid.NewGuid(), Price.Create(1), "description", null!));

        Assert.Equal(OfferErrors.InvalidMaxCompletionDuration, exception.Error);
    }

    [Fact]
    public void Accept_ShouldChangePendingOfferToAccepted()
    {
        var offer = CreateOffer();

        offer.Accept();

        Assert.Equal(OfferStatus.Accepted, offer.Status);
    }

    [Fact]
    public void RejectWithdrawAndExpire_ShouldChangePendingOfferToExpectedStatus()
    {
        var rejected = CreateOffer();
        rejected.Reject();
        Assert.Equal(OfferStatus.Rejected, rejected.Status);

        var withdrawn = CreateOffer();
        withdrawn.Withdraw();
        Assert.Equal(OfferStatus.Withdrawn, withdrawn.Status);

        var expired = CreateOffer();
        expired.Expire();
        Assert.Equal(OfferStatus.Expired, expired.Status);
    }

    [Fact]
    public void Accept_AfterRejection_ShouldThrowExpectedError()
    {
        var offer = CreateOffer();
        offer.Reject();

        var exception = Assert.Throws<DomainException>(() => offer.Accept());

        Assert.Equal(OfferErrors.OfferAlreadyRejected, exception.Error);
    }
}

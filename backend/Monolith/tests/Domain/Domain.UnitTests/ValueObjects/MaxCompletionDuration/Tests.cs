using Core.Domain.Abstractions;
using Core.Domain.BoostRequest;
using Core.Domain.ValueObjects;
using Duration = Core.Domain.ValueObjects.MaxCompletionDuration;

namespace Domain.UnitTests.ValueObjects.MaxCompletionDuration;

public class Tests
{
    [Fact]
    public void Create_ShouldInitializeDuration()
    {
        var duration = TimeSpan.FromHours(2);

        var result = Duration.Create(duration);

        Assert.Equal(duration, result.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithNonPositiveDuration_ShouldThrowExpectedError(double hours)
    {
        var exception = Assert.Throws<DomainException>(() =>
            Duration.Create(TimeSpan.FromHours(hours)));

        Assert.Equal(BoostRequestErrors.InvalidMaxCompletionDuration, exception.Error);
    }

    [Fact]
    public void EqualDurations_ShouldBeEqual()
    {
        var first = Duration.Create(TimeSpan.FromHours(1));
        var second = Duration.Create(TimeSpan.FromHours(1));

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}

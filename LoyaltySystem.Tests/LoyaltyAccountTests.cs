namespace LoyaltySystem.Tests;

public class LoyaltyAccountTests
{
    [Fact]
    public void Constructor_NewAccountCreated_ShouldStartWithZeroPointsAndBronzeLevel()
    {
        var account = new LoyaltyAccount();

        Assert.Equal(0, account.Points);

        Assert.Equal(LoyaltyLevel.Bronze, account.Level);
    }
}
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
    [Fact]
    public void AddPurchase_WhenCalled_ShouldIncreasePointsBasedOnLevel()
    {
        var account = new LoyaltyAccount();

        account.AddPurchase(100);

        Assert.Equal(100, account.Points);
    }
}
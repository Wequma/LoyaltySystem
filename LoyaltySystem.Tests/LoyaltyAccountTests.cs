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

    [Fact]
    public void AddPurchase_WhenPointsReachThreshold_ShouldPromoteToSilverAndGold()
    {
        var account = new LoyaltyAccount();

        account.AddPurchase(1000);

        Assert.Equal(LoyaltyLevel.Silver, account.Level);

        account.AddPurchase(4000);

        Assert.Equal(LoyaltyLevel.Gold, account.Level);
    }

    [Fact]
    public void RedeemPoints_WhenEnoughPoints_ShouldDecreaseBalance()
    {
        var account = new LoyaltyAccount();

        account.AddPurchase(2000);

        account.RedeemPoints(500);

        Assert.Equal(1500, account.Points);
    }

    [Fact]
    public void RedeemPoints_WhenPointsLessZeroAndMoreThanCurrenetPoints_ShouldReturnFalse()
    {
        var account = new LoyaltyAccount();

        bool resultZero = account.RedeemPoints(0);
        Assert.False(resultZero);

        bool resultNegative = account.RedeemPoints(-50);
        Assert.False(resultNegative);
    }
}
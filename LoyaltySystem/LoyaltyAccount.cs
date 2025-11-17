namespace LoyaltySystem;

public class LoyaltyAccount
{
    public int Points { get; private set; }
    public LoyaltyLevel Level { get; private set; }

    private const int SilverThreshold = 1000;
    private const int GoldThreshold = 5000;

    public LoyaltyAccount()
    {
        Points = 0;
        Level = LoyaltyLevel.Bronze;
    }

    public void AddPurchase(decimal amount)
    {
        decimal multiplier = Level switch
        {
            LoyaltyLevel.Bronze => 1m,
            LoyaltyLevel.Silver => 1.5m,
            LoyaltyLevel.Gold => 2m,
            _ => throw new InvalidOperationException($"Unknown level of loyalty")
        };

        Points += (int)(amount * multiplier);
        UpdateLevel();
    }
    private void UpdateLevel()
    {
        if (Points >= GoldThreshold)
            Level = LoyaltyLevel.Gold;
        else if (Points >= SilverThreshold)
            Level = LoyaltyLevel.Silver;
        else
            Level = LoyaltyLevel.Bronze;
    }

    public bool RedeemPoints(int pointsToRedeem)
    {
        if (pointsToRedeem <= 0 || pointsToRedeem > Points)
            return false;

        Points -= pointsToRedeem;
        UpdateLevel();
        return true;
    }

}

namespace LoyaltySystem;

public class LoyaltyAccount
{
    public int Points { get; private set; }
    public LoyaltyLevel Level { get; private set; }

    public LoyaltyAccount()
    {
        Points = 0;
        Level = LoyaltyLevel.Bronze;
    }

}

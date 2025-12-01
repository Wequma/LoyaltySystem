using LoyaltySystem;

namespace LoyaltyService
{
    public class LoyaltyService
    {
        static void Main(string[] args)
        {
            var loyaltyAccount = new LoyaltyAccount();
            Console.WriteLine($"Loyalty account created with points: {loyaltyAccount.Points}");

            loyaltyAccount.AddPurchase(1500);
            Console.WriteLine($"After purchase, points: {loyaltyAccount.Points}, level: {loyaltyAccount.Level}");

            loyaltyAccount.RedeemPoints(300);
            Console.WriteLine($"After redeeming points, points: {loyaltyAccount.Points}, level: {loyaltyAccount.Level}");
        }
    }
}

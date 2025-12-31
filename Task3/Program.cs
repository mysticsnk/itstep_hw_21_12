using Task3.Entities;

class Program
{
    static void Main(string[] args)
    {
        var card = new CreditCard
        {
            Id = 1,
            OwnerName = "John Doe",
            ExpirationDate = DateTime.Now.AddYears(2),
            Pin = 1234,
            CreditLimit = -5000,
            Balance = 1000,
            CurrentGoal = 3000
        };

        var handler = new TransactionResultHandler();
        card.OnCardEvent += handler.PrintResult;

        Console.WriteLine("--- TEST 1 - Increase balance (normal) ---");
        card.IncreaseBalance(500);

        Console.WriteLine("\n--- TEST 2 - Increase balance to reach goal ---");
        card.IncreaseBalance(2000);

        Console.WriteLine("\n--- TEST 3 - Decrease balance into credit zone ---");
        card.DecreaseBalance(4000);

        Console.WriteLine("\n--- TEST 4 - Decrease balance beyond credit limit ---");
        card.DecreaseBalance(4600);

        Console.WriteLine("\n--- TEST 5 - Change PIN ---");
        card.ChangePin(9876);
    }
}
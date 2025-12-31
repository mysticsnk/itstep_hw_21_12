namespace Task3.Entities;

public class TransactionResultHandler
{
    public void PrintResult(CreditCardEventArgs result)
    {
        Console.WriteLine($"Message: {result.Message}");
        Console.WriteLine($"Transaction sum: {result.Sum}");
        switch (result.Success)
        {
            case true:
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Transaction successful");
                Console.ResetColor();
                break;
            case false:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Transaction failed");
                Console.ResetColor();
                break;
        }
    }
}
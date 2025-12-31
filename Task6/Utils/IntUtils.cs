namespace Task6.Utils;

public delegate void Check(int value);

public static class IntUtils
{
    public static void IsPositive(int value, Check? nextCheck)
    {
        Console.WriteLine("--- Positive Check ---");
        if (value > 0)
        {
            Console.WriteLine("The value is positive");
            if (nextCheck != null)
            {
                nextCheck(value);
                return;
            }
            else
            {
                Console.WriteLine("--- Chain ended ---");
                return;
            }
        }

        Console.WriteLine("The value is negative");
        Console.WriteLine("--- Chain ended ---");
    }

    public static void IsEven(int value, Check? nextCheck)
    {
        Console.WriteLine("--- Even Check ---");
        if (value % 2 == 0)
        {
            Console.WriteLine("The value is even");
            if (nextCheck != null)
            {
                nextCheck(value);
                return;
            }
            else
            {
                Console.WriteLine("--- Chain ended ---");
                return;
            }
        }
        Console.WriteLine("The value is odd");
        Console.WriteLine("--- Chain ended ---");
    }

    public static void IsDivisibleBy6(int value, Check? nextCheck)
    {
        Console.WriteLine("--- Divisible By 6 Check ---");
        if (value % 6 == 0)
        {
            Console.WriteLine("The value is divisible by 6");
            if (nextCheck != null)
            {
                nextCheck(value);
                return;
            }
            else
            {
                Console.WriteLine("--- Chain ended ---");
                return;
            }
        }
        Console.WriteLine("The value is not divisible by 6");
        Console.WriteLine("--- Chain ended ---");
    }
}
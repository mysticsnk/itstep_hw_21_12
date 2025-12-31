namespace Task3.Entities;

public delegate void CardEventHandler(CreditCardEventArgs message);

public class CreditCard
{
    public int Id { get; set; }
    public string OwnerName { get; set; }
    public DateTime ExpirationDate { get; set; }
    public int Pin { get; set; }
    public int CreditLimit { get; set; }
    public int Balance { get; set; }
    public int CurrentGoal { get; set; }

    public event CardEventHandler? OnCardEvent;

    public void IncreaseBalance(int amount)
    {
        Balance += amount;

        if (Balance >= CurrentGoal)
        {
            OnCardEvent?.Invoke(new CreditCardEventArgs()
            {
                Message = $"Successfully reached the goal of {CurrentGoal}!",
                Success = true,
                Sum = amount
            });
            return;
        }


        OnCardEvent?.Invoke(new CreditCardEventArgs()
        {
            Message = "Successfully increased the balance.",
            Success = true,
            Sum = amount
        });
    }
    
    public void DecreaseBalance(int amount)
    {
        Balance -= amount;

        if (Balance <= CreditLimit)
        {
            OnCardEvent?.Invoke(new CreditCardEventArgs()
            {
                Message = "WARNING: Credit limit exceeded.",
                Success = false,
                Sum = -amount
            });
            return;
        }

        if (Balance <= 0)
        {
            OnCardEvent?.Invoke(new CreditCardEventArgs()
            {
                Message = "Warning: Using credit money.",
                Success = true,
                Sum = -amount
            });
            return;
        }
        
        OnCardEvent?.Invoke(new CreditCardEventArgs()
        {
            Message = "Successfully decreased the balance.",
            Success = true,
            Sum = -amount
        });
    }
    
    public void ChangePin(int pin)
    {
        Pin = pin;

        OnCardEvent?.Invoke(new CreditCardEventArgs()
        {
            Message = "Successfully changed the pin.",
            Success = true,
            Sum = null
        });
    }
}
namespace Task3.Entities;

public record CreditCardEventArgs
{
    public string Message { get; init; }
    public int? Sum { get; init; }
    public bool Success { get; init; }
}
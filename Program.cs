namespace YuvaAssessment.Payments;

public abstract class PaymentProcessor
{
    protected decimal Amount { get; }

    protected PaymentProcessor(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount must be greater than zero.");

        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine($"Receipt: payment request processed for Rs. {Amount:N2}.");
    }
}

public sealed class CreditCardProcessor : PaymentProcessor
{
    private readonly string _lastFourDigits;

    public CreditCardProcessor(decimal amount, string lastFourDigits) : base(amount)
    {
        if (lastFourDigits.Length != 4 || !lastFourDigits.All(char.IsDigit))
            throw new ArgumentException("Card reference must contain exactly four digits.", nameof(lastFourDigits));

        _lastFourDigits = lastFourDigits;
    }

    public override void ProcessPayment()
    {
   
        Console.WriteLine($"Credit card Authorization Successful!.");
    }
}

public sealed class PayPalProcessor : PaymentProcessor
{
    private readonly string _accountEmail;

    public PayPalProcessor(decimal amount, string accountEmail) : base(amount)
    {
        if (!accountEmail.Contains('@'))
            throw new ArgumentException("A valid wallet email is required.", nameof(accountEmail));

        _accountEmail = accountEmail;
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("PayPal: checking account session...");
        Console.WriteLine($"PayPal Verification Successful!; payment approved.");
    }
}

internal static class Program
{
    private static void Main()
    {
        List<PaymentProcessor> checkoutPayments =
        [
            new CreditCardProcessor(2450.75m, "4826"),
            new PayPalProcessor(1799.00m, "Yuva@samplemail.com")
        ];

        Console.WriteLine("YUVA ONLINE CHECKOUT");
        Console.WriteLine("====================");
        foreach (PaymentProcessor payment in checkoutPayments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();
            Console.WriteLine("--------------------");
        }
    }
}

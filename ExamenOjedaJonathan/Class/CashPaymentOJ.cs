using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class CashPaymentOJ : IPaymentMethodOJ
{
    public void Pay(Decimal amount)
    {
        Console.WriteLine($"Pago {amount} en efectivo.");
    }
}

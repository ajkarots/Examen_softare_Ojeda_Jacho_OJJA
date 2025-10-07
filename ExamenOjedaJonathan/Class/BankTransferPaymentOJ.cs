using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class BankTransferPaymentOJ : IPaymentMethodOJ
{
    public void Pay(Decimal amount)
    {
        Console.WriteLine($"Pago {amount} usando transferencia bancaria.");
    }
}
sss
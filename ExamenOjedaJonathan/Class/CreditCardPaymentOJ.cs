using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

public class CreditCardPaymentOJ : IPaymentMethodOJ, INotificationOJ
{
    private decimal _amount;

    public CreditCardPaymentOJ(decimal amount)
    {
        amount = _amount;
    }

    public void Notify(string message, string user)
    {
        Console.WriteLine($"El pago de ${_amount} para el usuario '{user}' ha sido procesado exitosamente.");
        
    }

    public void Pay(decimal amount)
    {
        Console.WriteLine($"Pago {amount} usando tarjeta de credito.");
    }
}

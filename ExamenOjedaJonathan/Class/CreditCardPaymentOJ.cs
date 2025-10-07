using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

public class CreditCardPaymentOJ : IPaymentMethodOJ
{
    private decimal _amount { get; set; }

    public CreditCardPaymentOJ(decimal amount)
    {
        _amount = amount;
    }

    public decimal Pay()
    {
        return _amount;
    }
}

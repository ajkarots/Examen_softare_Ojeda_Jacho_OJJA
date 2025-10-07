using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

public class CreditCardPaymentOJ : IPaymentMethodOJ
{
    private decimal _amount;
    private decimal _debt;

    public CreditCardPaymentOJ(decimal amount, decimal debt)
    {
        _amount = amount;
        _debt = debt;
    }

    public decimal Pay()
    {
        return _amount;
    }

    public decimal Dif()
    {
        return _debt - _amount;
    }
}

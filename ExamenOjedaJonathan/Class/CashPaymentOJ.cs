using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class CashPaymentOJ : IPaymentMethodOJ
{
    private decimal _amount;

    public CashPaymentOJ(decimal amount)
    {
        _amount = amount;
    }
    public decimal Pay()
    {
        return _amount;
    }
}

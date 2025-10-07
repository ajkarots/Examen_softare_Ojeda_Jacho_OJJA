using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class BankTransferPaymentOJ : IPaymentMethodOJ
{
    private decimal _amount;
    private decimal _debt;

    public BankTransferPaymentOJ(decimal amount,decimal debt)
    {
        _amount = amount;
        _debt = debt;
    }

    public decimal Dif()
    {
        return _debt - _amount;
    }

    public decimal Pay()
    {
        return _amount;
    }
}

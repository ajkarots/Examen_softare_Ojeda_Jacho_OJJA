using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class BankTransferPaymentOJ : IPaymentMethodOJ
{
    private decimal _amount;

    public BankTransferPaymentOJ(decimal amount)
    {
        _amount = amount;
    }
    public decimal Pay()
    {
        return _amount;
    }
}

using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Services;

internal class PaymentProcessorOJ
{
    private readonly IPaymentMethodOJ _paymentMethod;
    private readonly INotificationOJ _notificationSender;

    // Principio de Inversión de Dependencias (DIP):
    // Se inyectan las dependencias (abstracciones) a través del constructor.
    // La clase de alto nivel (PaymentProcessorA1A2) no depende de las de bajo nivel
    // (CreditCardPaymentA1A2, EmailNotifierA1A2), sino de abstracciones.
    public PaymentProcessorOJ(IPaymentMethodOJ paymentMethod, INotificationOJ notificationSender)
    {
        _paymentMethod = paymentMethod;
        _notificationSender = notificationSender;
    }

    public void ProcessPaymentAndNotify(string user, decimal amount)
    {


    }
}

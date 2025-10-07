using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Services;

internal class PaymentProcessorOJ
{

    public static decimal ProccesPayment(IPaymentMethodOJ Payment) { 
        return Payment.Pay();
    }

    public static void SendNotification(INotificationOJ Notification) { 
        Notification.Notify();
    }
}

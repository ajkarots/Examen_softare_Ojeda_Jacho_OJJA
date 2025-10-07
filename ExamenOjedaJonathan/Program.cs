using ExamenOjedaJonathan.Class;
using ExamenOjedaJonathan.interfaces;
using ExamenOjedaJonathan.Services;

namespace ExamenOjedaJonathan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Inicio del Procesamiento de Pagos ---");

            // Datos inicializados internamente
            decimal amountToPay = 150.75m;
            string userName = "Juan Perez";
            string creditMessage ="Pago con tarjeta exitoso";
            string smsMessage = "Pago con transferencia exitoso";
            string whatsAppMessage = "Pago en efectivo exitoso";


            // --- Escenario 1: Pago con Tarjeta y Notificación por Email ---
            Console.WriteLine("\n--- ESCENARIO 1 ---");
            // Se crean las dependencias concretas
            IPaymentMethodOJ creditCardPayment = new CreditCardPaymentOJ(200,amountToPay);
            INotificationOJ emailNotifier = new EmailNotifierOJ(creditMessage,userName);

            // Se inyectan las dependencias al procesador
            Console.WriteLine($"Monto a pagar: {amountToPay:C}");
            Console.WriteLine(value: $"Procesando pago: {PaymentProcessorOJ.ProccesPayment(creditCardPayment)}");
            Console.WriteLine(value: $"tiene un saldo de :{PaymentProcessorOJ.DifPayment(creditCardPayment)} ");
            PaymentProcessorOJ.SendNotification(emailNotifier);

            // --- Escenario 2: Pago con Transferencia y Notificación por SMS ---
            Console.WriteLine("\n--- ESCENARIO 2 ---");
            IPaymentMethodOJ bankTransfer = new BankTransferPaymentOJ(120, amountToPay);
            INotificationOJ smsNotifier = new SmsNotifierOJ(smsMessage,userName);

            Console.WriteLine($"Monto a pagar: {amountToPay:C}");
            Console.WriteLine(value: $"Procesando pago: {PaymentProcessorOJ.ProccesPayment(bankTransfer)}");
            Console.WriteLine(value: $"tiene un saldo de :{PaymentProcessorOJ.DifPayment(bankTransfer)} ");
            PaymentProcessorOJ.SendNotification(smsNotifier);

            // --- Escenario 3: Añadir un nuevo tipo de pago y notificación sin modificar el procesador (OCP) ---
            Console.WriteLine("\n--- ESCENARIO 3 ---");
            IPaymentMethodOJ cashPayment = new CashPaymentOJ(90, amountToPay);
            INotificationOJ whatsAppNotifierA1A2 = new WhatsappNotifierOJ(whatsAppMessage,userName);
            
            Console.WriteLine($"Monto a pagar: {amountToPay:C}");
            Console.WriteLine(value: $"Procesando pago: {PaymentProcessorOJ.ProccesPayment(cashPayment)}");
            Console.WriteLine(value: $"tiene un saldo de :{PaymentProcessorOJ.DifPayment(cashPayment)} ");
            PaymentProcessorOJ.SendNotification(whatsAppNotifierA1A2);
            



            Console.WriteLine("\n--- Fin del Procesamiento de Pagos---");
            Console.ReadKey();
        }
    }
}

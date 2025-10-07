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
            IPaymentMethodOJ creditCardPayment = new CreditCardPaymentOJ(200);
            INotificationOJ emailNotifier = new EmailNotifierOJ(creditMessage,userName);

            // Se inyectan las dependencias al procesador
            Console.WriteLine($"Monto a pagar: {amountToPay:C}");
            Console.WriteLine(value: $"Procesando pago: {PaymentProcessorOJ.ProccesPayment(creditCardPayment)}");
            Console.WriteLine($"{PaymentProcessorOJ.SendNotification(emailNotifier)}");


            // --- Escenario 2: Pago con Transferencia y Notificación por SMS ---
            Console.WriteLine("\n--- ESCENARIO 2 ---");
            IPaymentMethodOJ bankTransfer = new BankTransferPaymentOJ();
            INotificationOJ smsNotifier = new SmsNotifierOJ();

            var paymentProcessor2 = new PaymentProcessorOJ(bankTransfer, smsNotifier);
            paymentProcessor2.ProcessPaymentAndNotify("Maria Lopez", 200.00m);
            Console.WriteLine("--------------------");

            // --- Escenario 3: Añadir un nuevo tipo de pago y notificación sin modificar el procesador (OCP) ---
            Console.WriteLine("\n--- ESCENARIO 3 ---");
            IPaymentMethodOJ cashPayment = new CashPaymentOJ();
            INotificationOJ whatsAppNotifierA1A2 = new WhatsappNotifierOJ();

            var paymentProcessor3 = new PaymentProcessorOJ(cashPayment, whatsAppNotifierA1A2);
            paymentProcessor3.ProcessPaymentAndNotify("Carlos Andrade", 50.25m);
            Console.WriteLine("--------------------");


            Console.WriteLine("\n--- Fin del Procesamiento de Pagos A1A2 ---");
            Console.ReadKey();
        }
    }
}

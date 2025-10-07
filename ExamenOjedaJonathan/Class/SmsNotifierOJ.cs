using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class SmsNotifierOJ : INotificationOJ
{
    private string _message;
    private string _user;

    public SmsNotifierOJ(string message,string user)
    {
        _message =message;
        _user = user;
    }


    public void Notify()
    {
        Console.WriteLine($"Notificacion por SMS: {_message} para {_user}");
    }
}

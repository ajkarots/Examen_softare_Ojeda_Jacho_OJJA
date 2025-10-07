using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class EmailNotifierOJ : INotificationOJ
{
    private string _message;
    private string _user;

    public EmailNotifierOJ(string message ,string user)
    {
        _message = message;
        _user = user;
    }

    public void Notify()
    {
        Console.WriteLine($"Notificacion por email: {_message} para {_user}");
    }
}

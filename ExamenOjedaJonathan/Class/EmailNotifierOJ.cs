using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class EmailNotifierOJ : INotificationOJ
{
    private string _message;

    public EmailNotifierOJ(string message)
    {
        _message = message;
    }

    public void Notify(string message, string user)
    {
        Console.WriteLine($"Notificacion por email: {message}");
    }
}

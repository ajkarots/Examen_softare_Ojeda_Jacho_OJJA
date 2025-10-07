using ExamenOjedaJonathan.interfaces;

namespace ExamenOjedaJonathan.Class;

internal class WhatsappNotifierOJ : INotificationOJ
{
    private string _user;
    private string _message;

    public WhatsappNotifierOJ(string user,string message)
    {
        _user= user;
        _message= message;
    }

    public void Notify()
    {
        Console.WriteLine($"Notificacion por WhatsApp: {_message} para  {_user}");
    }
}

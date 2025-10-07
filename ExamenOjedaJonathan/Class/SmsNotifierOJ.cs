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


    public string Notify()
    {
        return $"Notificacion por SMS: {_message} para {_user}";
    }
}

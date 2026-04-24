using System;


interface INotificable
{ void Notifica();}
class NotificacionEmail : INotificable
{
    public string direccionCorreo;
    public NotificacionEmail(string correo)
    { direccionCorreo = correo;}

    public void Notifica()
    {
        Console.WriteLine("Mandando notificación por Email a: " + direccionCorreo);
    }
}

class NotificacionWhatsap : INotificable
{
    public string numeroTelefono;

    public NotificacionWhatsap(string numero)
    {
        numeroTelefono = numero;
    }

    public void Notifica()
    {
        Console.WriteLine("Mandando notificación por WhatsApp al número: " + numeroTelefono);
    }
}


class NotificacionSMS : INotificable
{
    public string numeroTelefono;

    public NotificacionSMS(string numero)
    {
        numeroTelefono = numero;
    }

    public void Notifica()
    {
        Console.WriteLine("Enviando mensaje al número: " + numeroTelefono);
    }
}

class Program
{
    static void Main(string[] args)
    {
       
        INotificable email = new NotificacionEmail("Jorgealejandro@gmail.com");
        INotificable whatsapp = new NotificacionWhatsap("38669973");
        INotificable sms = new NotificacionSMS("38669973");

        email.Notifica();
        whatsapp.Notifica();
        sms.Notifica();
    }
}
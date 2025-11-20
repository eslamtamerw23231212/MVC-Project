using System.Net;
using System.Net.Mail;

namespace MVC_Project
{
    public static class EmailSettings
    {
       public static void SendEmail(Email email)
        {
            var client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential("eslamtamer98765@gmail.com","123");
            client.Send("eslamtamer98765@gmail.com",email.To,email.Body,email.Subject);

        }
    }
}

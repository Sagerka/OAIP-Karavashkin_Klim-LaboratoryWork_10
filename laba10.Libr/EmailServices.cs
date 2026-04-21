using System.Net;
using System.Net.Mail;
using System.Text;

namespace laba10.Libr
{
    public static class EmailService
    {
        public static string SendCode(string toEmail)
        {
            string code = new Random().Next(100000, 999999).ToString();

            using var client = new SmtpClient("smtp.mail.ru", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("nefsed56@mail.ru", "iR8l7OWvhoJyTc4w9zVG")
            };

            var mail = new MailMessage
            {
                From = new MailAddress("nefsed56@mail.ru", "Восстановление пароля"),
                Subject = "Код подтверждения",
                Body = $"<h1>Ваш код: <b>{code}</b></h1><p>Не сообщайте его никому!</p>",
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8
            };

            mail.To.Add(toEmail);
            client.Send(mail);
            return code;
        }
    }
}
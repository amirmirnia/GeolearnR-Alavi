using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace Core.TMU.Sender
{
    public class SendEmail
    {
        public  static Task Send(string To, string Subject, string Body)
        {

            MailMessage mail = new MailMessage();
            SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
            mail.From = new MailAddress("geolearnr@gmail.com");
            mail.To.Add(To);
            mail.Subject = Subject;
            mail.Body = Body;
            mail.IsBodyHtml = true;
            SmtpServer.Port = 587;
            SmtpServer.Credentials = new System.Net.NetworkCredential("geolearnr@gmail.com", "agzj xhip ukqw pbbx");
            //<< بجای
            // x
            // ها، پسوردی که خود گوگل برای اپلیکیشنتون ساخته رو میزارید
            SmtpServer.EnableSsl = true; // only for port 465
            SmtpServer.Send(mail);
            return Task.CompletedTask;





        }
    }
}


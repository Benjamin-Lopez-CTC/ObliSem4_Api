using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;
using ObliSem4Api.Interfaces;

namespace ObliSem4Api.Service
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        // Metodo que envia el correo de la tarea de prioridad alta
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var host = _config["Smtp:Host"] ?? throw new InvalidOperationException("Smtp:Host no esta configurado.");
            var port = int.Parse(_config["Smtp:port"] ?? throw new InvalidOperationException("Smtp:Port no esta configurado."));
            var user = _config["Smtp:User"] ?? throw new InvalidOperationException("Smtp:User no esta configurado.");
            var password = _config["Smtp:Password"] ?? throw new InvalidOperationException("Smtp:Password no esta configurado.");
            var from = _config["Smtp:From"] ?? user;

            var mensaje = new MimeMessage();
            mensaje.From.Add(MailboxAddress.Parse(from));
            mensaje.To.Add(MailboxAddress.Parse(to));
            mensaje.Subject = subject;
            mensaje.Body = new TextPart("plain") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(user, password);
            await client.SendAsync(mensaje);
            await client.DisconnectAsync(true);
        }
    }
}

using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GreenGateRace1.Servisi
{
    public class EmailServis : IEmailServis
    {
        private readonly EmailPodesavanja podesavanja;

        public EmailServis(IOptions<EmailPodesavanja> podesavanja)
        {
            this.podesavanja = podesavanja.Value;
        }

        public async Task PosaljiAsync(string primalacEmail, string primalacIme,
                                       string naslov, string htmlSadrzaj,
                                       byte[]? prilog = null, string? nazivPriloga = null)
        {
            var poruka = new MimeMessage();
            poruka.From.Add(new MailboxAddress(podesavanja.PosaljilacIme, podesavanja.PosaljilacEmail));
            poruka.To.Add(new MailboxAddress(primalacIme, primalacEmail));
            poruka.Subject = naslov;

            var builder = new BodyBuilder { HtmlBody = htmlSadrzaj };

            // Ako postoji prilog (npr. QR kod slika)
            if (prilog != null && nazivPriloga != null)
            {
                builder.Attachments.Add(nazivPriloga, prilog);
            }

            poruka.Body = builder.ToMessageBody();

            using var klijent = new SmtpClient();
            await klijent.ConnectAsync(podesavanja.Host, podesavanja.Port, SecureSocketOptions.StartTls);
            await klijent.AuthenticateAsync(podesavanja.Username, podesavanja.Password);
            await klijent.SendAsync(poruka);
            await klijent.DisconnectAsync(true);
        }
    }
}

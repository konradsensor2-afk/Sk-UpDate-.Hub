using System.Text.Json;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Search;
using MailKit.Security;
using MimeKit;

namespace SK.Shared;

/// <summary>Wysyłanie i odbieranie awizacji przez Gmail (SMTP/IMAP, hasło aplikacji).</summary>
public static class Poczta
{
    public const string Znacznik = "[SK-AWIZACJA]";

    public static async Task WyslijAsync(Konto konto, string doEmail, Awizacja a)
    {
        var m = new MimeMessage();
        m.From.Add(MailboxAddress.Parse(konto.Email));
        foreach (var adres in doEmail.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            m.To.Add(MailboxAddress.Parse(adres));
        var kto = a.Rodzaj == Rodzaj.Pojazd ? a.NumerRejestracyjny : a.Imie;
        m.Subject = $"{Znacznik} {kto} {a.DataOd:dd.MM.yyyy}";
        m.Body = new TextPart("plain")
        {
            Text = JsonSerializer.Serialize(a) + "\r\n\r\n" +
                   $"Awizacja SK nexilis: {a.Opis}, {a.OkresTekst}, od {a.DataOd:dd.MM.yyyy}"
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
        await smtp.AuthenticateAsync(konto.Email, konto.Haslo);
        await smtp.SendAsync(m);
        await smtp.DisconnectAsync(true);
    }

    public static async Task WyslijTekstAsync(Konto konto, string doEmail, string temat, string tresc)
    {
        var m = new MimeMessage();
        m.From.Add(MailboxAddress.Parse(konto.Email));
        foreach (var adres in doEmail.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            m.To.Add(MailboxAddress.Parse(adres));
        m.Subject = temat;
        m.Body = new TextPart("plain") { Text = tresc };
        using var smtp = new SmtpClient();
        await smtp.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
        await smtp.AuthenticateAsync(konto.Email, konto.Haslo);
        await smtp.SendAsync(m);
        await smtp.DisconnectAsync(true);
    }

    /// <summary>Pobiera awizacje ze wspólnej skrzynki bez zmieniania flag wiadomości, aby każdy komputer otrzymał te same wpisy.</summary>
    public static async Task<List<Awizacja>> PobierzAsync(Konto konto)
    {
        var wynik = new List<Awizacja>();
        using var imap = new ImapClient();
        await imap.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
        await imap.AuthenticateAsync(konto.Email, konto.Haslo);

        var inbox = imap.Inbox;
        await inbox.OpenAsync(FolderAccess.ReadOnly);
        var ids = await inbox.SearchAsync(SearchQuery.SubjectContains(Znacznik));

        foreach (var id in ids)
        {
            var msg = await inbox.GetMessageAsync(id);
            var tekst = msg.TextBody ?? "";
            var linia = tekst.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                             .FirstOrDefault(l => l.TrimStart().StartsWith("{"));
            try
            {
                var a = linia == null ? null : JsonSerializer.Deserialize<Awizacja>(linia.Trim());
                if (a != null)
                {
                    a.Status = Status.Nowa;
                    a.Nadawca = msg.From.Mailboxes.FirstOrDefault()?.Address ?? "";
                    wynik.Add(a);
                }
            }
            catch { }
            // Nie oznaczamy wiadomości jako przeczytanej: każdy komputer ma pobrać tę samą awizację.
        }

        await imap.DisconnectAsync(true);
        return wynik;
    }

    public static async Task SprawdzLogowanieAsync(Konto konto)
    {
        using var imap = new ImapClient();
        await imap.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
        await imap.AuthenticateAsync(konto.Email, konto.Haslo);
        await imap.DisconnectAsync(true);
    }
}

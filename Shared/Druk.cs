using System.Drawing;
using System.Drawing.Printing;

namespace SK.Shared;

public static class Druk
{
    public static void Drukuj(Awizacja a, IWin32Window wlasciciel = null)
    {
        using var doc = UtworzDokument(a);
        try
        {
            using var dialog = new PrintPreviewDialog { Document = doc, Width = 900, Height = 700 };
            dialog.ShowDialog(wlasciciel);
        }
        catch (Exception ex)
        {
            MessageBox.Show(wlasciciel, "Nie można drukować: " + ex.Message, "Drukowanie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    public static void ZapiszPdf(Awizacja a, IWin32Window wlasciciel = null)
    {
        if (!PrinterSettings.InstalledPrinters.Cast<string>().Any(x => x.Contains("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(wlasciciel, "W systemie nie znaleziono drukarki Microsoft Print to PDF. Możesz użyć przycisku Drukuj i wybrać inną drukarkę PDF.", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var save = new SaveFileDialog { Filter = "Plik PDF (*.pdf)|*.pdf", FileName = "Awizacja-" + DateTime.Today.ToString("yyyy-MM-dd") + ".pdf" };
        if (save.ShowDialog(wlasciciel) != DialogResult.OK) return;
        using var doc = UtworzDokument(a);
        doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
        doc.PrinterSettings.PrintToFile = true;
        doc.PrinterSettings.PrintFileName = save.FileName;
        try { doc.Print(); }
        catch (Exception ex) { MessageBox.Show(wlasciciel, "Nie udało się utworzyć PDF: " + ex.Message, "PDF", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private static PrintDocument UtworzDokument(Awizacja a)
    {
        var doc = new PrintDocument { DocumentName = "Awizacja " + a.Opis };
        doc.PrintPage += (s, e) =>
        {
            var g = e.Graphics;
            float x = e.MarginBounds.Left, y = e.MarginBounds.Top, w = e.MarginBounds.Width;

            using (var pedzel = new SolidBrush(Motyw.Pomaranczowy))
                g.FillRectangle(pedzel, x, y, w, 60);
            using (var f = new Font("Segoe UI", 20f, FontStyle.Bold))
                g.DrawString("SK nexilis · AWIZACJA", f, Brushes.White, x + 12, y + 12);
            y += 90;

            using var fe = new Font("Segoe UI", 11f);
            using var fw = new Font("Segoe UI", 16f, FontStyle.Bold);

            void Wiersz(string etykieta, string wartosc, Brush kolor = null)
            {
                g.DrawString(etykieta, fe, Brushes.Gray, x, y);
                g.DrawString(wartosc, fw, kolor ?? Brushes.Black, x, y + 20);
                y += 62;
            }

            Wiersz("Rodzaj", a.RodzajTekst);
            Wiersz("Imię i nazwisko", a.Imie);
            if (a.Rodzaj == Rodzaj.Pojazd) Wiersz("Numer rejestracyjny", a.NumerRejestracyjny);
            if (!string.IsNullOrWhiteSpace(a.Firma)) Wiersz("Firma", a.Firma);
            Wiersz("Okres", a.OkresTekst);
            Wiersz("Data awizacji", a.Okres == Okres.Dzienna
                ? a.DataOd.ToString("dd.MM.yyyy")
                : $"{a.DataOd:dd.MM.yyyy} – {a.DataDo:dd.MM.yyyy}");
            using (var zielony = new SolidBrush(Motyw.Zielony))
                Wiersz("Numer przepustki kierowcy / osoby", string.IsNullOrWhiteSpace(a.NumerPrzepustki) ? "—" : a.NumerPrzepustki, zielony);
            foreach (var osoba in a.Osoby ?? new List<OsobaAwizowana>())
                Wiersz("Osoba dodatkowa", osoba.ImieNazwisko + " · przepustka: " + (string.IsNullOrWhiteSpace(osoba.NumerPrzepustki) ? "—" : osoba.NumerPrzepustki));
            if (!string.IsNullOrWhiteSpace(a.Uwagi)) Wiersz("Uwagi", a.Uwagi);
            if (!string.IsNullOrWhiteSpace(a.Adnotacja)) Wiersz("Adnotacja", a.Adnotacja);

            using var mala = new Font("Segoe UI", 9f);
            g.DrawString($"Wydrukowano: {DateTime.Now:dd.MM.yyyy HH:mm}", mala, Brushes.Gray, x, e.MarginBounds.Bottom - 20);
            e.HasMorePages = false;
        };

        return doc;
    }
}

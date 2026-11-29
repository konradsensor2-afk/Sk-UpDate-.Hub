using System.Drawing;

namespace SK.Shared;

public enum Rodzaj { Pojazd, Osoba, Wieloosobowa }

public class OsobaAwizowana
{
    public string ImieNazwisko { get; set; } = "";
    public string NumerPrzepustki { get; set; } = "";
}

public enum Okres { Dzienna, Tygodniowa, Dlugoterminowa }

public enum Status { Nowa, NaZakladzie, PozaZakladem }

public class Awizacja
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Rodzaj Rodzaj { get; set; }
    public string Imie { get; set; } = "";
    public string Firma { get; set; } = "";
    public string NumerRejestracyjny { get; set; } = "";
    public string NumerPrzepustki { get; set; } = "";
    public List<OsobaAwizowana> Osoby { get; set; } = new();
    public string Uwagi { get; set; } = "";
    public string Adnotacja { get; set; } = "";
    public DateTime DataOd { get; set; } = DateTime.Today;
    public DateTime DataDo { get; set; } = DateTime.Today;
    public Okres Okres { get; set; }
    public Status Status { get; set; } = Status.Nowa;
    public string Nadawca { get; set; } = "";
    public DateTime Utworzono { get; set; } = DateTime.Now;
    public DateTime? Wjazd { get; set; }
    public DateTime? Wyjazd { get; set; }

    public string RodzajTekst => Rodzaj switch { Rodzaj.Pojazd => "Pojazd", Rodzaj.Wieloosobowa => "Wieloosobowa", _ => "Osoba" };

    public string OkresTekst => Okres switch
    {
        Okres.Dzienna => "Dzienna",
        Okres.Tygodniowa => "Tygodniowa",
        _ => "Długoterminowa"
    };

    public string StatusTekst => Status switch
    {
        Status.Nowa => "Nowa",
        Status.NaZakladzie => "Na zakładzie",
        _ => "Poza zakładem"
    };

    public string Opis => Rodzaj == Rodzaj.Pojazd
        ? $"{NumerRejestracyjny} · {Imie}"
        : Rodzaj == Rodzaj.Wieloosobowa ? $"{Imie} + {(Osoby?.Count ?? 0)} osób · {Firma}" : $"{Imie} · {Firma}";
}

public static class Motyw
{
    public static readonly Color Pomaranczowy = Color.FromArgb(0x1F, 0x3A, 0x5F);
    public static readonly Color Czerwony = Color.FromArgb(0x2F, 0x5D, 0x8A);
    public static readonly Color JasnyPomaranczowy = Color.FromArgb(0xE8, 0xF0, 0xF7);
    public static readonly Color Zielony = Color.FromArgb(0x1F, 0x8A, 0x3A);
    public static readonly Color JasnyZielony = Color.FromArgb(0xE6, 0xF4, 0xE6);
    public static readonly Color Tlo = Color.FromArgb(0xF3, 0xF6, 0xFA);
    public static readonly Font Czcionka = new("Segoe UI", 10f);
    public static readonly Font Pogrubiona = new("Segoe UI", 10f, FontStyle.Bold);
    public static readonly Font Duza = new("Segoe UI", 22f, FontStyle.Bold);

    public static Panel Naglowek(string tytul, string podtytul = "")
    {
        var p = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Pomaranczowy };
        p.Controls.Add(new Label
        {
            Text = tytul,
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0),
            Font = new Font("Segoe UI", 14f, FontStyle.Bold)
        });
        p.Controls.Add(new Label
        {
            Text = podtytul,
            ForeColor = Color.White,
            Dock = DockStyle.Right,
            AutoSize = false,
            Width = 260,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 14, 0),
            Font = Czcionka
        });
        return p;
    }

    public static Button Przycisk(string tekst, bool wypelniony = true)
    {
        var b = new Button
        {
            Text = tekst,
            Height = 38,
            AutoSize = true,
            FlatStyle = FlatStyle.Flat,
            Font = Pogrubiona,
            Cursor = Cursors.Hand,
            Padding = new Padding(10, 0, 10, 0),
            Margin = new Padding(0, 0, 8, 0)
        };
        b.FlatAppearance.BorderColor = Czerwony;
        b.FlatAppearance.BorderSize = 1;
        b.BackColor = wypelniony ? Czerwony : Color.White;
        b.ForeColor = wypelniony ? Color.White : Czerwony;
        return b;
    }

    public static void StylTabeli(DataGridView g)
    {
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.RowHeadersVisible = false;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.ReadOnly = true;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = Pomaranczowy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = Pogrubiona;
        g.ColumnHeadersHeight = 34;
        g.DefaultCellStyle.SelectionBackColor = JasnyPomaranczowy;
        g.DefaultCellStyle.SelectionForeColor = Color.Black;
        g.DefaultCellStyle.Font = Czcionka;
        g.RowTemplate.Height = 30;
        g.GridColor = Color.FromArgb(0xEE, 0xE6, 0xE1);
    }
}

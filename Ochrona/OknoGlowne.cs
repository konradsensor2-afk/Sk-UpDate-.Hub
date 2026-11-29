using System.Media;
using SK.Shared;

namespace SK.Ochrona;

public class Ustawienia
{
    public Konto Konto { get; set; }
}

public class Baza
{
    public List<Awizacja> Awizacje { get; set; } = new();
    public List<Awizacja> Archiwum { get; set; } = new();
}

public class OknoGlowne : Form
{
    private const int CoIleSekund = 15;

    private readonly Magazyn<Ustawienia> _magUst = new("Ochrona", "ustawienia.json");
    private readonly Magazyn<Baza> _magBaza = new("Ochrona", "awizacje.json");
    private Ustawienia _ust;
    private Baza _baza;

    private readonly TabControl _zakladki = new() { Dock = DockStyle.Fill, Font = Motyw.Pogrubiona };
    private readonly Dictionary<Okres, DataGridView> _tabele = new();
    private readonly DataGridView _archiwumGrid = new() { Dock = DockStyle.Fill };
    private readonly ComboBox _sortowanie = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly Label _licznikAut = new() { Font = Motyw.Duza, ForeColor = Motyw.Czerwony, AutoSize = true };
    private readonly Label _licznikOsob = new() { Font = Motyw.Duza, ForeColor = Motyw.Zielony, AutoSize = true };
    private readonly Label _licznikNowych = new() { Font = Motyw.Duza, ForeColor = Motyw.Pomaranczowy, AutoSize = true };
    private readonly Label _stan = new() { Dock = DockStyle.Bottom, Height = 26, ForeColor = Color.Gray, Padding = new Padding(8, 4, 0, 0) };
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = CoIleSekund * 1000 };
    private bool _pobieranie;

    public OknoGlowne()
    {
        Text = "SK nexilis – Ochrona";
        Width = 1150;
        Height = 740;
        MinimumSize = new Size(980, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Font = Motyw.Czcionka;
        BackColor = Motyw.Tlo;
        try { Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath); } catch { }

        _ust = _magUst.Wczytaj();
        _baza = _magBaza.Wczytaj();

        ZbudujUklad();
        Odswiez();

        _timer.Tick += async (_, _) => await PobierzAsync();
        _timer.Start();
        Shown += async (_, _) =>
        {
            if (_ust.Konto == null) UstawKonto();
            else await PobierzAsync();
        };
    }

    private void ZbudujUklad()
    {
        var liczniki = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 92,
            ColumnCount = 3,
            Padding = new Padding(14, 8, 14, 0)
        };
        liczniki.RowCount = 1;
        liczniki.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        liczniki.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        liczniki.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        liczniki.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));

        Control Kafel(string opis, Label wartosc)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 8, 0), Padding = new Padding(12, 6, 0, 0) };
            p.Controls.Add(wartosc);
            wartosc.Location = new Point(12, 28);
            p.Controls.Add(new Label { Text = opis, ForeColor = Color.Gray, AutoSize = true, Location = new Point(12, 6) });
            return p;
        }
        liczniki.Controls.Add(Kafel("Auta na zakładzie", _licznikAut), 0, 0);
        liczniki.Controls.Add(Kafel("Osoby na zakładzie", _licznikOsob), 1, 0);
        liczniki.Controls.Add(Kafel("Nowe awizacje", _licznikNowych), 2, 0);

        foreach (var okres in new[] { Okres.Dzienna, Okres.Tygodniowa, Okres.Dlugoterminowa })
        {
            var g = new DataGridView { Dock = DockStyle.Fill };
            Motyw.StylTabeli(g);
            g.Columns.Add("status", "Status");
            g.Columns.Add("rodzaj", "Rodzaj");
            g.Columns.Add("rej", "Nr rejestracyjny");
            g.Columns.Add("imie", "Imię i nazwisko");
            g.Columns.Add("firma", "Firma");
            g.Columns.Add("data", "Data awizacji");
            g.Columns.Add("przepustka", "Przepustka");
            g.Columns.Add("liczba", "Osób");
            g.Columns["przepustka"].DefaultCellStyle.ForeColor = Motyw.Zielony;
            g.Columns["przepustka"].DefaultCellStyle.Font = Motyw.Pogrubiona;
            g.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) PokazSzczegoly(); };
            _tabele[okres] = g;

            var strona = new TabPage { Name = okres.ToString(), BackColor = Color.White };
            strona.Controls.Add(g);
            _zakladki.TabPages.Add(strona);
        }

        Motyw.StylTabeli(_archiwumGrid);
        _archiwumGrid.Columns.Add("data", "Data");
        _archiwumGrid.Columns.Add("opis", "Awizacja");
        _archiwumGrid.Columns.Add("status", "Status końcowy");
        _archiwumGrid.Columns.Add("przepustka", "Przepustka");
        _archiwumGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) PokazSzczegoly(_archiwumGrid.CurrentRow?.Tag as Awizacja); };
        var archTab = new TabPage { Name = "Archiwum", Text = "Archiwum", BackColor = Color.White };
        archTab.Controls.Add(_archiwumGrid);
        _zakladki.TabPages.Add(archTab);

        var przyciski = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 92, Padding = new Padding(14, 8, 0, 0) };
        var wpusc = Motyw.Przycisk("Wpuść / przyjmij osoby");
        var wypusc = Motyw.Przycisk("Wypuść", false);
        var drukuj = Motyw.Przycisk("Drukuj", false);
        var pdf = Motyw.Przycisk("PDF", false);
        var usun = Motyw.Przycisk("Usuń", false);
        var konto = Motyw.Przycisk("Konto Gmail", false);
        var szczegoly = Motyw.Przycisk("Szczegóły awizacji", false);
        var archiwizuj = Motyw.Przycisk("Archiwizuj zakończone", false);
        var raport = Motyw.Przycisk("Raport dnia", false);
        var wyslijRaport = Motyw.Przycisk("Wyślij raport", false);
        _sortowanie.Items.AddRange(new object[] { "Status i najnowsze", "Najnowsze awizacje", "Data awizacji", "Alfabetycznie" });
        _sortowanie.SelectedIndex = 0;
        _sortowanie.SelectedIndexChanged += (_, _) => Odswiez();
        var odswiez = Motyw.Przycisk("Odśwież teraz", false);
        wpusc.Click += (_, _) => Wpusc();
        wypusc.Click += (_, _) => Wypusc();
        drukuj.Click += (_, _) => { var a = Zaznaczona(); if (a != null) Druk.Drukuj(a, this); };
        pdf.Click += (_, _) => { var a = Zaznaczona(); if (a != null) Druk.ZapiszPdf(a, this); };
        usun.Click += (_, _) => Usun();
        konto.Click += (_, _) => UstawKonto();
        odswiez.Click += async (_, _) => await PobierzAsync();
        szczegoly.Click += (_, _) => PokazSzczegoly();
        archiwizuj.Click += (_, _) => ArchiwizujDzien();
        raport.Click += (_, _) => EksportujRaport();
        wyslijRaport.Click += async (_, _) => await WyslijRaportAsync();
        przyciski.Controls.AddRange(new Control[] { wpusc, wypusc, drukuj, pdf, szczegoly, archiwizuj, raport, wyslijRaport, usun, odswiez, konto, _sortowanie });

        var srodek = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 6, 14, 0) };
        srodek.Controls.Add(_zakladki);

        Controls.Add(srodek);
        Controls.Add(przyciski);
        Controls.Add(_stan);
        Controls.Add(liczniki);
        Controls.Add(Motyw.Naglowek("SK nexilis · Ochrona", $"odświeżanie co {CoIleSekund} s"));
    }

    private Awizacja Zaznaczona()
    {
        if (_zakladki.SelectedIndex < 0 || _zakladki.SelectedIndex >= 3) return null;
        var okres = (Okres)_zakladki.SelectedIndex;
        var g = _tabele[okres];
        return g.CurrentRow?.Tag as Awizacja;
    }

    private void Wpusc()
    {
        var a = Zaznaczona();
        if (a == null || a.Status == Status.NaZakladzie) return;
        a.Status = Status.NaZakladzie;
        a.Wjazd = DateTime.Now;
        Zapisz();
    }

    private void Wypusc()
    {
        var a = Zaznaczona();
        if (a == null || a.Status != Status.NaZakladzie) return;
        a.Status = Status.PozaZakladem;
        a.Wyjazd = DateTime.Now;
        Zapisz();
    }

    private void Usun()
    {
        var a = Zaznaczona() ?? (_zakladki.SelectedIndex == 3 ? _archiwumGrid.CurrentRow?.Tag as Awizacja : null);
        if (a == null) return;
        if (MessageBox.Show(this, $"Usunąć awizację: {a.Opis}?", "Usuń", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        if (_zakladki.SelectedIndex == 3) _baza.Archiwum.Remove(a); else _baza.Awizacje.Remove(a);
        Zapisz();
    }

    private void PokazSzczegoly(Awizacja a = null)
    {
        a ??= Zaznaczona();
        if (a == null) return;
        var osoby = a.Osoby ?? new List<OsobaAwizowana>();
        var tekst = $"Rodzaj: {a.RodzajTekst}\r\nKierowca / osoba: {a.Imie}\r\nFirma: {a.Firma}\r\nPojazd: {a.NumerRejestracyjny}\r\nPrzepustka: {a.NumerPrzepustki}\r\nOkres: {a.DataOd:dd.MM.yyyy} – {a.DataDo:dd.MM.yyyy}\r\nStatus: {a.StatusTekst}\r\nWjazd: {a.Wjazd?.ToString("dd.MM.yyyy HH:mm") ?? "—"}\r\nWyjazd: {a.Wyjazd?.ToString("dd.MM.yyyy HH:mm") ?? "—"}\r\n\r\nOSOBY DODATKOWE:\r\n" +
            (osoby.Count == 0 ? "—" : string.Join("\r\n", osoby.Select(o => $"{o.ImieNazwisko} · przepustka: {o.NumerPrzepustki}"))) +
            $"\r\n\r\nUWAGI:\r\n{a.Uwagi}\r\n\r\nADNOTACJA:\r\n{a.Adnotacja}";
        using var d = new Form { Text = "Szczegóły awizacji", Width = 620, Height = 620, StartPosition = FormStartPosition.CenterParent, Font = Motyw.Czcionka, BackColor = Color.White };
        var t = new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, Text = tekst, Font = new Font("Segoe UI", 11f), BorderStyle = BorderStyle.None, BackColor = Color.White };
        var ok = Motyw.Przycisk("Zamknij");
        ok.Click += (_, _) => d.Close();
        var p = new Panel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(12) }; p.Controls.Add(ok);
        d.Controls.Add(t); d.Controls.Add(p); d.ShowDialog(this);
    }

    private void ArchiwizujDzien()
    {
        var doArchiwum = _baza.Awizacje.Where(a => a.Status == Status.PozaZakladem && a.DataDo.Date <= DateTime.Today).ToList();
        if (doArchiwum.Count == 0)
        {
            MessageBox.Show(this, "Nie ma zakończonych awizacji do archiwizacji.", "Archiwum");
            return;
        }
        if (MessageBox.Show(this, $"Przenieść {doArchiwum.Count} zakończonych awizacji do archiwum?", "Archiwizacja", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _baza.Archiwum.AddRange(doArchiwum);
        foreach (var a in doArchiwum) _baza.Awizacje.Remove(a);
        Zapisz();
        OdswiezArchiwum();
    }

    private void OdswiezArchiwum()
    {
        _archiwumGrid.Rows.Clear();
        foreach (var a in _baza.Archiwum.OrderByDescending(x => x.DataOd))
        {
            int i = _archiwumGrid.Rows.Add(a.DataOd.ToString("dd.MM.yyyy"), a.Opis, a.StatusTekst, a.NumerPrzepustki);
            _archiwumGrid.Rows[i].Tag = a;
        }
        if (_zakladki.TabPages.Count > 3) _zakladki.TabPages[3].Text = $"Archiwum ({_baza.Archiwum.Count})";
    }

    private string GenerujRaportTekst()
    {
        var dzis = _baza.Awizacje.Concat(_baza.Archiwum)
            .Where(a => (a.DataOd.Date <= DateTime.Today && a.DataDo.Date >= DateTime.Today) || a.Utworzono.Date == DateTime.Today)
            .OrderBy(a => a.Utworzono).ToList();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("SK nexilis — RAPORT AWIZACJI DNIA " + DateTime.Today.ToString("dd.MM.yyyy"));
        sb.AppendLine(new string('=', 72));
        foreach (var a in dzis)
        {
            sb.AppendLine($"{a.Utworzono:HH:mm} | {a.RodzajTekst} | {a.Opis} | {a.Firma} | {a.StatusTekst} | przepustka: {a.NumerPrzepustki}");
            if (a.Osoby?.Count > 0) foreach (var o in a.Osoby) sb.AppendLine($"    Osoba: {o.ImieNazwisko} | przepustka: {o.NumerPrzepustki}");
            if (!string.IsNullOrWhiteSpace(a.Uwagi)) sb.AppendLine("    Uwagi: " + a.Uwagi);
            if (!string.IsNullOrWhiteSpace(a.Adnotacja)) sb.AppendLine("    Adnotacja: " + a.Adnotacja);
        }
        sb.AppendLine(); sb.AppendLine("Liczba awizacji: " + dzis.Count);
        return sb.ToString();
    }

    private async Task WyslijRaportAsync()
    {
        if (_ust.Konto == null) { MessageBox.Show(this, "Najpierw skonfiguruj konto Gmail.", "Raport"); return; }
        using var d = new Form { Text = "Wyślij raport dnia", Width = 480, Height = 180, StartPosition = FormStartPosition.CenterParent, Font = Motyw.Czcionka };
        var adres = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Adres e-mail odbiorcy (kilka adresów oddziel średnikiem)" };
        var ok = Motyw.Przycisk("Wyślij"); var cancel = Motyw.Przycisk("Anuluj", false);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(10) }; panel.Controls.AddRange(new Control[] { ok, cancel });
        d.Controls.Add(panel); d.Controls.Add(adres);
        ok.Click += (_, _) => { if (adres.Text.Contains('@')) d.DialogResult = DialogResult.OK; };
        cancel.Click += (_, _) => d.DialogResult = DialogResult.Cancel;
        if (d.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            await Poczta.WyslijTekstAsync(_ust.Konto, adres.Text.Trim(), $"SK nexilis — raport dnia {DateTime.Today:dd.MM.yyyy}", GenerujRaportTekst());
            MessageBox.Show(this, "Raport został wysłany.", "Raport dnia", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show(this, "Nie udało się wysłać raportu: " + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void EksportujRaport()
    {
        using var dialog = new SaveFileDialog { Filter = "Raport tekstowy (*.txt)|*.txt", FileName = $"Raport-awizacji-{DateTime.Today:yyyy-MM-dd}.txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.WriteAllText(dialog.FileName, GenerujRaportTekst(), System.Text.Encoding.UTF8);
        MessageBox.Show(this, $"Zapisano raport: {dialog.FileName}", "Raport dnia", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Zapisz()
    {
        _magBaza.Zapisz(_baza);
        Odswiez();
    }

    private void UstawKonto()
    {
        using var d = new KontoDialog(_ust.Konto);
        if (d.ShowDialog(this) != DialogResult.OK) return;
        _ust.Konto = d.Wynik;
        _magUst.Zapisz(_ust);
        _ = PobierzAsync();
    }

    private async Task PobierzAsync()
    {
        if (_pobieranie || _ust.Konto == null) return;
        _pobieranie = true;
        try
        {
            var nowe = await Task.Run(() => Poczta.PobierzAsync(_ust.Konto));
            int dodane = 0;
            foreach (var a in nowe)
            {
                if (_baza.Awizacje.Any(x => x.Id == a.Id)) continue;
                _baza.Awizacje.Add(a);
                dodane++;
            }
            if (dodane > 0)
            {
                _magBaza.Zapisz(_baza);
                Odswiez();
                SystemSounds.Exclamation.Play();
                WindowState = WindowState == FormWindowState.Minimized ? FormWindowState.Normal : WindowState;
                Activate();
            }
            _stan.ForeColor = Color.Gray;
            _stan.Text = $"Ostatnie sprawdzenie poczty: {DateTime.Now:HH:mm:ss}" + (dodane > 0 ? $" · nowych awizacji: {dodane}" : "");
        }
        catch (Exception ex)
        {
            _stan.ForeColor = Motyw.Czerwony;
            _stan.Text = "Błąd poczty: " + ex.Message;
        }
        finally { _pobieranie = false; }
    }

    private void Odswiez()
    {
        foreach (var (okres, g) in _tabele)
        {
            var zaznaczony = (g.CurrentRow?.Tag as Awizacja)?.Id;
            g.Rows.Clear();
            var bazowa = _baza.Awizacje.Where(a => a.Okres == okres);
            var lista = (_sortowanie.SelectedIndex switch
            {
                1 => bazowa.OrderByDescending(a => a.Utworzono),
                2 => bazowa.OrderBy(a => a.DataOd).ThenBy(a => a.Imie),
                3 => bazowa.OrderBy(a => a.Imie),
                _ => bazowa.OrderBy(a => a.Status == Status.Nowa ? 0 : a.Status == Status.NaZakladzie ? 1 : 2).ThenByDescending(a => a.Utworzono)
            }).ToList();
            foreach (var a in lista)
            {
                int i = g.Rows.Add(a.StatusTekst, a.RodzajTekst, a.NumerRejestracyjny, a.Imie, a.Firma,
                    a.Okres == Okres.Dzienna ? a.DataOd.ToString("dd.MM.yyyy") : $"{a.DataOd:dd.MM} – {a.DataDo:dd.MM.yyyy}",
                    a.NumerPrzepustki, a.Rodzaj == Rodzaj.Wieloosobowa ? (1 + (a.Osoby?.Count ?? 0)).ToString() : "1");
                var w = g.Rows[i];
                w.Tag = a;
                if (a.Status == Status.Nowa) w.DefaultCellStyle.BackColor = Motyw.JasnyPomaranczowy;
                else if (a.Status == Status.NaZakladzie) w.DefaultCellStyle.BackColor = Motyw.JasnyZielony;
                if (a.Id == zaznaczony) { g.CurrentCell = w.Cells[0]; }
            }
            var strona = _zakladki.TabPages[okres.ToString()];
            var tytul = okres switch { Okres.Dzienna => "Dzienne", Okres.Tygodniowa => "Tygodniowe", _ => "Długoterminowe" };
            strona.Text = $"{tytul} ({lista.Count()})";
        }

        _licznikAut.Text = _baza.Awizacje.Count(a => a.Status == Status.NaZakladzie && a.Rodzaj == Rodzaj.Pojazd).ToString();
        _licznikOsob.Text = _baza.Awizacje.Where(a => a.Status == Status.NaZakladzie && a.Rodzaj != Rodzaj.Pojazd).Sum(a => 1 + (a.Osoby?.Count ?? 0)).ToString();
        _licznikNowych.Text = _baza.Awizacje.Count(a => a.Status == Status.Nowa).ToString();
        OdswiezArchiwum();
    }
}

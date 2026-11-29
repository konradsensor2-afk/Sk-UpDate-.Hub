using SK.Shared;

namespace SK.Awizacje;

public class Ustawienia
{
    public List<Konto> Konta { get; set; } = new();
    public string EmailOchrony { get; set; } = "";
    public string OstatnieKonto { get; set; } = "";
    public List<string> ZapamietaneEmaile { get; set; } = new();
}

public class Historia
{
    public List<Awizacja> Wyslane { get; set; } = new();
}

public class OknoGlowne : Form
{
    private readonly Magazyn<Ustawienia> _magUst = new("Awizacje", "ustawienia.json");
    private readonly Magazyn<Historia> _magHist = new("Awizacje", "historia.json");
    private Ustawienia _ust;
    private Historia _hist;

    private readonly ComboBox _rodzaj = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _imie = new();
    private readonly TextBox _firma = new();
    private readonly TextBox _rej = new();
    private readonly DateTimePicker _data = new() { Format = DateTimePickerFormat.Short };
    private readonly ComboBox _okres = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dataDo = new() { Format = DateTimePickerFormat.Short };
    private readonly Label _etDo = new() { Text = "Data do" };
    private readonly TextBox _osoby = new() { Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _uwagi = new() { Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _adnotacja = new() { Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _przepustka = new() { ForeColor = Motyw.Zielony, Font = Motyw.Pogrubiona, BackColor = Motyw.JasnyZielony };
    private readonly ComboBox _konto = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _doEmail = new();
    private readonly Label _komunikat = new() { AutoSize = false, Height = 28, Dock = DockStyle.Bottom, ForeColor = Motyw.Czerwony };
    private readonly DataGridView _siatka = new() { Dock = DockStyle.Fill };
    private readonly Label _etRej = new() { Text = "Numer rejestracyjny" };
    private Button _wyslij;

    public OknoGlowne()
    {
        Text = "SK nexilis – Awizacje";
        Width = 1100;
        Height = 720;
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = Motyw.Czcionka;
        BackColor = Motyw.Tlo;
        try { Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath); } catch { }

        _ust = _magUst.Wczytaj();
        _hist = _magHist.Wczytaj();

        _rodzaj.Items.AddRange(new object[] { "Pojazd", "Osoba", "Wieloosobowa" });
        _okres.Items.AddRange(new object[] { "Dzienna", "Tygodniowa", "Długoterminowa" });
        _rodzaj.SelectedIndex = 0;
        _okres.SelectedIndex = 0;
        _rodzaj.SelectedIndexChanged += (_, _) => OdswiezPola();
        _okres.SelectedIndexChanged += (_, _) => OdswiezPola();
        _data.ValueChanged += (_, _) => UstawDataDo();

        ZbudujUklad();
        OdswiezKonta();
        _doEmail.Text = _ust.EmailOchrony;
        OdswiezPola();
        OdswiezHistorie();
        UstawPodpowiedzi();
    }

    private void ZbudujUklad()
    {
        var lewy = new Panel { Dock = DockStyle.Left, Width = 440, AutoScroll = true, BackColor = Color.White };
        int y = 12;

        void Dodaj(Control etykieta, Control pole)
        {
            etykieta.ForeColor = Color.Gray;
            etykieta.AutoSize = false;
            etykieta.SetBounds(16, y, 368, 20);
            int h = pole is TextBox tb && tb.Multiline ? 62 : 28;
            pole.SetBounds(16, y + 22, 400, h);
            pole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lewy.Controls.Add(etykieta);
            lewy.Controls.Add(pole);
            y += h + 34;
        }

        Dodaj(new Label { Text = "Rodzaj awizacji" }, _rodzaj);
        Dodaj(new Label { Text = "Imię i nazwisko" }, _imie);
        Dodaj(new Label { Text = "Firma" }, _firma);
        Dodaj(_etRej, _rej);
        Dodaj(new Label { Text = "Data awizacji" }, _data);
        Dodaj(new Label { Text = "Okres" }, _okres);
        Dodaj(_etDo, _dataDo);
        Dodaj(new Label { Text = "Numer przepustki osobowej kierowcy" }, _przepustka);
        Dodaj(new Label { Text = "Osoby dodatkowe — jedna osoba na wiersz: imię i nazwisko | nr przepustki" }, _osoby);
        Dodaj(new Label { Text = "Uwagi" }, _uwagi);
        Dodaj(new Label { Text = "Adnotacja dla ochrony" }, _adnotacja);
        Dodaj(new Label { Text = "Wyślij z konta Gmail" }, _konto);
        Dodaj(new Label { Text = "Adresy e-mail odbiorców (ochrona / biuro)" }, _doEmail);

        var przyciski = new FlowLayoutPanel { Location = new Point(16, y + 4), Size = new Size(368, 100) };
        _wyslij = Motyw.Przycisk("Wyślij awizację");
        var drukuj = Motyw.Przycisk("Podgląd wydruku", false);
        var pdf = Motyw.Przycisk("Zapisz PDF", false);
        var konta = Motyw.Przycisk("Konta Gmail", false);
        var dodajOsobe = Motyw.Przycisk("+ Dodaj osobę", false);
        dodajOsobe.Click += (_, _) => DodajOsobe();
        _wyslij.Click += async (_, _) => await WyslijAsync();
        drukuj.Click += (_, _) => { var a = Zbierz(); if (a != null) Druk.Drukuj(a, this); };
        pdf.Click += (_, _) => { var a = Zbierz(); if (a != null) Druk.ZapiszPdf(a, this); };
        konta.Click += (_, _) => DodajKonto();
        przyciski.Controls.AddRange(new Control[] { _wyslij, drukuj, pdf, konta, dodajOsobe });
        lewy.Controls.Add(przyciski);

        var prawy = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 10) };
        Motyw.StylTabeli(_siatka);
        _siatka.Columns.Add("data", "Wysłano");
        _siatka.Columns.Add("opis", "Pojazd / osoba");
        _siatka.Columns.Add("okres", "Okres");
        _siatka.Columns.Add("przepustka", "Przepustka");
        _siatka.CellDoubleClick += (_, e) => WczytajZHistorii(e.RowIndex);
        prawy.Controls.Add(_siatka);
        prawy.Controls.Add(new Label
        {
            Text = "Historia wysłanych awizacji (dwuklik = wczytaj do formularza)",
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.Gray
        });

        Controls.Add(prawy);
        Controls.Add(lewy);
        Controls.Add(_komunikat);
        Controls.Add(Motyw.Naglowek("SK nexilis · Awizacje", "Nowa awizacja"));
    }

    private void DodajOsobe()
    {
        using var d = new Form { Text = "Dodaj osobę", Width = 380, Height = 190, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, Font = Motyw.Czcionka };
        var imie = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Imię i nazwisko" };
        var przep = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Numer przepustki" };
        var ok = Motyw.Przycisk("Dodaj");
        var anuluj = Motyw.Przycisk("Anuluj", false);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(8) };
        panel.Controls.AddRange(new Control[] { ok, anuluj });
        d.Controls.Add(panel); d.Controls.Add(przep); d.Controls.Add(imie);
        ok.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(imie.Text)) { _osoby.AppendText(imie.Text.Trim() + " | " + przep.Text.Trim() + Environment.NewLine); d.DialogResult = DialogResult.OK; } };
        anuluj.Click += (_, _) => d.DialogResult = DialogResult.Cancel;
        d.ShowDialog(this);
    }

    private void OdswiezPola()
    {
        bool pojazd = _rodzaj.SelectedIndex == 0;
        _osoby.Enabled = _rodzaj.SelectedIndex == 2;
        _rej.Enabled = pojazd;
        _etRej.Enabled = pojazd;
        if (!pojazd) _rej.Text = "";
        bool zakres = _okres.SelectedIndex != 0;
        _dataDo.Visible = zakres;
        _etDo.Visible = zakres;
        UstawDataDo();
    }

    private void UstawDataDo()
    {
        switch (_okres.SelectedIndex)
        {
            case 0: _dataDo.Value = _data.Value; break;
            case 1: _dataDo.Value = _data.Value.AddDays(6); break;
            default:
                if (_dataDo.Value <= _data.Value) _dataDo.Value = _data.Value.AddMonths(3);
                break;
        }
    }

    private void OdswiezKonta()
    {
        _konto.Items.Clear();
        foreach (var k in _ust.Konta) _konto.Items.Add(k);
        if (_konto.Items.Count > 0)
        {
            var ost = _ust.Konta.FindIndex(k => k.Email == _ust.OstatnieKonto);
            _konto.SelectedIndex = ost >= 0 ? ost : 0;
        }
    }

    private void DodajKonto()
    {
        using var d = new KontoDialog();
        if (d.ShowDialog(this) != DialogResult.OK) return;
        _ust.Konta.RemoveAll(k => k.Email.Equals(d.Wynik.Email, StringComparison.OrdinalIgnoreCase));
        _ust.Konta.Add(d.Wynik);
        _ust.OstatnieKonto = d.Wynik.Email;
        _magUst.Zapisz(_ust);
        OdswiezKonta();
    }

    private Awizacja Zbierz()
    {
        _komunikat.ForeColor = Motyw.Czerwony;
        if (string.IsNullOrWhiteSpace(_imie.Text)) { _komunikat.Text = "  Wpisz imię i nazwisko."; return null; }
        if (_rodzaj.SelectedIndex == 0 && string.IsNullOrWhiteSpace(_rej.Text)) { _komunikat.Text = "  Wpisz numer rejestracyjny."; return null; }
        if (_rodzaj.SelectedIndex != 0 && string.IsNullOrWhiteSpace(_firma.Text)) { _komunikat.Text = "  Wpisz firmę."; return null; }
        if (_rodzaj.SelectedIndex == 2 && !_osoby.Lines.Any(l => !string.IsNullOrWhiteSpace(l))) { _komunikat.Text = "  Dodaj przynajmniej jedną osobę."; return null; }
        _komunikat.Text = "";
        return new Awizacja
        {
            Rodzaj = _rodzaj.SelectedIndex switch { 0 => Rodzaj.Pojazd, 2 => Rodzaj.Wieloosobowa, _ => Rodzaj.Osoba },
            Imie = _imie.Text.Trim(),
            Firma = _firma.Text.Trim(),
            NumerRejestracyjny = _rej.Text.Trim().ToUpper(),
            NumerPrzepustki = _przepustka.Text.Trim(),
            Osoby = _osoby.Lines.Where(l => !string.IsNullOrWhiteSpace(l)).Select(l => {
                var parts = l.Split('|', 2);
                return new OsobaAwizowana { ImieNazwisko = parts[0].Trim(), NumerPrzepustki = parts.Length > 1 ? parts[1].Trim() : "" };
            }).ToList(),
            Uwagi = _uwagi.Text.Trim(),
            Adnotacja = _adnotacja.Text.Trim(),
            DataOd = _data.Value.Date,
            DataDo = _okres.SelectedIndex == 0 ? _data.Value.Date : _dataDo.Value.Date,
            Okres = (Okres)_okres.SelectedIndex
        };
    }

    private async Task WyslijAsync()
    {
        var a = Zbierz();
        if (a == null) return;
        if (_konto.SelectedItem is not Konto konto) { _komunikat.Text = "  Dodaj konto Gmail (przycisk „Konta Gmail”)."; return; }
        var doEmail = _doEmail.Text.Trim();
        if (!doEmail.Contains('@')) { _komunikat.Text = "  Wpisz adres e-mail ochrony."; return; }

        _wyslij.Enabled = false;
        _komunikat.ForeColor = Color.Gray;
        _komunikat.Text = "  Wysyłanie…";
        try
        {
            a.Nadawca = konto.Email;
            await Poczta.WyslijAsync(konto, doEmail, a);
            _hist.Wyslane.Insert(0, a);
            _magHist.Zapisz(_hist);
            _ust.EmailOchrony = doEmail;
            if (!_ust.ZapamietaneEmaile.Contains(doEmail, StringComparer.OrdinalIgnoreCase)) _ust.ZapamietaneEmaile.Add(doEmail);
            _ust.OstatnieKonto = konto.Email;
            _magUst.Zapisz(_ust);
            OdswiezHistorie();
            UstawPodpowiedzi();
            _komunikat.ForeColor = Motyw.Zielony;
            _komunikat.Text = "  Awizacja wysłana do ochrony.";
        }
        catch (Exception ex)
        {
            _komunikat.ForeColor = Motyw.Czerwony;
            _komunikat.Text = "  Nie udało się wysłać: " + ex.Message;
        }
        finally { _wyslij.Enabled = true; }
    }

    private void OdswiezHistorie()
    {
        _siatka.Rows.Clear();
        foreach (var a in _hist.Wyslane.Take(300))
            _siatka.Rows.Add(a.Utworzono.ToString("dd.MM HH:mm"), a.Opis, a.OkresTekst, a.NumerPrzepustki);
    }

    private void WczytajZHistorii(int wiersz)
    {
        if (wiersz < 0 || wiersz >= _hist.Wyslane.Count) return;
        var a = _hist.Wyslane[wiersz];
        _rodzaj.SelectedIndex = (int)a.Rodzaj;
        _imie.Text = a.Imie;
        _firma.Text = a.Firma;
        _rej.Text = a.NumerRejestracyjny;
        _przepustka.Text = a.NumerPrzepustki;
        _osoby.Text = string.Join(Environment.NewLine, a.Osoby.Select(o => o.ImieNazwisko + " | " + o.NumerPrzepustki));
        _uwagi.Text = a.Uwagi; _adnotacja.Text = a.Adnotacja;
        _okres.SelectedIndex = (int)a.Okres;
        _data.Value = DateTime.Today;
    }

    /// <summary>Zapamiętane osoby, firmy i samochody podpowiadają się przy wpisywaniu.</summary>
    private void UstawPodpowiedzi()
    {
        void Ustaw(TextBox pole, IEnumerable<string> wartosci)
        {
            var kol = new AutoCompleteStringCollection();
            kol.AddRange(wartosci.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray());
            pole.AutoCompleteCustomSource = kol;
            pole.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            pole.AutoCompleteSource = AutoCompleteSource.CustomSource;
        }
        Ustaw(_imie, _hist.Wyslane.Select(a => a.Imie));
        Ustaw(_firma, _hist.Wyslane.Select(a => a.Firma));
        Ustaw(_rej, _hist.Wyslane.Select(a => a.NumerRejestracyjny));
        var emaile = new AutoCompleteStringCollection(); emaile.AddRange(_ust.ZapamietaneEmaile.Distinct().ToArray()); _doEmail.AutoCompleteCustomSource = emaile; _doEmail.AutoCompleteMode = AutoCompleteMode.SuggestAppend; _doEmail.AutoCompleteSource = AutoCompleteSource.CustomSource;
    }
}

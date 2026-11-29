namespace SK.Shared;

/// <summary>Okno dodawania / edycji konta Gmail (adres + hasło aplikacji).</summary>
public class KontoDialog : Form
{
    private readonly TextBox _email = new() { Dock = DockStyle.Top };
    private readonly TextBox _haslo = new() { Dock = DockStyle.Top, UseSystemPasswordChar = true };
    private readonly Label _status = new() { Dock = DockStyle.Top, Height = 40, ForeColor = Motyw.Czerwony };

    public Konto Wynik { get; private set; }

    public KontoDialog(Konto istniejace = null)
    {
        Text = "Konto Gmail";
        Width = 440;
        Height = 360;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = Motyw.Czcionka;
        BackColor = Motyw.Tlo;

        var info = new Label
        {
            Dock = DockStyle.Top,
            Height = 70,
            Text = "Wpisz adres Gmail i hasło aplikacji (16 znaków). " +
                   "Hasło aplikacji utworzysz w koncie Google: Bezpieczeństwo → Weryfikacja dwuetapowa → Hasła aplikacji."
        };

        var ok = Motyw.Przycisk("Sprawdź i zapisz");
        var anuluj = Motyw.Przycisk("Anuluj", false);
        var przyciski = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(12, 8, 0, 0) };
        przyciski.Controls.AddRange(new Control[] { ok, anuluj });

        var kolumna = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 0) };
        kolumna.Controls.Add(_status);
        kolumna.Controls.Add(_haslo);
        kolumna.Controls.Add(new Label { Text = "Hasło aplikacji", Dock = DockStyle.Top, Height = 24 });
        kolumna.Controls.Add(_email);
        kolumna.Controls.Add(new Label { Text = "Adres Gmail", Dock = DockStyle.Top, Height = 24 });
        kolumna.Controls.Add(info);

        Controls.Add(kolumna);
        Controls.Add(przyciski);
        Controls.Add(Motyw.Naglowek("Konto Gmail"));

        if (istniejace != null) { _email.Text = istniejace.Email; _haslo.Text = istniejace.Haslo; }

        anuluj.Click += (_, _) => DialogResult = DialogResult.Cancel;
        ok.Click += async (_, _) =>
        {
            var konto = new Konto { Email = _email.Text.Trim() };
            konto.Haslo = _haslo.Text.Replace(" ", "");
            if (!konto.Email.Contains('@') || konto.Haslo.Length < 8)
            {
                _status.Text = "Podaj adres e-mail i hasło aplikacji.";
                return;
            }
            ok.Enabled = false;
            _status.ForeColor = Color.Gray;
            _status.Text = "Sprawdzam logowanie…";
            try
            {
                await Poczta.SprawdzLogowanieAsync(konto);
                Wynik = konto;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                _status.ForeColor = Motyw.Czerwony;
                _status.Text = "Nie udało się zalogować: " + ex.Message;
                ok.Enabled = true;
            }
        };
    }
}

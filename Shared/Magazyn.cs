using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SK.Shared;

/// <summary>Dane logowania do konta Gmail (hasło aplikacji Google).</summary>
public class Konto
{
    public string Email { get; set; } = "";
    /// <summary>Hasło zaszyfrowane DPAPI (tylko dla tego użytkownika Windows).</summary>
    public string HasloZaszyfrowane { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public string Haslo
    {
        get => Chron.Odszyfruj(HasloZaszyfrowane);
        set => HasloZaszyfrowane = Chron.Zaszyfruj(value);
    }

    public override string ToString() => Email;
}

public static class Chron
{
    public static string Zaszyfruj(string tekst)
    {
        if (string.IsNullOrEmpty(tekst)) return "";
        var dane = ProtectedData.Protect(Encoding.UTF8.GetBytes(tekst), null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(dane);
    }

    public static string Odszyfruj(string zaszyfrowane)
    {
        if (string.IsNullOrEmpty(zaszyfrowane)) return "";
        try
        {
            var dane = ProtectedData.Unprotect(Convert.FromBase64String(zaszyfrowane), null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(dane);
        }
        catch { return ""; }
    }
}

/// <summary>Prosty zapis JSON w %AppData%\SKnexilis\&lt;program&gt;\.</summary>
public class Magazyn<T> where T : new()
{
    private readonly string _sciezka;
    private static readonly JsonSerializerOptions Opcje = new() { WriteIndented = true };

    public Magazyn(string program, string plik)
    {
        var katalog = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SKnexilis", program);
        Directory.CreateDirectory(katalog);
        _sciezka = Path.Combine(katalog, plik);
    }

    public T Wczytaj()
    {
        try
        {
            if (File.Exists(_sciezka))
                return JsonSerializer.Deserialize<T>(File.ReadAllText(_sciezka)) ?? new T();
        }
        catch { }
        return new T();
    }

    public void Zapisz(T dane)
    {
        var tmp = _sciezka + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(dane, Opcje));
        File.Move(tmp, _sciezka, true);
    }
}

using System.Text.Json;

namespace SapAttachmentDownloader.Core;

/// <summary>
/// Liest die Buchungskreise aus der Konfiguration bzw. aus einer Texteingabe.
/// Von WinForms und ConsoleJob gemeinsam genutzt.
/// </summary>
public static class CompanyCodeReader
{
    private static readonly char[] Separators = { ',', ';', ' ', '\t', '\r', '\n' };

    /// <summary>
    /// Liest "CompanyCodes" (Array) aus der "Sap"-Sektion. Fehlt der Eintrag, wird das fruehere
    /// Einzelfeld "CompanyCode" gelesen, damit aeltere appsettings.json weiter funktionieren.
    /// </summary>
    public static List<string> Read(JsonElement sapSection)
    {
        if (sapSection.TryGetProperty("CompanyCodes", out var list) && list.ValueKind == JsonValueKind.Array)
            return Parse(string.Join(",", list.EnumerateArray().Select(e => e.GetString())));

        return sapSection.TryGetProperty("CompanyCode", out var single)
            ? Parse(single.GetString())
            : new List<string>();
    }

    /// <summary>Zerlegt z.B. "1010, 2000; 3000" in einzelne Buchungskreise (ohne Duplikate).</summary>
    public static List<string> Parse(string? input) =>
        (input ?? string.Empty)
            .Split(Separators, StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}

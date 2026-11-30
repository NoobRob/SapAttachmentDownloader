using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Nodes;
using SapAttachmentDownloader.Core;
using SapAttachmentDownloader.Core.Models;

namespace SapAttachmentDownloader.WinForms;

// Das Layout liegt in MainForm.Designer.cs und wird im Visual-Studio-Designer bearbeitet.
// Diese Datei enthaelt nur die Logik.
public partial class MainForm : Form
{
    private static readonly InvoiceDocument SampleInvoice = new()
    {
        SupplierInvoice = "5105600186",
        SupplierReference = "RE-2026-001",
        Supplier = "1000000123",
        SupplierName = "Musterlieferant GmbH",
        CompanyCode = "1010",
        FiscalYear = "2026",
        AccountingDocumentType = "RE",
        PostingDate = new DateTime(2026, 3, 15),
        DocumentDate = new DateTime(2026, 3, 10),
        InvoiceGrossAmount = 1234.56m,
        DocumentCurrency = "EUR",
    };

    private static readonly AttachmentOriginal SampleAttachment = new()
    {
        FileName = "Rechnung.pdf",
        ArchiveDocumentID = "0090000123",
        LinkedSAPObjectKey = "51056001862026",
    };

    private BindingList<InvoiceDocument> _invoices = new();
    private SapApiOptions? _options;

    // Nicht in der GUI editierbar, nur aus der appsettings.json; fehlen sie dort, gelten
    // die Standardwerte aus SapApiOptions.
    private List<string> _invoiceDocumentTypes = new SapApiOptions().InvoiceDocumentTypes;
    private string _businessObjectTypeName = new SapApiOptions().BusinessObjectTypeName;

    public MainForm()
    {
        InitializeComponent();

        fileNaming.Initialize(
            "Dateibenennung",
            "Original-Dateiname aus SAP",
            "Benutzerdefiniert",
            FileNameBuilder.Catalog.Select(f => (f.Key, f.DisplayName)).ToList(),
            " - ", "yyyyMMdd",
            "Tipp: Über \"Text hinzufügen\" können Sie an beliebiger Stelle einen freien Text einfügen " +
            "(z. B. \"Eingangsrechnung\") und mit ▲/▼ einsortieren. Ein Anhang-Feld wie \"Original-Dateiname\" " +
            "einbeziehen, um mehrere Anhänge pro Rechnung unterscheidbar zu machen.");

        folderNaming.Initialize(
            "Zielordner",
            "Alle Dateien in einem gemeinsamen Ordner",
            "Rechnungs-Unterordner",
            FolderNameBuilder.Catalog.Select(f => (f.Key, f.DisplayName)).ToList(),
            "_", "yyyyMMdd",
            "Tipp: Bei \"Alle Dateien in einem gemeinsamen Ordner\" entfaellt der Unterordner - " +
            "alle heruntergeladenen Dateien landen direkt im Zielordner.");

        // Default fuer die Ordnerbenennung reproduziert das bisherige, fest verdrahtete
        // Verhalten (Unterordner "Rechnungsnummer_Lieferant-Nr."), damit ohne appsettings.json
        // oder ohne "FolderNaming"-Sektion nichts anders funktioniert als zuvor.
        var folderDefaults = new FolderNamingOptions();
        folderNaming.Apply(folderDefaults.Mode == FolderNamingMode.Custom, folderDefaults.Segments, folderDefaults.Separator, folderDefaults.DateFormat);

        fileNaming.Changed += UpdateFilePreview;
        folderNaming.Changed += UpdateFolderPreview;
        txtOutputFolder.TextChanged += (_, _) => UpdateFolderPreview();
        btnSaveNaming.Click += (_, _) => SaveSettingsToAppSettings();

        // Nicht im Designer setzbar (wird dort beim Speichern entfernt).
        grid.AutoGenerateColumns = false;
        grid.DataSource = _invoices;
        LoadSettingsFromAppSettings();
        UpdateFilePreview();
        UpdateFolderPreview();

        btnBrowseFolder.Click += (_, _) => BrowseFolder();
        btnLoadInvoices.Click += async (_, _) => await LoadInvoicesAsync();
        btnCheckAndDownload.Click += async (_, _) => await CheckAndDownloadAsync();
    }

    private void UpdateFilePreview()
    {
        var invoice = _invoices.Count > 0 ? _invoices[0] : SampleInvoice;
        var example = FileNameBuilder.Build(invoice, SampleAttachment, BuildFileNamingOptions());
        fileNaming.Preview.Text = $"Vorschau: {example}";
    }

    private void UpdateFolderPreview()
    {
        var invoice = _invoices.Count > 0 ? _invoices[0] : SampleInvoice;
        var baseOutput = string.IsNullOrWhiteSpace(txtOutputFolder.Text) ? "<Zielordner>" : txtOutputFolder.Text;
        var example = FolderNameBuilder.Build(baseOutput, invoice, BuildFolderNamingOptions());
        folderNaming.Preview.Text = $"Vorschau: {example}";
    }

    private FileNamingOptions BuildFileNamingOptions() => new()
    {
        Mode = fileNaming.IsMode2 ? FileNamingMode.Custom : FileNamingMode.Original,
        Segments = fileNaming.BuildSegments(),
        Separator = fileNaming.Separator.Text,
        DateFormat = string.IsNullOrWhiteSpace(fileNaming.DateFormat.Text) ? "yyyyMMdd" : fileNaming.DateFormat.Text,
    };

    private FolderNamingOptions BuildFolderNamingOptions() => new()
    {
        Mode = folderNaming.IsMode2 ? FolderNamingMode.Custom : FolderNamingMode.Flat,
        Segments = folderNaming.BuildSegments(),
        Separator = folderNaming.Separator.Text,
        DateFormat = string.IsNullOrWhiteSpace(folderNaming.DateFormat.Text) ? "yyyyMMdd" : folderNaming.DateFormat.Text,
    };

    private void SaveSettingsToAppSettings()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            var text = File.Exists(path) ? File.ReadAllText(path) : "{}";
            var root = JsonNode.Parse(text, documentOptions: new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip }) as JsonObject
                ?? new JsonObject();

            var fileNaming = BuildFileNamingOptions();
            root["FileNaming"] = SegmentsToJson(fileNaming.Mode.ToString(), fileNaming.Segments, fileNaming.Separator, fileNaming.DateFormat);

            var folderNaming = BuildFolderNamingOptions();
            root["FolderNaming"] = SegmentsToJson(folderNaming.Mode.ToString(), folderNaming.Segments, folderNaming.Separator, folderNaming.DateFormat);

            // Vorhandene Sektion weiterverwenden, damit nicht in der GUI gezeigte Werte
            // (z.B. InvoiceDocumentTypes) erhalten bleiben.
            if (root["Sap"] is not JsonObject sap)
                root["Sap"] = sap = new JsonObject();

            sap["Host"] = txtHost.Text.Trim();
            sap["Username"] = txtUsername.Text.Trim();
            // Nur fuer den Testbetrieb: Kennwort liegt im Klartext in der appsettings.json.
            sap["Password"] = txtPassword.Text;
            sap["CompanyCodes"] = new JsonArray(CompanyCodeReader.Parse(txtCompanyCodes.Text)
                .Select(c => (JsonNode?)JsonValue.Create(c)).ToArray());
            sap.Remove("CompanyCode"); // frueheres Einzelfeld ersetzen
            sap["FiscalYear"] = txtFiscalYear.Text.Trim();
            sap["OutputFolder"] = txtOutputFolder.Text.Trim();

            var tempPath = path + ".tmp";
            File.WriteAllText(tempPath, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tempPath, path, overwrite: true);

            Log("Einstellungen gespeichert.");
        }
        catch (Exception ex)
        {
            Log($"Fehler beim Speichern der Einstellungen: {ex.Message}");
        }
    }

    private static JsonObject SegmentsToJson(string mode, List<NamingSegment> segments, string separator, string dateFormat)
    {
        var segmentsArray = new JsonArray();
        foreach (var segment in segments)
        {
            segmentsArray.Add(new JsonObject
            {
                ["Type"] = segment.Type.ToString(),
                ["Value"] = segment.Value,
            });
        }

        return new JsonObject
        {
            ["Mode"] = mode,
            ["Segments"] = segmentsArray,
            ["Separator"] = separator,
            ["DateFormat"] = dateFormat,
        };
    }

    private void LoadSettingsFromAppSettings()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path)) return;

            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            var sap = doc.RootElement.GetProperty("Sap");

            txtHost.Text = sap.GetProperty("Host").GetString() ?? "";
            txtUsername.Text = sap.GetProperty("Username").GetString() ?? "";
            txtPassword.Text = sap.TryGetProperty("Password", out var password) ? password.GetString() ?? "" : "";
            txtCompanyCodes.Text = string.Join(", ", CompanyCodeReader.Read(sap));
            txtFiscalYear.Text = sap.GetProperty("FiscalYear").GetString() ?? "";
            txtOutputFolder.Text = sap.GetProperty("OutputFolder").GetString() ?? "";

            if (sap.TryGetProperty("InvoiceDocumentTypes", out var types) && types.ValueKind == JsonValueKind.Array)
            {
                var list = types.EnumerateArray()
                    .Select(e => e.GetString()?.Trim() ?? "")
                    .Where(t => t.Length > 0)
                    .ToList();
                if (list.Count > 0) _invoiceDocumentTypes = list;
            }

            if (sap.TryGetProperty("BusinessObjectTypeName", out var objectType) &&
                !string.IsNullOrWhiteSpace(objectType.GetString()))
            {
                _businessObjectTypeName = objectType.GetString()!.Trim();
            }

            var fileOpts = FileNamingOptionsReader.Read(doc.RootElement);
            fileNaming.Apply(fileOpts.Mode == FileNamingMode.Custom, fileOpts.Segments, fileOpts.Separator, fileOpts.DateFormat);

            var folderOpts = FolderNamingOptionsReader.Read(doc.RootElement);
            folderNaming.Apply(folderOpts.Mode == FolderNamingMode.Custom, folderOpts.Segments, folderOpts.Separator, folderOpts.DateFormat);
        }
        catch (Exception ex)
        {
            Log($"appsettings.json konnte nicht gelesen werden: {ex.Message}");
        }
    }

    private void BrowseFolder()
    {
        using var dialog = new FolderBrowserDialog { SelectedPath = txtOutputFolder.Text };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            txtOutputFolder.Text = dialog.SelectedPath;
        }
    }

    private bool TryBuildOptions(out SapApiOptions options)
    {
        options = new SapApiOptions
        {
            Host = txtHost.Text.Trim(),
            Username = txtUsername.Text.Trim(),
            Password = txtPassword.Text,
            CompanyCodes = CompanyCodeReader.Parse(txtCompanyCodes.Text),
            FiscalYear = txtFiscalYear.Text.Trim(),
            OutputFolder = txtOutputFolder.Text.Trim(),
            InvoiceDocumentTypes = _invoiceDocumentTypes,
            BusinessObjectTypeName = _businessObjectTypeName,
        };

        if (string.IsNullOrWhiteSpace(options.Host) ||
            string.IsNullOrWhiteSpace(options.Username) ||
            string.IsNullOrWhiteSpace(options.Password) ||
            options.CompanyCodes.Count == 0 ||
            string.IsNullOrWhiteSpace(options.FiscalYear))
        {
            MessageBox.Show(this, "Bitte Host, Benutzer, Kennwort, mindestens einen Buchungskreis und Geschäftsjahr ausfüllen.",
                "Angaben unvollständig", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private async Task LoadInvoicesAsync()
    {
        if (!TryBuildOptions(out var options)) return;
        _options = options;

        SetBusy(true);
        try
        {
            using var client = new SapODataClient(options);
            var service = new InvoiceListService(client, options);
            var progress = new Progress<string>(Log);

            var result = await service.GetInvoicesAsync(progress);

            _invoices = new BindingList<InvoiceDocument>(result);
            grid.DataSource = _invoices;

            Log($"Fertig: {result.Count} eindeutige Rechnungen geladen.");
        }
        catch (Exception ex)
        {
            Log($"FEHLER beim Laden: {ex.Message}");
            MessageBox.Show(this, ex.Message, "Fehler beim Laden der Rechnungen", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task CheckAndDownloadAsync()
    {
        if (_options is null)
        {
            MessageBox.Show(this, "Bitte zuerst die Rechnungsliste laden.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (_invoices.Count == 0) return;

        if (!TryBuildOptions(out var freshOptions)) return;
        // Kennwort neu uebernehmen (falls es zwischenzeitlich geaendert wurde), Rest bleibt wie geladen.
        _options.Password = freshOptions.Password;
        _options.OutputFolder = freshOptions.OutputFolder;

        SetBusy(true);
        progress.Minimum = 0;
        progress.Maximum = _invoices.Count;
        progress.Value = 0;

        using var client = new SapODataClient(_options);
        var attachmentService = new AttachmentDownloadService(client, _options);
        var namingOptions = BuildFileNamingOptions();
        var folderNamingOptions = BuildFolderNamingOptions();

        var downloaded = 0;
        var withoutAttachment = 0;
        var errors = 0;

        foreach (var invoice in _invoices)
        {
            try
            {
                var originals = await attachmentService.GetOriginalsAsync(invoice.LinkedSAPObjectKey);
                invoice.AttachmentCount = originals.Count;

                if (originals.Count == 0)
                {
                    invoice.Status = "Kein Anhang";
                    withoutAttachment++;
                }
                else
                {
                    var savedFiles = new List<string>();
                    var docFolder = FolderNameBuilder.Build(_options.OutputFolder, invoice, folderNamingOptions);

                    foreach (var original in originals)
                    {
                        var desiredFileName = FileNameBuilder.Build(invoice, original, namingOptions);
                        var savedPath = await attachmentService.DownloadAsync(original, docFolder, desiredFileName);
                        savedFiles.Add(Path.GetFileName(savedPath));
                        downloaded++;
                    }

                    invoice.Status = $"OK: {string.Join(", ", savedFiles)}";
                }
            }
            catch (Exception ex)
            {
                invoice.Status = $"FEHLER: {ex.Message}";
                errors++;
            }

            grid.InvalidateRow(_invoices.IndexOf(invoice));
            progress.Value++;
            Application.DoEvents(); // einfache UI-Aktualisierung fuer dieses Skeleton
        }

        Log($"Fertig. {downloaded} Datei(en) heruntergeladen, {withoutAttachment} Beleg(e) ohne Anhang, {errors} Fehler.");
        SetBusy(false);

        MessageBox.Show(this,
            $"{downloaded} Datei(en) heruntergeladen nach:\n{_options.OutputFolder}\n\n" +
            $"{withoutAttachment} Beleg(e) ohne Anhang, {errors} Fehler.",
            "Download abgeschlossen", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void SetBusy(bool busy)
    {
        btnLoadInvoices.Enabled = !busy;
        btnCheckAndDownload.Enabled = !busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void Log(string message)
    {
        if (txtLog.InvokeRequired)
        {
            txtLog.Invoke(() => Log(message));
            return;
        }
        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }

    private void btnSaveNaming_Click(object sender, EventArgs e)
    {

    }
}

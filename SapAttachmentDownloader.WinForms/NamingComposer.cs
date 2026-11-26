using System.ComponentModel;
using SapAttachmentDownloader.Core.Models;

namespace SapAttachmentDownloader.WinForms;

/// <summary>
/// Wiederverwendbares UserControl fuer die Zusammenstellung eines Datei- oder Ordnernamens aus
/// Feldern und freiem Text: Modus-Umschalter, Verfuegbar/Ausgewaehlt-Listboxen mit Reihenfolge,
/// freier Text, Trennzeichen, Datumsformat und Live-Vorschau.
/// Das Layout liegt in NamingComposer.Designer.cs und kann im Visual-Studio-Designer bearbeitet werden;
/// die Texte/Kataloge werden zur Laufzeit ueber <see cref="Initialize"/> gesetzt.
/// </summary>
public partial class NamingComposer : UserControl
{
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public RadioButton Mode1 => rbMode1;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public RadioButton Mode2 => rbMode2;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TextBox Separator => txtSeparator;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TextBox DateFormat => txtDateFormat;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Label Preview => lblPreview;

    /// <summary>Feuert bei jeder Aenderung, die das Ergebnis beeinflusst.</summary>
    public event Action? Changed;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsMode2 => rbMode2.Checked;

    private IReadOnlyList<(string Key, string DisplayName)> _catalog = Array.Empty<(string, string)>();

    private sealed record FieldPickerItem(string Key, string DisplayName, bool IsLiteral = false)
    {
        public override string ToString() => IsLiteral ? $"\"{DisplayName}\"" : DisplayName;
    }

    public NamingComposer()
    {
        InitializeComponent();

        rbMode1.CheckedChanged += (_, _) => { UpdateEnabled(); Changed?.Invoke(); };
        rbMode2.CheckedChanged += (_, _) => { UpdateEnabled(); Changed?.Invoke(); };
        btnAddField.Click += (_, _) => MoveToSelected();
        btnRemoveField.Click += (_, _) => MoveToAvailable();
        btnMoveUp.Click += (_, _) => MoveOrder(-1);
        btnMoveDown.Click += (_, _) => MoveOrder(1);
        btnAddText.Click += (_, _) => AddLiteral();
        txtLiteral.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            AddLiteral();
        };
        txtSeparator.TextChanged += (_, _) => Changed?.Invoke();
        txtDateFormat.TextChanged += (_, _) => Changed?.Invoke();

        UpdateEnabled();
    }

    /// <summary>Setzt Beschriftungen, Feldkatalog und Defaults (Laufzeit; im Designer bleibt der Platzhaltertext).</summary>
    public void Initialize(
        string title, string mode1Label, string mode2Label,
        IReadOnlyList<(string Key, string DisplayName)> catalog,
        string defaultSeparator, string defaultDateFormat, string tip)
    {
        _catalog = catalog;
        grpMain.Text = title;
        rbMode1.Text = mode1Label;
        rbMode2.Text = mode2Label;
        txtSeparator.Text = defaultSeparator;
        txtDateFormat.Text = defaultDateFormat;
        lblTip.Text = tip;
        PopulateAvailable();
        UpdateEnabled();
    }

    private void AddLiteral()
    {
        var text = txtLiteral.Text.Trim();
        if (text.Length == 0) return;
        lstSelected.Items.Add(new FieldPickerItem(text, text, IsLiteral: true));
        txtLiteral.Clear();
        txtLiteral.Focus();
        Changed?.Invoke();
    }

    private void PopulateAvailable()
    {
        lstAvailable.Items.Clear();
        lstSelected.Items.Clear();
        foreach (var field in _catalog)
            lstAvailable.Items.Add(new FieldPickerItem(field.Key, field.DisplayName));
    }

    private void MoveToSelected()
    {
        foreach (var item in lstAvailable.SelectedItems.Cast<FieldPickerItem>().ToList())
        {
            lstAvailable.Items.Remove(item);
            lstSelected.Items.Add(item);
        }
        Changed?.Invoke();
    }

    private void MoveToAvailable()
    {
        // Literal-Text-Elemente gehoeren nicht in die Katalog-Liste - "<" loescht sie einfach.
        foreach (var item in lstSelected.SelectedItems.Cast<FieldPickerItem>().ToList())
        {
            lstSelected.Items.Remove(item);
            if (!item.IsLiteral)
                lstAvailable.Items.Add(item);
        }
        SortAvailableByCatalogOrder();
        Changed?.Invoke();
    }

    private void SortAvailableByCatalogOrder()
    {
        var catalogKeys = _catalog.Select(f => f.Key).ToList();
        var sorted = lstAvailable.Items.Cast<FieldPickerItem>()
            .OrderBy(item => catalogKeys.IndexOf(item.Key))
            .ToList();
        lstAvailable.Items.Clear();
        foreach (var item in sorted)
            lstAvailable.Items.Add(item);
    }

    private void MoveOrder(int direction)
    {
        var index = lstSelected.SelectedIndex;
        if (index < 0) return;
        var newIndex = index + direction;
        if (newIndex < 0 || newIndex >= lstSelected.Items.Count) return;

        var item = lstSelected.Items[index];
        lstSelected.Items.RemoveAt(index);
        lstSelected.Items.Insert(newIndex, item);
        lstSelected.SelectedIndex = newIndex;
        Changed?.Invoke();
    }

    private void UpdateEnabled()
    {
        var enabled = IsMode2;
        lstAvailable.Enabled = enabled;
        lstSelected.Enabled = enabled;
        btnAddField.Enabled = enabled;
        btnRemoveField.Enabled = enabled;
        btnMoveUp.Enabled = enabled;
        btnMoveDown.Enabled = enabled;
        txtSeparator.Enabled = enabled;
        txtDateFormat.Enabled = enabled;
        txtLiteral.Enabled = enabled;
        btnAddText.Enabled = enabled;
    }

    public List<NamingSegment> BuildSegments() =>
        lstSelected.Items.Cast<FieldPickerItem>()
            .Select(i => new NamingSegment
            {
                Type = i.IsLiteral ? NamingSegmentType.Text : NamingSegmentType.Field,
                Value = i.Key,
            })
            .ToList();

    /// <summary>Setzt Modus, Auswahl, Trennzeichen und Datumsformat - z.B. beim Laden aus appsettings.json oder als Startdefault.</summary>
    public void Apply(bool isMode2, List<NamingSegment> segments, string separator, string dateFormat)
    {
        rbMode1.Checked = !isMode2;
        rbMode2.Checked = isMode2;
        txtSeparator.Text = separator;
        txtDateFormat.Text = dateFormat;

        PopulateAvailable();
        foreach (var segment in segments)
        {
            if (segment.Type == NamingSegmentType.Text)
            {
                lstSelected.Items.Add(new FieldPickerItem(segment.Value, segment.Value, IsLiteral: true));
                continue;
            }

            var item = lstAvailable.Items.Cast<FieldPickerItem>().FirstOrDefault(i => i.Key == segment.Value);
            if (item is null) continue;
            lstAvailable.Items.Remove(item);
            lstSelected.Items.Add(item);
        }

        UpdateEnabled();
        Changed?.Invoke();
    }

    private void btnMoveDown_Click(object sender, EventArgs e)
    {

    }
}

namespace Guess;

public sealed class SettingsForm : Form
{
    readonly ComboBox sizes = new() { DropDownStyle = ComboBoxStyle.DropDownList,
        AccessibleName = "Масштаб", Width = 224 };
    readonly Button swatch = new() { AutoSize = true, Text = "Выбрать цвет…", Width = 224 };
    public int ScaleIndex { get => sizes.SelectedIndex; set => sizes.SelectedIndex = value; }
    public Color ChosenColor
    {
        get => swatch.BackColor;
        set
        {
            swatch.BackColor = value;
            swatch.ForeColor = value.GetBrightness() < .52f ? Color.White : Color.Black;
        }
    }

    public SettingsForm(Color color, int index)
    {
        Text = "Настройки игры";
        Font = new Font("Segoe UI", 11);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, Padding = new Padding(16),
            AutoSize = true, WrapContents = false, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        sizes.Items.AddRange(["Мелкий", "Средний", "Крупный"]);
        ScaleIndex = index;
        ChosenColor = color;
        swatch.Click += (_, _) =>
        {
            using var picker = new ColorDialog { Color = ChosenColor, FullOpen = true };
            if (picker.ShowDialog(this) == DialogResult.OK) ChosenColor = picker.Color;
        };
        var ok = new Button { Text = "Применить", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, AutoSize = true };
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        row.Controls.AddRange([ok, cancel]);
        panel.Controls.AddRange([new Label { Text = "Масштаб окна и текста", AutoSize = true }, sizes,
            new Label { Text = "Фон главного окна", AutoSize = true }, swatch, row]);
        Controls.Add(panel);
        AcceptButton = ok;
        CancelButton = cancel;
    }
}

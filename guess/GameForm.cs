using System.Diagnostics;

namespace Guess;

public sealed class GameForm : Form
{
    const int Duration = 120;
    readonly Stopwatch clock = new();
    readonly System.Windows.Forms.Timer timer = new() { Interval = 200 };
    readonly Label remaining = new() { AutoSize = true, AccessibleName = "Осталось времени" };
    readonly Label feedback = new() { AutoSize = true, AccessibleName = "Подсказка" };
    readonly TextBox input = new() { AccessibleName = "Число от 1 до 100", MaxLength = 6 };
    readonly Button check = new() { Text = "Проверить", AutoSize = true };
    readonly Button restart = new() { Text = "Новая игра", AutoSize = true };
    readonly Button settings = new() { Text = "Настройки", AutoSize = true };
    int secret, attempts, scale = 1;
    bool finished;

    public GameForm()
    {
        Text = "Угадай число";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1,
            AutoScroll = true };
        Controls.Add(grid);
        var prompt = new Label { Text = "Какое число от 1 до 100 я загадал?", AutoSize = true };
        var line = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
        line.Controls.AddRange([input, check]);
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
        actions.Controls.AddRange([restart, settings]);
        foreach (Control control in new Control[] { remaining, prompt, line, feedback, actions })
        {
            grid.Controls.Add(control);
        }
        check.Click += (_, _) => GuessNumber();
        restart.Click += (_, _) => StartRound();
        settings.Click += (_, _) => OpenSettings();
        timer.Tick += (_, _) => UpdateTime();
        Shown += (_, _) => StartRound();
        FormClosed += (_, _) => timer.Dispose();
        ClientSize = new Size(LogicalToDeviceUnits(520), LogicalToDeviceUnits(360));
    }

    void StartRound()
    {
        secret = Random.Shared.Next(1, 101);
        attempts = 0;
        finished = false;
        feedback.Text = "Введи целое число";
        input.Clear();
        input.Enabled = check.Enabled = true;
        AcceptButton = check;
        clock.Restart();
        timer.Start();
        UpdateTime();
        input.Focus();
    }

    void UpdateTime(double? elapsed = null)
    {
        if (finished) return;
        int left = Math.Max(0, Duration - (int)(elapsed ?? clock.Elapsed.TotalSeconds));
        remaining.Text = $"Осталось {left / 60:00}:{left % 60:00}     Попыток {attempts}";
        if (left == 0) Finish($"Время вышло. Было загадано {secret}");
    }

    void GuessNumber()
    {
        UpdateTime();
        if (finished) return;
        if (!int.TryParse(input.Text, out int number) || number < 1 || number > 100)
            feedback.Text = "Нужно целое число от 1 до 100";
        else
        {
            attempts++;
            UpdateTime();
            if (finished) return;
            if (number == secret) { Finish($"Угадал! Это {secret}"); return; }
            feedback.Text = number < secret ? "Больше" : "Меньше";
        }
        input.Focus();
        input.SelectAll();
    }

    void Finish(string message)
    {
        finished = true;
        clock.Stop();
        timer.Stop();
        feedback.Text = message;
        check.Enabled = input.Enabled = false;
        AcceptButton = restart;
    }

    void OpenSettings()
    {
        using var dialog = new SettingsForm(BackColor, scale);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            ApplyAppearance(dialog.ChosenColor, dialog.ScaleIndex);
        UpdateTime(); // Время идёт и в модальном окне.
    }

    void ApplyAppearance(Color color, int index)
    {
        scale = index;
        BackColor = color;
        ForeColor = color.GetBrightness() < 0.52f ? Color.White : SystemColors.ControlText;
        foreach (var button in new[] { check, restart, settings })
        {
            button.UseVisualStyleBackColor = true;
            button.ForeColor = SystemColors.ControlText;
        }
        Font = scale == 1 ? Control.DefaultFont : new Font(Control.DefaultFont.FontFamily, Control.DefaultFont.Size + 2 * (scale - 1));
        ClientSize = new Size(LogicalToDeviceUnits(440 + scale * 80), LogicalToDeviceUnits(312 + scale * 48));
    }

    // Самопроверка настоящих обработчиков, без двухминутного ожидания.
    internal void Check()
    {
        void Require(bool ok) { if (!ok) throw new Exception("Проверка не прошла: " + feedback.Text); }
        try
        {
            secret = 42;
            foreach (var (value, hint) in new[] { ("101", "Нужно"), ("20", "Больше"), ("80", "Меньше"), ("42", "Угадал") })
            {
                input.Text = value;
                check.PerformClick();
                Require(feedback.Text.StartsWith(hint));
            }
            Require(finished && attempts == 3 && !check.Enabled);
            restart.PerformClick();
            Require(!finished && attempts == 0 && secret is >= 1 and <= 100);
            foreach (int i in new[] { 0, 2, 1, 2 })
            {
                BeginInvoke(new Action(() => {
                    var dialog = OwnedForms.OfType<SettingsForm>().Single();
                    dialog.ScaleIndex = i;
                    dialog.ChosenColor = Color.LightYellow;
                    ((Button)dialog.AcceptButton!).PerformClick();
                }));
                settings.PerformClick();
                Require(scale == i && Math.Abs(Font.Size - (Control.DefaultFont.Size + 2 * (i - 1))) < .01 && BackColor == Color.LightYellow);
            }
            BeginInvoke(new Action(() => {
                var dialog = OwnedForms.OfType<SettingsForm>().Single();
                dialog.ScaleIndex = 0;
                ((Button)dialog.CancelButton!).PerformClick();
            }));
            settings.PerformClick();
            Require(scale == 2);
            UpdateTime(Duration);
            Require(!check.Enabled && feedback.Text.Contains("Время вышло"));
        }
        catch (Exception e) { Console.Error.WriteLine(e); Environment.ExitCode = 1; }
        finally { Close(); }
    }
}

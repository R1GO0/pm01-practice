// Сигнатура делегата совпадает с сигнатурой методов See и Do.
public delegate void Notice(object source);

public class Form1 : Form
{
    public int Count { get; private set; }
    public event Notice? Changed;
    readonly Button send = new() { Dock = DockStyle.Fill, Text = "Сообщить" };
    readonly Form2 first = new();
    readonly Form3 second = new();

    public Form1()
    {
        Text = "Источник";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(280, 100);
        Controls.Add(send);
        Changed += first.See;
        Changed += second.Do;
        first.FormClosed += (_, _) => Changed -= first.See;
        second.FormClosed += (_, _) => Changed -= second.Do;
        Shown += (_, _) =>
        {
            first.Location = new Point(Left, Bottom + 8);
            second.Location = new Point(Left, Top - second.Height - 8);
            first.Show(this);
            second.Show(this);
        };
        send.Click += (_, _) =>
        {
            Count++;
            send.Text = $"Сообщить ещё раз   ·   {Count}";
            Changed?.Invoke(this);
        };
    }

    internal void CheckObservers()
    {
        send.PerformClick();
        if (first.Output.Text != "Вижу событие № 1" || second.Output.Text != "Получено сообщений: 1")
            throw new Exception("Нет первого уведомления");
        first.Close();
        send.PerformClick();
        if (second.Output.Text != "Получено сообщений: 2") throw new Exception("Нет второго уведомления");
        second.Close();
        send.PerformClick();
        Close();
    }
}

public class Form2 : Form
{
    public Label Output = new() { Text = "Жду события", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
    public Form2()
    {
        Text = "Наблюдатель 1";
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(280, 84);
        Controls.Add(Output);
    }
    public void See(object source) => Output.Text = $"Вижу событие № {((Form1)source).Count}";
}

public class Form3 : Form
{
    public Label Output = new() { Text = "Пока нет сообщений", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
    public Form3()
    {
        Text = "Наблюдатель 2";
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(280, 84);
        Controls.Add(Output);
    }
    public void Do(object source) => Output.Text = $"Получено сообщений: {((Form1)source).Count}";
}

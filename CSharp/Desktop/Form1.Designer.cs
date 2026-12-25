namespace Desktop;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        label1 = new Label();
        numbers = new TextBox();
        label2 = new Label();
        position = new TextBox();
        label3 = new Label();
        value = new TextBox();
        calculate = new Button();
        result = new TextBox();
        SuspendLayout();
        // label1
        label1.Location = new Point(16, 20);
        label1.Name = "label1";
        label1.Size = new Size(195, 23);
        label1.TabIndex = 0;
        label1.Text = "Массив через пробел";
        // numbers
        numbers.Location = new Point(218, 17);
        numbers.Name = "numbers";
        numbers.Size = new Size(150, 23);
        numbers.TabIndex = 1;
        numbers.Text = "1 2 3";
        // label2
        label2.Location = new Point(16, 54);
        label2.Name = "label2";
        label2.Size = new Size(195, 23);
        label2.TabIndex = 2;
        label2.Text = "Индекс (от 0 до длины)";
        // position
        position.Location = new Point(218, 51);
        position.Name = "position";
        position.Size = new Size(150, 23);
        position.TabIndex = 3;
        position.Text = "1";
        // label3
        label3.Location = new Point(16, 88);
        label3.Name = "label3";
        label3.Size = new Size(195, 23);
        label3.TabIndex = 4;
        label3.Text = "Вставляемое число";
        // value
        value.Location = new Point(218, 85);
        value.Name = "value";
        value.Size = new Size(150, 23);
        value.TabIndex = 5;
        value.Text = "9";
        // calculate
        calculate.Location = new Point(16, 125);
        calculate.Name = "calculate";
        calculate.Size = new Size(352, 30);
        calculate.TabIndex = 6;
        calculate.Text = "Вставить";
        // result
        result.Location = new Point(16, 168);
        result.Name = "result";
        result.Multiline = true;
        result.ReadOnly = true;
        result.Size = new Size(352, 85);
        result.TabIndex = 7;
        result.Text = "";
        calculate.Click += calculate_Click;
        AcceptButton = calculate;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(385, 270);
        Controls.Add(label1);
        Controls.Add(numbers);
        Controls.Add(label2);
        Controls.Add(position);
        Controls.Add(label3);
        Controls.Add(value);
        Controls.Add(calculate);
        Controls.Add(result);
        Name = "Form1";
        Text = "Вставка в массив";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label label1;
    private TextBox numbers;
    private Label label2;
    private TextBox position;
    private Label label3;
    private TextBox value;
    private Button calculate;
    private TextBox result;
}

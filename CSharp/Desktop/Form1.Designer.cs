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
        real1 = new TextBox();
        label2 = new Label();
        imag1 = new TextBox();
        label3 = new Label();
        real2 = new TextBox();
        label4 = new Label();
        imag2 = new TextBox();
        label5 = new Label();
        factor = new TextBox();
        calculate = new Button();
        result = new TextBox();
        SuspendLayout();
        // label1
        label1.Location = new Point(16, 20);
        label1.Name = "label1";
        label1.Size = new Size(195, 23);
        label1.TabIndex = 0;
        label1.Text = "A, действительная часть";
        // real1
        real1.Location = new Point(218, 17);
        real1.Name = "real1";
        real1.Size = new Size(150, 23);
        real1.TabIndex = 1;
        real1.Text = "1";
        // label2
        label2.Location = new Point(16, 54);
        label2.Name = "label2";
        label2.Size = new Size(195, 23);
        label2.TabIndex = 2;
        label2.Text = "A, мнимая часть";
        // imag1
        imag1.Location = new Point(218, 51);
        imag1.Name = "imag1";
        imag1.Size = new Size(150, 23);
        imag1.TabIndex = 3;
        imag1.Text = "2";
        // label3
        label3.Location = new Point(16, 88);
        label3.Name = "label3";
        label3.Size = new Size(195, 23);
        label3.TabIndex = 4;
        label3.Text = "B, действительная часть";
        // real2
        real2.Location = new Point(218, 85);
        real2.Name = "real2";
        real2.Size = new Size(150, 23);
        real2.TabIndex = 5;
        real2.Text = "3";
        // label4
        label4.Location = new Point(16, 122);
        label4.Name = "label4";
        label4.Size = new Size(195, 23);
        label4.TabIndex = 6;
        label4.Text = "B, мнимая часть";
        // imag2
        imag2.Location = new Point(218, 119);
        imag2.Name = "imag2";
        imag2.Size = new Size(150, 23);
        imag2.TabIndex = 7;
        imag2.Text = "4";
        // label5
        label5.Location = new Point(16, 156);
        label5.Name = "label5";
        label5.Size = new Size(195, 23);
        label5.TabIndex = 8;
        label5.Text = "Множитель k";
        // factor
        factor.Location = new Point(218, 153);
        factor.Name = "factor";
        factor.Size = new Size(150, 23);
        factor.TabIndex = 9;
        factor.Text = "2";
        // calculate
        calculate.Location = new Point(16, 191);
        calculate.Name = "calculate";
        calculate.Size = new Size(352, 30);
        calculate.TabIndex = 10;
        calculate.Text = "Вычислить";
        // result
        result.Location = new Point(16, 233);
        result.Name = "result";
        result.Multiline = true;
        result.ReadOnly = true;
        result.Size = new Size(352, 153);
        result.TabIndex = 11;
        result.Text = "";
        calculate.Click += calculate_Click;
        AcceptButton = calculate;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(385, 402);
        Controls.Add(label1);
        Controls.Add(real1);
        Controls.Add(label2);
        Controls.Add(imag1);
        Controls.Add(label3);
        Controls.Add(real2);
        Controls.Add(label4);
        Controls.Add(imag2);
        Controls.Add(label5);
        Controls.Add(factor);
        Controls.Add(calculate);
        Controls.Add(result);
        Name = "Form1";
        Text = "Комплексные числа";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label label1;
    private TextBox real1;
    private Label label2;
    private TextBox imag1;
    private Label label3;
    private TextBox real2;
    private Label label4;
    private TextBox imag2;
    private Label label5;
    private TextBox factor;
    private Button calculate;
    private TextBox result;
}

namespace PCBuilder;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        textBox1 = new TextBox();
        label1 = new Label();
        tableLayoutPanel1 = new TableLayoutPanel();
        label2 = new Label();
        radioButton1 = new RadioButton();
        radioButton2 = new RadioButton();
        radioButton3 = new RadioButton();
        radioButton4 = new RadioButton();
        radioButton5 = new RadioButton();
        radioButton6 = new RadioButton();
        radioButton7 = new RadioButton();
        radioButton8 = new RadioButton();
        button1 = new Button();
        button2 = new Button();
        label3 = new Label();
        SuspendLayout();
        // 
        // textBox1
        // 
        textBox1.Location = new Point(12, 30);
        textBox1.Name = "textBox1";
        textBox1.Size = new Size(279, 23);
        textBox1.TabIndex = 0;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(12, 12);
        label1.Name = "label1";
        label1.Size = new Size(28, 15);
        label1.TabIndex = 1;
        label1.Text = "URL";
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.AutoScroll = true;
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41.9191933F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58.0808067F));
        tableLayoutPanel1.Location = new Point(12, 65);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 2;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.Size = new Size(594, 757);
        tableLayoutPanel1.TabIndex = 2;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(612, 12);
        label2.Name = "label2";
        label2.Size = new Size(76, 15);
        label2.TabIndex = 3;
        label2.Text = "Komponenta";
        // 
        // radioButton1
        // 
        radioButton1.AutoSize = true;
        radioButton1.Location = new Point(612, 34);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new Size(103, 19);
        radioButton1.TabIndex = 4;
        radioButton1.TabStop = true;
        radioButton1.Text = "Základní deska";
        radioButton1.UseVisualStyleBackColor = true;
        // 
        // radioButton2
        // 
        radioButton2.AutoSize = true;
        radioButton2.Location = new Point(612, 59);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new Size(71, 19);
        radioButton2.TabIndex = 5;
        radioButton2.TabStop = true;
        radioButton2.Text = "Procesor";
        radioButton2.UseVisualStyleBackColor = true;
        // 
        // radioButton3
        // 
        radioButton3.AutoSize = true;
        radioButton3.Location = new Point(612, 84);
        radioButton3.Name = "radioButton3";
        radioButton3.Size = new Size(53, 19);
        radioButton3.TabIndex = 6;
        radioButton3.TabStop = true;
        radioButton3.Text = "Zdroj";
        radioButton3.UseVisualStyleBackColor = true;
        // 
        // radioButton4
        // 
        radioButton4.AutoSize = true;
        radioButton4.Location = new Point(612, 109);
        radioButton4.Name = "radioButton4";
        radioButton4.Size = new Size(97, 19);
        radioButton4.TabIndex = 7;
        radioButton4.TabStop = true;
        radioButton4.Text = "Grafická karta";
        radioButton4.UseVisualStyleBackColor = true;
        // 
        // radioButton5
        // 
        radioButton5.AutoSize = true;
        radioButton5.Location = new Point(612, 134);
        radioButton5.Name = "radioButton5";
        radioButton5.Size = new Size(111, 19);
        radioButton5.TabIndex = 8;
        radioButton5.TabStop = true;
        radioButton5.Text = "Operační paměť";
        radioButton5.UseVisualStyleBackColor = true;
        // 
        // radioButton6
        // 
        radioButton6.AutoSize = true;
        radioButton6.Location = new Point(612, 159);
        radioButton6.Name = "radioButton6";
        radioButton6.Size = new Size(66, 19);
        radioButton6.TabIndex = 9;
        radioButton6.TabStop = true;
        radioButton6.Text = "Uložiště";
        radioButton6.UseVisualStyleBackColor = true;
        // 
        // radioButton7
        // 
        radioButton7.AutoSize = true;
        radioButton7.Location = new Point(612, 184);
        radioButton7.Name = "radioButton7";
        radioButton7.Size = new Size(121, 19);
        radioButton7.TabIndex = 10;
        radioButton7.TabStop = true;
        radioButton7.Text = "Chladič procesoru";
        radioButton7.UseVisualStyleBackColor = true;
        // 
        // radioButton8
        // 
        radioButton8.AutoSize = true;
        radioButton8.Location = new Point(612, 209);
        radioButton8.Name = "radioButton8";
        radioButton8.Size = new Size(51, 19);
        radioButton8.TabIndex = 11;
        radioButton8.TabStop = true;
        radioButton8.Text = "Skříň";
        radioButton8.UseVisualStyleBackColor = true;
        // 
        // button1
        // 
        button1.Location = new Point(297, 29);
        button1.Name = "button1";
        button1.Size = new Size(75, 23);
        button1.TabIndex = 12;
        button1.Text = "Vložit";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Location = new Point(378, 29);
        button2.Name = "button2";
        button2.Size = new Size(140, 23);
        button2.TabIndex = 15;
        button2.Text = "Zkontrolovat kompatibilitu";
        button2.UseVisualStyleBackColor = true;
        button2.Click += CheckCompatibilityButton_Click;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(613, 367);
        label3.MaximumSize = new Size(300, 0);
        label3.Name = "label3";
        label3.Size = new Size(0, 15);
        label3.TabIndex = 16;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(915, 834);
        Controls.Add(label3);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(radioButton8);
        Controls.Add(radioButton7);
        Controls.Add(radioButton6);
        Controls.Add(radioButton5);
        Controls.Add(radioButton4);
        Controls.Add(radioButton3);
        Controls.Add(radioButton2);
        Controls.Add(radioButton1);
        Controls.Add(label2);
        Controls.Add(tableLayoutPanel1);
        Controls.Add(label1);
        Controls.Add(textBox1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PC Builder - Kontrola kompatibility";
        Load += Form1_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox textBox1;
    private Label label1;
    private TableLayoutPanel tableLayoutPanel1;
    private Label label2;
    private RadioButton radioButton1;
    private RadioButton radioButton2;
    private RadioButton radioButton3;
    private RadioButton radioButton4;
    private RadioButton radioButton5;
    private RadioButton radioButton6;
    private RadioButton radioButton7;
    private RadioButton radioButton8;
    private Button button1;
    private Button button2;
    private Label label3;
}

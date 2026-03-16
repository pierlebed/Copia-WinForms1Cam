namespace Copia_WinForms1Cam
{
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
    protected override void Dispose ( bool disposing )
    {
      if(disposing && (components != null))
      {
        components.Dispose ( );
      }
      base.Dispose (disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent ( )
    {
      num1txt = new TextBox ( );
      num2txt = new TextBox ( );
      button1 = new Button ( );
      label1 = new Label ( );
      risultatotxt = new TextBox ( );
      SuspendLayout ( );
      // 
      // num1txt
      // 
      num1txt.AllowDrop = true;
      num1txt.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
      num1txt.Font = new Font ("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
      num1txt.Location = new Point (57, 82);
      num1txt.Name = "num1txt";
      num1txt.Size = new Size (100, 29);
      num1txt.TabIndex = 0;
      // 
      // num2txt
      // 
      num2txt.AllowDrop = true;
      num2txt.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
      num2txt.Font = new Font ("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
      num2txt.Location = new Point (211, 82);
      num2txt.Name = "num2txt";
      num2txt.Size = new Size (100, 29);
      num2txt.TabIndex = 1;
      // 
      // button1
      // 
      button1.AllowDrop = true;
      button1.Font = new Font ("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
      button1.ForeColor = Color.Red;
      button1.Location = new Point (163, 81);
      button1.Name = "button1";
      button1.Size = new Size (42, 30);
      button1.TabIndex = 2;
      button1.Text = "+";
      button1.UseVisualStyleBackColor = true;
      button1.Click += button1_Click;
      // 
      // label1
      // 
      label1.AllowDrop = true;
      label1.AutoSize = true;
      label1.Font = new Font ("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
      label1.Location = new Point (317, 85);
      label1.Name = "label1";
      label1.Size = new Size (22, 24);
      label1.TabIndex = 3;
      label1.Text = "=";
      // 
      // risultatotxt
      // 
      risultatotxt.AllowDrop = true;
      risultatotxt.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
      risultatotxt.Font = new Font ("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
      risultatotxt.Location = new Point (361, 82);
      risultatotxt.Name = "risultatotxt";
      risultatotxt.Size = new Size (100, 29);
      risultatotxt.TabIndex = 4;
      // 
      // Form1
      // 
      AllowDrop = true;
      AutoScaleDimensions = new SizeF (7F, 15F);
      AutoScaleMode = AutoScaleMode.Font;
      AutoScroll = true;
      ClientSize = new Size (558, 198);
      Controls.Add (risultatotxt);
      Controls.Add (label1);
      Controls.Add (button1);
      Controls.Add (num2txt);
      Controls.Add (num1txt);
      Name = "Form1";
      Text = "Form1";
      Load += Form1_Load;
      ResumeLayout (false);
      PerformLayout ( );
    }

    #endregion

    private TextBox num1txt;
    private TextBox num2txt;
    private Button button1;
    private Label label1;
    private TextBox risultatotxt;
  }
}

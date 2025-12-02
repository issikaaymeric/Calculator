namespace CalculatorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.textBox_Result = new System.Windows.Forms.TextBox();
            this.button0 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button_Add = new System.Windows.Forms.Button();
            this.button_Sub = new System.Windows.Forms.Button();
            this.button_Mul = new System.Windows.Forms.Button();
            this.button_Div = new System.Windows.Forms.Button();
            this.button_Clear = new System.Windows.Forms.Button();
            this.button_Equal = new System.Windows.Forms.Button();
            this.button_OpenBracket = new System.Windows.Forms.Button();
            this.button_CloseBracket = new System.Windows.Forms.Button();
            this.button_CE = new System.Windows.Forms.Button();
            this.button_Decimal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_Result
            // 
            this.textBox_Result.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.textBox_Result.Location = new System.Drawing.Point(20, 20);
            this.textBox_Result.Name = "textBox_Result";
            this.textBox_Result.ReadOnly = true;
            this.textBox_Result.Size = new System.Drawing.Size(260, 55);
            this.textBox_Result.TabIndex = 0;
            this.textBox_Result.Text = "0";
            this.textBox_Result.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // button0
            // 
            this.button0.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button0.Location = new System.Drawing.Point(20, 245);
            this.button0.Name = "button0";
            this.button0.Size = new System.Drawing.Size(60, 50);
            this.button0.TabIndex = 1;
            this.button0.Text = "0";
            this.button0.Click += new System.EventHandler(this.Number_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button1.Location = new System.Drawing.Point(20, 80);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(60, 50);
            this.button1.TabIndex = 2;
            this.button1.Text = "1";
            this.button1.Click += new System.EventHandler(this.Number_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button2.Location = new System.Drawing.Point(85, 80);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(60, 50);
            this.button2.TabIndex = 3;
            this.button2.Text = "2";
            this.button2.Click += new System.EventHandler(this.Number_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button3.Location = new System.Drawing.Point(150, 80);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(60, 50);
            this.button3.TabIndex = 4;
            this.button3.Text = "3";
            this.button3.Click += new System.EventHandler(this.Number_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button4.Location = new System.Drawing.Point(20, 135);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(60, 50);
            this.button4.TabIndex = 5;
            this.button4.Text = "4";
            this.button4.Click += new System.EventHandler(this.Number_Click);
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button5.Location = new System.Drawing.Point(85, 135);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(60, 50);
            this.button5.TabIndex = 6;
            this.button5.Text = "5";
            this.button5.Click += new System.EventHandler(this.Number_Click);
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button6.Location = new System.Drawing.Point(150, 135);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(60, 50);
            this.button6.TabIndex = 7;
            this.button6.Text = "6";
            this.button6.Click += new System.EventHandler(this.Number_Click);
            // 
            // button7
            // 
            this.button7.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button7.Location = new System.Drawing.Point(20, 190);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(60, 50);
            this.button7.TabIndex = 8;
            this.button7.Text = "7";
            this.button7.Click += new System.EventHandler(this.Number_Click);
            // 
            // button8
            // 
            this.button8.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button8.Location = new System.Drawing.Point(85, 190);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(60, 50);
            this.button8.TabIndex = 9;
            this.button8.Text = "8";
            this.button8.Click += new System.EventHandler(this.Number_Click);
            // 
            // button9
            // 
            this.button9.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button9.Location = new System.Drawing.Point(150, 190);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(60, 50);
            this.button9.TabIndex = 10;
            this.button9.Text = "9";
            this.button9.Click += new System.EventHandler(this.Number_Click);
            // 
            // button_Add
            // 
            this.button_Add.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button_Add.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Add.Location = new System.Drawing.Point(215, 80);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(60, 50);
            this.button_Add.TabIndex = 11;
            this.button_Add.Text = "+";
            this.button_Add.UseVisualStyleBackColor = false;
            this.button_Add.Click += new System.EventHandler(this.Operator_Click);
            // 
            // button_Sub
            // 
            this.button_Sub.BackColor = System.Drawing.SystemColors.ControlDark;
            this.button_Sub.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Sub.Location = new System.Drawing.Point(215, 135);
            this.button_Sub.Name = "button_Sub";
            this.button_Sub.Size = new System.Drawing.Size(60, 50);
            this.button_Sub.TabIndex = 12;
            this.button_Sub.Text = "-";
            this.button_Sub.UseVisualStyleBackColor = false;
            this.button_Sub.Click += new System.EventHandler(this.Operator_Click);
            // 
            // button_Mul
            // 
            this.button_Mul.BackColor = System.Drawing.SystemColors.ControlDark;
            this.button_Mul.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Mul.Location = new System.Drawing.Point(215, 190);
            this.button_Mul.Name = "button_Mul";
            this.button_Mul.Size = new System.Drawing.Size(60, 50);
            this.button_Mul.TabIndex = 13;
            this.button_Mul.Text = "×";
            this.button_Mul.UseVisualStyleBackColor = false;
            this.button_Mul.Click += new System.EventHandler(this.Operator_Click);
            // 
            // button_Div
            // 
            this.button_Div.BackColor = System.Drawing.SystemColors.ControlDark;
            this.button_Div.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Div.Location = new System.Drawing.Point(215, 245);
            this.button_Div.Name = "button_Div";
            this.button_Div.Size = new System.Drawing.Size(60, 50);
            this.button_Div.TabIndex = 14;
            this.button_Div.Text = "÷";
            this.button_Div.UseVisualStyleBackColor = false;
            this.button_Div.Click += new System.EventHandler(this.Operator_Click);
            // 
            // button_Clear
            // 
            this.button_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.button_Clear.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Clear.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_Clear.Location = new System.Drawing.Point(151, 300);
            this.button_Clear.Name = "button_Clear";
            this.button_Clear.Size = new System.Drawing.Size(60, 50);
            this.button_Clear.TabIndex = 15;
            this.button_Clear.Text = "C";
            this.button_Clear.UseVisualStyleBackColor = false;
            this.button_Clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // button_Equal
            // 
            this.button_Equal.BackColor = System.Drawing.SystemColors.ControlDark;
            this.button_Equal.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Equal.Location = new System.Drawing.Point(150, 245);
            this.button_Equal.Name = "button_Equal";
            this.button_Equal.Size = new System.Drawing.Size(60, 50);
            this.button_Equal.TabIndex = 16;
            this.button_Equal.Text = "=";
            this.button_Equal.UseVisualStyleBackColor = false;
            this.button_Equal.Click += new System.EventHandler(this.Equals_Click);
            // 
            // button_OpenBracket
            // 
            this.button_OpenBracket.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_OpenBracket.Location = new System.Drawing.Point(20, 300);
            this.button_OpenBracket.Name = "button_OpenBracket";
            this.button_OpenBracket.Size = new System.Drawing.Size(60, 50);
            this.button_OpenBracket.TabIndex = 17;
            this.button_OpenBracket.Text = "(";
            this.button_OpenBracket.Click += new System.EventHandler(this.Bracket_Click);
            // 
            // button_CloseBracket
            // 
            this.button_CloseBracket.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_CloseBracket.Location = new System.Drawing.Point(85, 300);
            this.button_CloseBracket.Name = "button_CloseBracket";
            this.button_CloseBracket.Size = new System.Drawing.Size(60, 50);
            this.button_CloseBracket.TabIndex = 18;
            this.button_CloseBracket.Text = ")";
            this.button_CloseBracket.Click += new System.EventHandler(this.Bracket_Click);
            // 
            // button_CE
            // 
            this.button_CE.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.button_CE.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_CE.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_CE.Location = new System.Drawing.Point(215, 300);
            this.button_CE.Name = "button_CE";
            this.button_CE.Size = new System.Drawing.Size(60, 50);
            this.button_CE.TabIndex = 20;
            this.button_CE.Text = "CE";
            this.button_CE.UseVisualStyleBackColor = false;
            this.button_CE.Click += new System.EventHandler(this.ClearEntry_Click);
            // 
            // button_Decimal
            // 
            this.button_Decimal.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Decimal.Location = new System.Drawing.Point(84, 244);
            this.button_Decimal.Name = "button_Decimal";
            this.button_Decimal.Size = new System.Drawing.Size(60, 50);
            this.button_Decimal.TabIndex = 19;
            this.button_Decimal.Text = ".";
            this.button_Decimal.Click += new System.EventHandler(this.Decimal_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(300, 360);
            this.Controls.Add(this.textBox_Result);
            this.Controls.Add(this.button0);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button_Add);
            this.Controls.Add(this.button_Sub);
            this.Controls.Add(this.button_Mul);
            this.Controls.Add(this.button_Div);
            this.Controls.Add(this.button_Clear);
            this.Controls.Add(this.button_Equal);
            this.Controls.Add(this.button_OpenBracket);
            this.Controls.Add(this.button_CloseBracket);
            this.Controls.Add(this.button_Decimal);
            this.Controls.Add(this.button_CE);
            this.Name = "Form1";
            this.Text = "Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.TextBox textBox_Result;
        private System.Windows.Forms.Button button0, button1, button2, button3, button4, button5, button6, button7, button8, button9;
        private System.Windows.Forms.Button button_Add, button_Sub, button_Mul, button_Div;
        private System.Windows.Forms.Button button_Clear, button_Equal;
        private System.Windows.Forms.Button button_OpenBracket, button_CloseBracket;
        private System.Windows.Forms.Button button_Decimal, button_CE;
    }
}

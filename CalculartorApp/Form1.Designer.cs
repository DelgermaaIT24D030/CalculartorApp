namespace CalculartorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnCE;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnMC;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnDiv;
        private System.Windows.Forms.Button btnSqrt;
        private System.Windows.Forms.Button btnMA;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btnMul;
        private System.Windows.Forms.Button btnPercent;
        private System.Windows.Forms.Button btnMS;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnSub;
        private System.Windows.Forms.Button btn0Right;
        private System.Windows.Forms.Button btnMPlus;
        private System.Windows.Forms.Button btn0Left;
        private System.Windows.Forms.Button btnSquare;
        private System.Windows.Forms.Button btnDot;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEqual;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnBackspace = new System.Windows.Forms.Button();
            this.btnCE = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnMC = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btnDiv = new System.Windows.Forms.Button();
            this.btnSqrt = new System.Windows.Forms.Button();
            this.btnMA = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btnMul = new System.Windows.Forms.Button();
            this.btnPercent = new System.Windows.Forms.Button();
            this.btnMS = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnSub = new System.Windows.Forms.Button();
            this.btn0Right = new System.Windows.Forms.Button();
            this.btnMPlus = new System.Windows.Forms.Button();
            this.btn0Left = new System.Windows.Forms.Button();
            this.btnSquare = new System.Windows.Forms.Button();
            this.btnDot = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEqual = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // textBox1
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.textBox1.Location = new System.Drawing.Point(20, 20);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(340, 36);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            // Row 1
            this.btnBackspace.BackColor = System.Drawing.Color.Silver;
            this.btnBackspace.ForeColor = System.Drawing.Color.IndianRed;
            this.btnBackspace.Location = new System.Drawing.Point(88, 70);
            this.btnBackspace.Name = "btnBackspace";
            this.btnBackspace.Size = new System.Drawing.Size(128, 42);
            this.btnBackspace.Text = "Backspace";
            this.btnBackspace.UseVisualStyleBackColor = false;
            this.btnBackspace.Click += new System.EventHandler(this.btnBackspace_Click);

            this.btnCE.BackColor = System.Drawing.Color.Silver;
            this.btnCE.ForeColor = System.Drawing.Color.IndianRed;
            this.btnCE.Location = new System.Drawing.Point(224, 70);
            this.btnCE.Name = "btnCE";
            this.btnCE.Size = new System.Drawing.Size(60, 42);
            this.btnCE.Text = "CE";
            this.btnCE.UseVisualStyleBackColor = false;
            this.btnCE.Click += new System.EventHandler(this.btnCE_Click);

            this.btnC.BackColor = System.Drawing.Color.Silver;
            this.btnC.ForeColor = System.Drawing.Color.IndianRed;
            this.btnC.Location = new System.Drawing.Point(292, 70);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(68, 42);
            this.btnC.Text = "C";
            this.btnC.UseVisualStyleBackColor = false;
            this.btnC.Click += new System.EventHandler(this.btnC_Click);

            // Row 2
            this.btnMC.BackColor = System.Drawing.Color.Silver;
            this.btnMC.ForeColor = System.Drawing.Color.IndianRed;
            this.btnMC.Location = new System.Drawing.Point(20, 122);
            this.btnMC.Name = "btnMC";
            this.btnMC.Size = new System.Drawing.Size(54, 46);
            this.btnMC.Text = "MC";
            this.btnMC.UseVisualStyleBackColor = false;
            this.btnMC.Click += new System.EventHandler(this.btnMC_Click);

            this.btn7.BackColor = System.Drawing.Color.Silver;
            this.btn7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn7.Location = new System.Drawing.Point(88, 122);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(54, 46);
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.Number_Click);

            this.btn8.BackColor = System.Drawing.Color.Silver;
            this.btn8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn8.Location = new System.Drawing.Point(156, 122);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(54, 46);
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.Number_Click);

            this.btn9.BackColor = System.Drawing.Color.Silver;
            this.btn9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn9.Location = new System.Drawing.Point(224, 122);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(54, 46);
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.Number_Click);

            this.btnDiv.BackColor = System.Drawing.Color.Silver;
            this.btnDiv.ForeColor = System.Drawing.Color.IndianRed;
            this.btnDiv.Location = new System.Drawing.Point(292, 122);
            this.btnDiv.Name = "btnDiv";
            this.btnDiv.Size = new System.Drawing.Size(32, 46);
            this.btnDiv.Text = "/";
            this.btnDiv.UseVisualStyleBackColor = false;
            this.btnDiv.Click += new System.EventHandler(this.Operator_Click);

            this.btnSqrt.BackColor = System.Drawing.Color.Silver;
            this.btnSqrt.ForeColor = System.Drawing.Color.IndianRed;
            this.btnSqrt.Location = new System.Drawing.Point(328, 122);
            this.btnSqrt.Name = "btnSqrt";
            this.btnSqrt.Size = new System.Drawing.Size(32, 46);
            this.btnSqrt.Text = "sqrt";
            this.btnSqrt.UseVisualStyleBackColor = false;
            this.btnSqrt.Click += new System.EventHandler(this.btnSqrt_Click);

            // Row 3
            this.btnMA.BackColor = System.Drawing.Color.Silver;
            this.btnMA.ForeColor = System.Drawing.Color.IndianRed;
            this.btnMA.Location = new System.Drawing.Point(20, 178);
            this.btnMA.Name = "btnMA";
            this.btnMA.Size = new System.Drawing.Size(54, 46);
            this.btnMA.Text = "MA";
            this.btnMA.UseVisualStyleBackColor = false;
            this.btnMA.Click += new System.EventHandler(this.btnMA_Click);

            this.btn4.BackColor = System.Drawing.Color.Silver;
            this.btn4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn4.Location = new System.Drawing.Point(88, 178);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(54, 46);
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.Number_Click);

            this.btn5.BackColor = System.Drawing.Color.Silver;
            this.btn5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn5.Location = new System.Drawing.Point(156, 178);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(54, 46);
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.Number_Click);

            this.btn6.BackColor = System.Drawing.Color.Silver;
            this.btn6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn6.Location = new System.Drawing.Point(224, 178);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(54, 46);
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.Number_Click);

            this.btnMul.BackColor = System.Drawing.Color.Silver;
            this.btnMul.ForeColor = System.Drawing.Color.IndianRed;
            this.btnMul.Location = new System.Drawing.Point(292, 178);
            this.btnMul.Name = "btnMul";
            this.btnMul.Size = new System.Drawing.Size(32, 46);
            this.btnMul.Text = "*";
            this.btnMul.UseVisualStyleBackColor = false;
            this.btnMul.Click += new System.EventHandler(this.Operator_Click);

            this.btnPercent.BackColor = System.Drawing.Color.Silver;
            this.btnPercent.ForeColor = System.Drawing.Color.IndianRed;
            this.btnPercent.Location = new System.Drawing.Point(328, 178);
            this.btnPercent.Name = "btnPercent";
            this.btnPercent.Size = new System.Drawing.Size(32, 46);
            this.btnPercent.Text = "%";
            this.btnPercent.UseVisualStyleBackColor = false;
            this.btnPercent.Click += new System.EventHandler(this.btnPercent_Click);

            // Row 4
            this.btnMS.BackColor = System.Drawing.Color.Silver;
            this.btnMS.ForeColor = System.Drawing.Color.IndianRed;
            this.btnMS.Location = new System.Drawing.Point(20, 234);
            this.btnMS.Name = "btnMS";
            this.btnMS.Size = new System.Drawing.Size(54, 46);
            this.btnMS.Text = "MS";
            this.btnMS.UseVisualStyleBackColor = false;
            this.btnMS.Click += new System.EventHandler(this.btnMS_Click);

            this.btn1.BackColor = System.Drawing.Color.Silver;
            this.btn1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn1.Location = new System.Drawing.Point(88, 234);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(54, 46);
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.Number_Click);

            this.btn2.BackColor = System.Drawing.Color.Silver;
            this.btn2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn2.Location = new System.Drawing.Point(156, 234);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(54, 46);
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.Number_Click);

            this.btn3.BackColor = System.Drawing.Color.Silver;
            this.btn3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn3.Location = new System.Drawing.Point(224, 234);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(54, 46);
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.Number_Click);

            this.btnSub.BackColor = System.Drawing.Color.Silver;
            this.btnSub.ForeColor = System.Drawing.Color.IndianRed;
            this.btnSub.Location = new System.Drawing.Point(292, 234);
            this.btnSub.Name = "btnSub";
            this.btnSub.Size = new System.Drawing.Size(32, 46);
            this.btnSub.Text = "-";
            this.btnSub.UseVisualStyleBackColor = false;
            this.btnSub.Click += new System.EventHandler(this.Operator_Click);

            this.btn0Right.BackColor = System.Drawing.Color.Silver;
            this.btn0Right.ForeColor = System.Drawing.Color.IndianRed;
            this.btn0Right.Location = new System.Drawing.Point(328, 234);
            this.btn0Right.Name = "btn0Right";
            this.btn0Right.Size = new System.Drawing.Size(32, 46);
            this.btn0Right.Text = "0";
            this.btn0Right.UseVisualStyleBackColor = false;
            this.btn0Right.Click += new System.EventHandler(this.Number_Click);

            // Row 5
            this.btnMPlus.BackColor = System.Drawing.Color.Silver;
            this.btnMPlus.ForeColor = System.Drawing.Color.IndianRed;
            this.btnMPlus.Location = new System.Drawing.Point(20, 290);
            this.btnMPlus.Name = "btnMPlus";
            this.btnMPlus.Size = new System.Drawing.Size(54, 46);
            this.btnMPlus.Text = "M+";
            this.btnMPlus.UseVisualStyleBackColor = false;
            this.btnMPlus.Click += new System.EventHandler(this.btnMPlus_Click);

            this.btn0Left.BackColor = System.Drawing.Color.Silver;
            this.btn0Left.ForeColor = System.Drawing.Color.IndianRed;
            this.btn0Left.Location = new System.Drawing.Point(88, 290);
            this.btn0Left.Name = "btn0Left";
            this.btn0Left.Size = new System.Drawing.Size(54, 46);
            this.btn0Left.Text = "0";
            this.btn0Left.UseVisualStyleBackColor = false;
            this.btn0Left.Click += new System.EventHandler(this.Number_Click);

            this.btnSquare.BackColor = System.Drawing.Color.Silver;
            this.btnSquare.ForeColor = System.Drawing.Color.IndianRed;
            this.btnSquare.Location = new System.Drawing.Point(156, 290);
            this.btnSquare.Name = "btnSquare";
            this.btnSquare.Size = new System.Drawing.Size(54, 46);
            this.btnSquare.Text = "^2";
            this.btnSquare.UseVisualStyleBackColor = false;
            this.btnSquare.Click += new System.EventHandler(this.btnSquare_Click);

            this.btnDot.BackColor = System.Drawing.Color.Silver;
            this.btnDot.ForeColor = System.Drawing.Color.IndianRed;
            this.btnDot.Location = new System.Drawing.Point(224, 290);
            this.btnDot.Name = "btnDot";
            this.btnDot.Size = new System.Drawing.Size(54, 46);
            this.btnDot.Text = ".";
            this.btnDot.UseVisualStyleBackColor = false;
            this.btnDot.Click += new System.EventHandler(this.Number_Click);

            this.btnAdd.BackColor = System.Drawing.Color.Silver;
            this.btnAdd.ForeColor = System.Drawing.Color.IndianRed;
            this.btnAdd.Location = new System.Drawing.Point(292, 290);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(32, 46);
            this.btnAdd.Text = "+";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.Operator_Click);

            this.btnEqual.BackColor = System.Drawing.Color.Silver;
            this.btnEqual.ForeColor = System.Drawing.Color.IndianRed;
            this.btnEqual.Location = new System.Drawing.Point(328, 290);
            this.btnEqual.Name = "btnEqual";
            this.btnEqual.Size = new System.Drawing.Size(32, 46);
            this.btnEqual.Text = "=";
            this.btnEqual.UseVisualStyleBackColor = false;
            this.btnEqual.Click += new System.EventHandler(this.btnEqual_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(380, 356);
            this.Controls.Add(this.btnEqual);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDot);
            this.Controls.Add(this.btnSquare);
            this.Controls.Add(this.btn0Left);
            this.Controls.Add(this.btnMPlus);
            this.Controls.Add(this.btn0Right);
            this.Controls.Add(this.btnSub);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btnMS);
            this.Controls.Add(this.btnPercent);
            this.Controls.Add(this.btnMul);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btnMA);
            this.Controls.Add(this.btnSqrt);
            this.Controls.Add(this.btnDiv);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btnMC);
            this.Controls.Add(this.btnC);
            this.Controls.Add(this.btnCE);
            this.Controls.Add(this.btnBackspace);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
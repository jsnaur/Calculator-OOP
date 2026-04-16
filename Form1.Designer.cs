namespace Basic_Calculator
{
    partial class Casio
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
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnPM = new Button();
            btnBackSpace = new Button();
            btn4 = new Button();
            btn1 = new Button();
            btnC = new Button();
            btn5 = new Button();
            btn2 = new Button();
            btn0 = new Button();
            btn6 = new Button();
            btn3 = new Button();
            btnDec = new Button();
            btnMult = new Button();
            btnSub = new Button();
            btnAdd = new Button();
            btnDiv = new Button();
            btnEqu = new Button();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            textBoxOutput = new TextBox();
            SuspendLayout();
            // 
            // btn7
            // 
            btn7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn7.Location = new Point(23, 180);
            btn7.Name = "btn7";
            btn7.Size = new Size(69, 65);
            btn7.TabIndex = 0;
            btn7.Text = "7\r\n";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += button_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn8.Location = new Point(108, 180);
            btn8.Name = "btn8";
            btn8.Size = new Size(69, 65);
            btn8.TabIndex = 2;
            btn8.Text = "8\r\n";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += button_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn9.Location = new Point(193, 180);
            btn9.Name = "btn9";
            btn9.Size = new Size(69, 65);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += button_Click;
            // 
            // btnPM
            // 
            btnPM.BackColor = SystemColors.AppWorkspace;
            btnPM.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnPM.ForeColor = SystemColors.ButtonHighlight;
            btnPM.Location = new Point(281, 180);
            btnPM.Name = "btnPM";
            btnPM.Size = new Size(69, 65);
            btnPM.TabIndex = 4;
            btnPM.Text = "+/-";
            btnPM.UseVisualStyleBackColor = false;
            btnPM.Click += button_Click;
            // 
            // btnBackSpace
            // 
            btnBackSpace.BackColor = SystemColors.AppWorkspace;
            btnBackSpace.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnBackSpace.ForeColor = SystemColors.ButtonHighlight;
            btnBackSpace.Location = new Point(367, 180);
            btnBackSpace.Name = "btnBackSpace";
            btnBackSpace.Size = new Size(69, 65);
            btnBackSpace.TabIndex = 5;
            btnBackSpace.Text = "->";
            btnBackSpace.UseVisualStyleBackColor = false;
            btnBackSpace.Click += button_ClearEntry_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn4.Location = new Point(23, 253);
            btn4.Name = "btn4";
            btn4.Size = new Size(69, 65);
            btn4.TabIndex = 6;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += button_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn1.Location = new Point(23, 324);
            btn1.Name = "btn1";
            btn1.Size = new Size(69, 65);
            btn1.TabIndex = 7;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += button_Click;
            // 
            // btnC
            // 
            btnC.BackColor = Color.Brown;
            btnC.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnC.ForeColor = SystemColors.ButtonHighlight;
            btnC.Location = new Point(23, 395);
            btnC.Name = "btnC";
            btnC.Size = new Size(69, 65);
            btnC.TabIndex = 8;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            btnC.Click += button_Clear_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn5.Location = new Point(108, 253);
            btn5.Name = "btn5";
            btn5.Size = new Size(69, 65);
            btn5.TabIndex = 9;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += button_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn2.Location = new Point(108, 324);
            btn2.Name = "btn2";
            btn2.Size = new Size(69, 65);
            btn2.TabIndex = 10;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += button_Click;
            // 
            // btn0
            // 
            btn0.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn0.Location = new Point(108, 395);
            btn0.Name = "btn0";
            btn0.Size = new Size(69, 65);
            btn0.TabIndex = 11;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += button_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn6.Location = new Point(193, 253);
            btn6.Name = "btn6";
            btn6.Size = new Size(69, 65);
            btn6.TabIndex = 12;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += button_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn3.Location = new Point(193, 324);
            btn3.Name = "btn3";
            btn3.Size = new Size(69, 65);
            btn3.TabIndex = 13;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += button_Click;
            // 
            // btnDec
            // 
            btnDec.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnDec.Location = new Point(193, 395);
            btnDec.Name = "btnDec";
            btnDec.Size = new Size(69, 65);
            btnDec.TabIndex = 14;
            btnDec.Text = ".";
            btnDec.UseVisualStyleBackColor = true;
            btnDec.Click += button_Click;
            // 
            // btnMult
            // 
            btnMult.BackColor = Color.Gray;
            btnMult.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnMult.ForeColor = SystemColors.ButtonHighlight;
            btnMult.Location = new Point(281, 253);
            btnMult.Name = "btnMult";
            btnMult.Size = new Size(69, 65);
            btnMult.TabIndex = 15;
            btnMult.Text = "X";
            btnMult.UseVisualStyleBackColor = false;
            btnMult.Click += button_Click;
            // 
            // btnSub
            // 
            btnSub.BackColor = Color.Gray;
            btnSub.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnSub.ForeColor = SystemColors.ButtonHighlight;
            btnSub.Location = new Point(281, 324);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(69, 65);
            btnSub.TabIndex = 16;
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = false;
            btnSub.Click += button_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Gray;
            btnAdd.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(281, 395);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(69, 65);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += button_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = Color.Gray;
            btnDiv.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            btnDiv.ForeColor = SystemColors.ButtonHighlight;
            btnDiv.Location = new Point(367, 253);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(69, 65);
            btnDiv.TabIndex = 18;
            btnDiv.Text = "➗";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += button_Click;
            // 
            // btnEqu
            // 
            btnEqu.BackColor = Color.RoyalBlue;
            btnEqu.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnEqu.ForeColor = SystemColors.ButtonHighlight;
            btnEqu.Location = new Point(367, 324);
            btnEqu.Name = "btnEqu";
            btnEqu.Size = new Size(69, 136);
            btnEqu.TabIndex = 19;
            btnEqu.Text = "=";
            btnEqu.UseVisualStyleBackColor = false;
            btnEqu.Click += button_Equals_Click;
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GradientInactiveCaption;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(23, 153);
            label1.Name = "label1";
            label1.Size = new Size(113, 20);
            label1.TabIndex = 20;
            label1.Text = "MC MR M- M+";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(36, 9);
            label2.Name = "label2";
            label2.Size = new Size(87, 28);
            label2.TabIndex = 21;
            label2.Text = "CASIO";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Gray;
            textBox1.Location = new Point(146, 10);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(168, 27);
            textBox1.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Book Antiqua", 6F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(336, 22);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 23;
            label3.Text = "TWO WAY POWER";
            // 
            // textBoxOutput
            // 
            textBoxOutput.Font = new Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            textBoxOutput.Location = new Point(27, 50);
            textBoxOutput.Multiline = true;
            textBoxOutput.Name = "textBoxOutput";
            textBoxOutput.Size = new Size(392, 90);
            textBoxOutput.TabIndex = 24;
            textBoxOutput.Text = "0";
            textBoxOutput.TextAlign = HorizontalAlignment.Right;
            // 
            // Casio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(463, 496);
            Controls.Add(textBoxOutput);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnEqu);
            Controls.Add(btnDiv);
            Controls.Add(btnAdd);
            Controls.Add(btnSub);
            Controls.Add(btnMult);
            Controls.Add(btnDec);
            Controls.Add(btn3);
            Controls.Add(btn6);
            Controls.Add(btn0);
            Controls.Add(btn2);
            Controls.Add(btn5);
            Controls.Add(btnC);
            Controls.Add(btn1);
            Controls.Add(btn4);
            Controls.Add(btnBackSpace);
            Controls.Add(btnPM);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Enabled = false;
            Name = "Casio";
            Text = "First Assignment";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnPM;
        private Button btnBackSpace;
        private Button btn4;
        private Button btn1;
        private Button btnC;
        private Button btn5;
        private Button btn2;
        private Button btn0;
        private Button btn6;
        private Button btn3;
        private Button btnDec;
        private Button btnMult;
        private Button btnSub;
        private Button btnAdd;
        private Button btnDiv;
        private Button btnEqu;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private TextBox textBoxOutput;
    }

}

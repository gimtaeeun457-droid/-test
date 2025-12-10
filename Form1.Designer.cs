namespace 키오스크test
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            button2 = new Button();
            button3 = new Button();
            button1 = new Button();
            label6 = new Label();
            label7 = new Label();
            rb1 = new RadioButton();
            rb2 = new RadioButton();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            button5 = new Button();
            button6 = new Button();
            label2 = new Label();
            label3 = new Label();
            label15 = new Label();
            idTextBox = new TextBox();
            label16 = new Label();
            button4 = new Button();
            button7 = new Button();
            btnjoin = new Button();
            label4 = new Label();
            pwTextBox = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 24F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(161, 18);
            label1.Name = "label1";
            label1.Size = new Size(180, 45);
            label1.TabIndex = 0;
            label1.Text = "스터디카페";
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.Location = new Point(28, 227);
            button2.Name = "button2";
            button2.Size = new Size(104, 34);
            button2.TabIndex = 3;
            button2.Text = "자리선택하기";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Cursor = Cursors.Hand;
            button3.Location = new Point(108, 114);
            button3.Name = "button3";
            button3.Size = new Size(72, 59);
            button3.TabIndex = 4;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Cursor = Cursors.Hand;
            button1.Location = new Point(131, 438);
            button1.Name = "button1";
            button1.Size = new Size(65, 63);
            button1.TabIndex = 12;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Location = new Point(12, 43);
            label6.Name = "label6";
            label6.Size = new Size(74, 15);
            label6.TabIndex = 13;
            label6.Text = "남은 자리수:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Location = new Point(83, 43);
            label7.Name = "label7";
            label7.Size = new Size(40, 15);
            label7.TabIndex = 14;
            label7.Text = "52/48";
            // 
            // rb1
            // 
            rb1.AutoSize = true;
            rb1.BackColor = Color.Transparent;
            rb1.Location = new Point(27, 111);
            rb1.Name = "rb1";
            rb1.Size = new Size(61, 19);
            rb1.TabIndex = 15;
            rb1.TabStop = true;
            rb1.Text = "시간권";
            rb1.UseVisualStyleBackColor = false;
            // 
            // rb2
            // 
            rb2.AutoSize = true;
            rb2.BackColor = Color.Transparent;
            rb2.Location = new Point(27, 160);
            rb2.Name = "rb2";
            rb2.Size = new Size(61, 19);
            rb2.TabIndex = 15;
            rb2.TabStop = true;
            rb2.Text = "정기권";
            rb2.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.Transparent;
            label8.Location = new Point(213, 231);
            label8.Name = "label8";
            label8.Size = new Size(67, 15);
            label8.TabIndex = 16;
            label8.Text = "선택한자리";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(213, 246);
            label9.Name = "label9";
            label9.Size = new Size(0, 15);
            label9.TabIndex = 16;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Location = new Point(12, 9);
            label10.Name = "label10";
            label10.Size = new Size(12, 15);
            label10.TabIndex = 17;
            label10.Text = "-";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // button5
            // 
            button5.BackColor = Color.Transparent;
            button5.BackgroundImage = (Image)resources.GetObject("button5.BackgroundImage");
            button5.BackgroundImageLayout = ImageLayout.Stretch;
            button5.Cursor = Cursors.Hand;
            button5.Location = new Point(28, 438);
            button5.Name = "button5";
            button5.Size = new Size(63, 63);
            button5.TabIndex = 19;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Cursor = Cursors.Hand;
            button6.Location = new Point(392, 299);
            button6.Name = "button6";
            button6.Size = new Size(89, 22);
            button6.TabIndex = 20;
            button6.Text = "로그인";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(379, 102);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 21;
            label2.Text = "회원정보";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(358, 121);
            label3.Name = "label3";
            label3.Size = new Size(12, 15);
            label3.TabIndex = 22;
            label3.Text = "-";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Location = new Point(358, 136);
            label15.Name = "label15";
            label15.Size = new Size(12, 15);
            label15.TabIndex = 25;
            label15.Text = "-";
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(392, 228);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(89, 23);
            idTextBox.TabIndex = 26;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.Transparent;
            label16.ForeColor = SystemColors.ControlLightLight;
            label16.Location = new Point(348, 231);
            label16.Name = "label16";
            label16.Size = new Size(43, 15);
            label16.TabIndex = 27;
            label16.Text = "아이디";
            // 
            // button4
            // 
            button4.BackColor = Color.Transparent;
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.Cursor = Cursors.Hand;
            button4.Location = new Point(371, 438);
            button4.Name = "button4";
            button4.Size = new Size(71, 63);
            button4.TabIndex = 30;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.Transparent;
            button7.BackgroundImage = (Image)resources.GetObject("button7.BackgroundImage");
            button7.BackgroundImageLayout = ImageLayout.Stretch;
            button7.Location = new Point(250, 438);
            button7.Name = "button7";
            button7.Size = new Size(70, 63);
            button7.TabIndex = 31;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // btnjoin
            // 
            btnjoin.Location = new Point(390, 327);
            btnjoin.Name = "btnjoin";
            btnjoin.Size = new Size(91, 21);
            btnjoin.TabIndex = 32;
            btnjoin.Text = "회원가입";
            btnjoin.UseVisualStyleBackColor = true;
            btnjoin.Click += btnjoin_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(336, 263);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 33;
            label4.Text = "비밀번호";
            // 
            // pwTextBox
            // 
            pwTextBox.Location = new Point(392, 261);
            pwTextBox.Name = "pwTextBox";
            pwTextBox.Size = new Size(89, 23);
            pwTextBox.TabIndex = 34;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(493, 623);
            Controls.Add(pwTextBox);
            Controls.Add(label4);
            Controls.Add(btnjoin);
            Controls.Add(button7);
            Controls.Add(button4);
            Controls.Add(label16);
            Controls.Add(idTextBox);
            Controls.Add(label15);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(rb2);
            Controls.Add(rb1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button3);
            Name = "Form1";
            Text = "키오스크메인화면";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button2;
        private Button button3;
        private Button button1;
        private Label label6;
        private Label label7;
        private RadioButton rb1;
        private RadioButton rb2;
        private Label label8;
        private Label label10;
        public Label label9;
        private Button button5;
        private Button button6;
        private Label label2;
        public Label label3;
        private Label label15;
        private TextBox idTextBox;
        private Label label16;
        private Button button4;
        private System.Windows.Forms.Timer timer1;
        private Button button7;
        private Button btnjoin;
        private Label label4;
        private TextBox pwTextBox;
    }
}

namespace 키오스크test
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            rd1 = new RadioButton();
            rd2 = new RadioButton();
            rd3 = new RadioButton();
            rd4 = new RadioButton();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(161, 45);
            label1.Name = "label1";
            label1.Size = new Size(125, 30);
            label1.TabIndex = 0;
            label1.Text = "시간권 선택";
            // 
            // rd1
            // 
            rd1.AutoSize = true;
            rd1.Location = new Point(116, 129);
            rd1.Name = "rd1";
            rd1.Size = new Size(56, 19);
            rd1.TabIndex = 1;
            rd1.TabStop = true;
            rd1.Text = "2시간";
            rd1.UseVisualStyleBackColor = true;
            rd1.CheckedChanged += rd1_CheckedChanged;
            // 
            // rd2
            // 
            rd2.AutoSize = true;
            rd2.Location = new Point(116, 181);
            rd2.Name = "rd2";
            rd2.Size = new Size(56, 19);
            rd2.TabIndex = 1;
            rd2.TabStop = true;
            rd2.Text = "4시간";
            rd2.UseVisualStyleBackColor = true;
            // 
            // rd3
            // 
            rd3.AutoSize = true;
            rd3.Location = new Point(116, 228);
            rd3.Name = "rd3";
            rd3.Size = new Size(56, 19);
            rd3.TabIndex = 1;
            rd3.TabStop = true;
            rd3.Text = "8시간";
            rd3.UseVisualStyleBackColor = true;
            // 
            // rd4
            // 
            rd4.AutoSize = true;
            rd4.Location = new Point(116, 279);
            rd4.Name = "rd4";
            rd4.Size = new Size(63, 19);
            rd4.TabIndex = 1;
            rd4.TabStop = true;
            rd4.Text = "12시간";
            rd4.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(267, 126);
            label2.Name = "label2";
            label2.Size = new Size(66, 21);
            label2.TabIndex = 2;
            label2.Text = "3,500원";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(267, 181);
            label3.Name = "label3";
            label3.Size = new Size(66, 21);
            label3.TabIndex = 2;
            label3.Text = "5,000원";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(267, 228);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 2;
            label4.Text = "9,000원";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(258, 279);
            label5.Name = "label5";
            label5.Size = new Size(75, 21);
            label5.TabIndex = 2;
            label5.Text = "11,000원";
            // 
            // button1
            // 
            button1.Location = new Point(161, 335);
            button1.Name = "button1";
            button1.Size = new Size(100, 41);
            button1.TabIndex = 3;
            button1.Text = "결제하기";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(482, 430);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(rd4);
            Controls.Add(rd3);
            Controls.Add(rd2);
            Controls.Add(rd1);
            Controls.Add(label1);
            Name = "Form3";
            Text = "시간권선택창";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RadioButton rd1;
        private RadioButton rd2;
        private RadioButton rd3;
        private RadioButton rd4;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
    }
}
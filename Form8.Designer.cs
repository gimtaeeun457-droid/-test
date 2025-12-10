namespace 키오스크test
{
    partial class Form8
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lb1 = new Label();
            lb2 = new Label();
            lb3 = new Label();
            lb4 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(193, 29);
            label1.Name = "label1";
            label1.Size = new Size(69, 25);
            label1.TabIndex = 0;
            label1.Text = "입장증";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(78, 113);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 1;
            label2.Text = "회원정보:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 156);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 2;
            label3.Text = "입장일시:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(78, 204);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 3;
            label4.Text = "남은시간:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(78, 247);
            label5.Name = "label5";
            label5.Size = new Size(34, 15);
            label5.TabIndex = 4;
            label5.Text = "좌석:";
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.Location = new Point(160, 113);
            lb1.Name = "lb1";
            lb1.Size = new Size(12, 15);
            lb1.TabIndex = 5;
            lb1.Text = "-";
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Location = new Point(160, 156);
            lb2.Name = "lb2";
            lb2.Size = new Size(12, 15);
            lb2.TabIndex = 5;
            lb2.Text = "-";
            // 
            // lb3
            // 
            lb3.AutoSize = true;
            lb3.Location = new Point(160, 204);
            lb3.Name = "lb3";
            lb3.Size = new Size(12, 15);
            lb3.TabIndex = 5;
            lb3.Text = "-";
            // 
            // lb4
            // 
            lb4.AutoSize = true;
            lb4.Location = new Point(160, 247);
            lb4.Name = "lb4";
            lb4.Size = new Size(12, 15);
            lb4.TabIndex = 5;
            lb4.Text = "-";
            // 
            // button1
            // 
            button1.Location = new Point(164, 314);
            button1.Name = "button1";
            button1.Size = new Size(133, 53);
            button1.TabIndex = 6;
            button1.Text = "확인";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form8
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(496, 450);
            Controls.Add(button1);
            Controls.Add(lb4);
            Controls.Add(lb3);
            Controls.Add(lb2);
            Controls.Add(lb1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form8";
            Text = "입장권";
            Load += Form8_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lb1;
        private Label lb2;
        private Label lb3;
        private Label lb4;
        private Button button1;
    }
}
namespace 키오스크test
{
    partial class signup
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
            txtNewName = new TextBox();
            txtNewId = new TextBox();
            txtNewPw = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnRegister = new Button();
            SuspendLayout();
            // 
            // txtNewName
            // 
            txtNewName.Location = new Point(200, 138);
            txtNewName.Name = "txtNewName";
            txtNewName.Size = new Size(126, 23);
            txtNewName.TabIndex = 0;
            // 
            // txtNewId
            // 
            txtNewId.Location = new Point(200, 196);
            txtNewId.Name = "txtNewId";
            txtNewId.Size = new Size(126, 23);
            txtNewId.TabIndex = 1;
            // 
            // txtNewPw
            // 
            txtNewPw.Location = new Point(200, 251);
            txtNewPw.Name = "txtNewPw";
            txtNewPw.Size = new Size(126, 23);
            txtNewPw.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(157, 61);
            label1.Name = "label1";
            label1.Size = new Size(133, 40);
            label1.TabIndex = 3;
            label1.Text = "회원가입";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(111, 140);
            label2.Name = "label2";
            label2.Size = new Size(34, 17);
            label2.TabIndex = 4;
            label2.Text = "이름";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(111, 196);
            label3.Name = "label3";
            label3.Size = new Size(47, 17);
            label3.TabIndex = 5;
            label3.Text = "아이디";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(111, 253);
            label4.Name = "label4";
            label4.Size = new Size(60, 17);
            label4.TabIndex = 6;
            label4.Text = "비밀번호";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(170, 328);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(106, 29);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "가입";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click_1;
            // 
            // signup
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 450);
            Controls.Add(btnRegister);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNewPw);
            Controls.Add(txtNewId);
            Controls.Add(txtNewName);
            Name = "signup";
            Text = "signup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNewName;
        private TextBox txtNewId;
        private TextBox txtNewPw;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnRegister;
    }
}
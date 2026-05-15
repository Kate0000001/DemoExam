namespace WinFormsApp3
{
    partial class LoginForm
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
            Login = new Label();
            Password = new Label();
            loginBox = new TextBox();
            pwdBox = new TextBox();
            submit = new Button();
            SuspendLayout();
            // 
            // Login
            // 
            Login.AutoSize = true;
            Login.Location = new Point(244, 190);
            Login.Name = "Login";
            Login.Size = new Size(52, 20);
            Login.TabIndex = 0;
            Login.Text = "Логин";
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Location = new Point(244, 253);
            Password.Name = "Password";
            Password.Size = new Size(62, 20);
            Password.TabIndex = 1;
            Password.Text = "Пароль";
            // 
            // loginBox
            // 
            loginBox.Location = new Point(244, 213);
            loginBox.Name = "loginBox";
            loginBox.Size = new Size(285, 27);
            loginBox.TabIndex = 2;
            // 
            // pwdBox
            // 
            pwdBox.Location = new Point(244, 276);
            pwdBox.Name = "pwdBox";
            pwdBox.Size = new Size(285, 27);
            pwdBox.TabIndex = 3;
            // 
            // submit
            // 
            submit.Location = new Point(333, 325);
            submit.Name = "submit";
            submit.Size = new Size(94, 29);
            submit.TabIndex = 4;
            submit.Text = "Войти";
            submit.UseVisualStyleBackColor = true;
            submit.Click += submit_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(submit);
            Controls.Add(pwdBox);
            Controls.Add(loginBox);
            Controls.Add(Password);
            Controls.Add(Login);
            Name = "LoginForm";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Login;
        private Label Password;
        private TextBox loginBox;
        private TextBox pwdBox;
        private Button submit;
    }
}

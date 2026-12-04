namespace Student_Management_System
{
    partial class LoginForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            Close_Application = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            TextBox_UserName = new Guna.UI2.WinForms.Guna2TextBox();
            TextBox_Password = new Guna.UI2.WinForms.Guna2TextBox();
            label3 = new Label();
            label4 = new Label();
            Login_Button = new Button();
            label5 = new Label();
            label6 = new Label();
            Sign_Up_Link = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(Close_Application);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(952, 72);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // Close_Application
            // 
            Close_Application.AutoSize = true;
            Close_Application.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Close_Application.ForeColor = Color.White;
            Close_Application.Location = new Point(924, 9);
            Close_Application.Name = "Close_Application";
            Close_Application.Size = new Size(25, 26);
            Close_Application.TabIndex = 2;
            Close_Application.Text = "X";
            Close_Application.Click += Close_Application_Click;
            Close_Application.MouseEnter += Close_Application_MouseEnter;
            Close_Application.MouseLeave += Close_Application_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(78, 27);
            label1.Name = "label1";
            label1.Size = new Size(287, 26);
            label1.TabIndex = 1;
            label1.Text = "Wdemy International School";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(60, 62);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(442, 145);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(125, 102);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 71, 160);
            label2.Location = new Point(413, 250);
            label2.Name = "label2";
            label2.Size = new Size(195, 30);
            label2.TabIndex = 2;
            label2.Text = "Login to Wdemy";
            // 
            // TextBox_UserName
            // 
            TextBox_UserName.CustomizableEdges = customizableEdges1;
            TextBox_UserName.DefaultText = "";
            TextBox_UserName.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            TextBox_UserName.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            TextBox_UserName.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            TextBox_UserName.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            TextBox_UserName.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            TextBox_UserName.Font = new Font("Segoe UI", 9F);
            TextBox_UserName.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            TextBox_UserName.Location = new Point(329, 330);
            TextBox_UserName.Margin = new Padding(3, 4, 3, 4);
            TextBox_UserName.Name = "TextBox_UserName";
            TextBox_UserName.PlaceholderText = "";
            TextBox_UserName.SelectedText = "";
            TextBox_UserName.ShadowDecoration.CustomizableEdges = customizableEdges2;
            TextBox_UserName.Size = new Size(349, 30);
            TextBox_UserName.TabIndex = 3;
            // 
            // TextBox_Password
            // 
            TextBox_Password.CustomizableEdges = customizableEdges3;
            TextBox_Password.DefaultText = "";
            TextBox_Password.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            TextBox_Password.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            TextBox_Password.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            TextBox_Password.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            TextBox_Password.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            TextBox_Password.Font = new Font("Segoe UI", 9F);
            TextBox_Password.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            TextBox_Password.Location = new Point(329, 404);
            TextBox_Password.Margin = new Padding(3, 4, 3, 4);
            TextBox_Password.Name = "TextBox_Password";
            TextBox_Password.PlaceholderText = "";
            TextBox_Password.SelectedText = "";
            TextBox_Password.ShadowDecoration.CustomizableEdges = customizableEdges4;
            TextBox_Password.Size = new Size(349, 30);
            TextBox_Password.TabIndex = 4;
            TextBox_Password.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("DM Sans 14pt SemiBold", 10.1999989F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 71, 160);
            label3.Location = new Point(329, 296);
            label3.Name = "label3";
            label3.Size = new Size(107, 22);
            label3.TabIndex = 5;
            label3.Text = "User Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("DM Sans 14pt SemiBold", 10.1999989F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 71, 160);
            label4.Location = new Point(329, 378);
            label4.Name = "label4";
            label4.Size = new Size(98, 22);
            label4.TabIndex = 6;
            label4.Text = "Password :";
            // 
            // Login_Button
            // 
            Login_Button.BackColor = Color.FromArgb(0, 71, 160);
            Login_Button.Cursor = Cursors.Hand;
            Login_Button.Font = new Font("DM Sans 14pt SemiBold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Login_Button.ForeColor = Color.White;
            Login_Button.Location = new Point(329, 458);
            Login_Button.Name = "Login_Button";
            Login_Button.Size = new Size(349, 41);
            Login_Button.TabIndex = 7;
            Login_Button.Text = "Login";
            Login_Button.UseVisualStyleBackColor = false;
            Login_Button.Click += Login_Button_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt Medium", 10.1999989F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 71, 160);
            label5.Location = new Point(821, 709);
            label5.Name = "label5";
            label5.Size = new Size(114, 22);
            label5.TabIndex = 8;
            label5.Text = "@Copy Right";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("DM Sans 14pt", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(378, 509);
            label6.Name = "label6";
            label6.Size = new Size(174, 20);
            label6.TabIndex = 9;
            label6.Text = "Don't have an account?";
            // 
            // Sign_Up_Link
            // 
            Sign_Up_Link.AutoSize = true;
            Sign_Up_Link.Cursor = Cursors.Hand;
            Sign_Up_Link.Font = new Font("DM Sans 14pt", 8.999999F, FontStyle.Underline, GraphicsUnit.Point, 0);
            Sign_Up_Link.ForeColor = Color.FromArgb(0, 71, 160);
            Sign_Up_Link.Location = new Point(558, 509);
            Sign_Up_Link.Name = "Sign_Up_Link";
            Sign_Up_Link.Size = new Size(62, 20);
            Sign_Up_Link.TabIndex = 10;
            Sign_Up_Link.Text = "Sign Up";
            Sign_Up_Link.Click += Sign_Up_Link_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(952, 740);
            Controls.Add(Sign_Up_Link);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(Login_Button);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(TextBox_Password);
            Controls.Add(TextBox_UserName);
            Controls.Add(label2);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private PictureBox pictureBox2;
        private Label label2;
        private Guna.UI2.WinForms.Guna2TextBox TextBox_UserName;
        private Guna.UI2.WinForms.Guna2TextBox TextBox_Password;
        private Label label3;
        private Label label4;
        private Button Login_Button;
        private Label label5;
        private Label Close_Application;
        private Label label6;
        private Label Sign_Up_Link;
    }
}
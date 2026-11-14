namespace Student_Management_System
{
    partial class ScoreForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label4 = new Label();
            label7 = new Label();
            panel2 = new Panel();
            DataGridView_Student = new Guna.UI2.WinForms.Guna2DataGridView();
            panel3 = new Panel();
            label3 = new Label();
            ComboBox_SelectCourse = new ComboBox();
            button_Add = new Button();
            TextBox_StudentId = new TextBox();
            button_Clear = new Button();
            label1 = new Label();
            label2 = new Label();
            TextBox_Score = new TextBox();
            TextBox_Description = new TextBox();
            label5 = new Label();
            DataGridView_Score = new Guna.UI2.WinForms.Guna2DataGridView();
            panel4 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Score).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 97);
            panel1.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(12, 40);
            label4.Name = "label4";
            label4.Size = new Size(182, 37);
            label4.TabIndex = 1;
            label4.Text = "Student List";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(481, 40);
            label7.Name = "label7";
            label7.Size = new Size(150, 37);
            label7.TabIndex = 0;
            label7.Text = "Score List";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(0, 71, 160);
            panel2.Location = new Point(0, 387);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 8);
            panel2.TabIndex = 26;
            // 
            // DataGridView_Student
            // 
            DataGridView_Student.AllowUserToAddRows = false;
            DataGridView_Student.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            DataGridView_Student.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DataGridView_Student.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DataGridView_Student.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DataGridView_Student.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DataGridView_Student.ColumnHeadersHeight = 24;
            DataGridView_Student.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            DataGridView_Student.DefaultCellStyle = dataGridViewCellStyle3;
            DataGridView_Student.GridColor = Color.FromArgb(231, 229, 255);
            DataGridView_Student.Location = new Point(12, 103);
            DataGridView_Student.Name = "DataGridView_Student";
            DataGridView_Student.RowHeadersVisible = false;
            DataGridView_Student.RowHeadersWidth = 51;
            DataGridView_Student.RowTemplate.Height = 80;
            DataGridView_Student.Size = new Size(447, 284);
            DataGridView_Student.TabIndex = 24;
            DataGridView_Student.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Student.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Student.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Student.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.RowsStyle.Height = 80;
            DataGridView_Student.Click += DataGridView_Student_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(label3);
            panel3.Controls.Add(ComboBox_SelectCourse);
            panel3.Controls.Add(button_Add);
            panel3.Controls.Add(TextBox_StudentId);
            panel3.Controls.Add(button_Clear);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(TextBox_Score);
            panel3.Controls.Add(TextBox_Description);
            panel3.Controls.Add(label5);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 401);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 292);
            panel3.TabIndex = 27;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(0, 71, 160);
            label3.Location = new Point(32, 71);
            label3.Name = "label3";
            label3.Size = new Size(147, 26);
            label3.TabIndex = 96;
            label3.Text = "Select Course";
            // 
            // ComboBox_SelectCourse
            // 
            ComboBox_SelectCourse.FormattingEnabled = true;
            ComboBox_SelectCourse.Location = new Point(185, 68);
            ComboBox_SelectCourse.Name = "ComboBox_SelectCourse";
            ComboBox_SelectCourse.Size = new Size(353, 34);
            ComboBox_SelectCourse.TabIndex = 95;
            // 
            // button_Add
            // 
            button_Add.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Add.BackColor = Color.FromArgb(0, 71, 160);
            button_Add.FlatStyle = FlatStyle.Flat;
            button_Add.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Add.ForeColor = Color.White;
            button_Add.Location = new Point(770, 235);
            button_Add.Name = "button_Add";
            button_Add.Size = new Size(143, 44);
            button_Add.TabIndex = 94;
            button_Add.Text = "Add";
            button_Add.UseVisualStyleBackColor = false;
            button_Add.Click += button_Add_Click;
            // 
            // TextBox_StudentId
            // 
            TextBox_StudentId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_StudentId.Location = new Point(185, 14);
            TextBox_StudentId.Name = "TextBox_StudentId";
            TextBox_StudentId.Size = new Size(151, 34);
            TextBox_StudentId.TabIndex = 88;
            // 
            // button_Clear
            // 
            button_Clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Clear.BackColor = Color.Goldenrod;
            button_Clear.FlatStyle = FlatStyle.Flat;
            button_Clear.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Clear.ForeColor = Color.White;
            button_Clear.Location = new Point(623, 235);
            button_Clear.Name = "button_Clear";
            button_Clear.Size = new Size(143, 44);
            button_Clear.TabIndex = 93;
            button_Clear.Text = "Clear";
            button_Clear.UseVisualStyleBackColor = false;
            button_Clear.Click += button_Clear_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.System;
            label1.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 71, 160);
            label1.Location = new Point(57, 22);
            label1.Name = "label1";
            label1.Size = new Size(122, 26);
            label1.TabIndex = 87;
            label1.Text = "Student Id :";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 71, 160);
            label2.Location = new Point(96, 129);
            label2.Name = "label2";
            label2.Size = new Size(83, 26);
            label2.TabIndex = 89;
            label2.Text = "Score : ";
            // 
            // TextBox_Score
            // 
            TextBox_Score.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Score.Location = new Point(185, 121);
            TextBox_Score.Name = "TextBox_Score";
            TextBox_Score.Size = new Size(198, 34);
            TextBox_Score.TabIndex = 90;
            // 
            // TextBox_Description
            // 
            TextBox_Description.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Description.Location = new Point(185, 170);
            TextBox_Description.Name = "TextBox_Description";
            TextBox_Description.Size = new Size(353, 34);
            TextBox_Description.TabIndex = 92;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 71, 160);
            label5.Location = new Point(46, 178);
            label5.Name = "label5";
            label5.Size = new Size(133, 26);
            label5.TabIndex = 91;
            label5.Text = "Description :";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // DataGridView_Score
            // 
            DataGridView_Score.AllowUserToAddRows = false;
            DataGridView_Score.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.White;
            DataGridView_Score.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            DataGridView_Score.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DataGridView_Score.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle5.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            DataGridView_Score.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            DataGridView_Score.ColumnHeadersHeight = 24;
            DataGridView_Score.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            DataGridView_Score.DefaultCellStyle = dataGridViewCellStyle6;
            DataGridView_Score.GridColor = Color.FromArgb(231, 229, 255);
            DataGridView_Score.Location = new Point(481, 103);
            DataGridView_Score.Name = "DataGridView_Score";
            DataGridView_Score.RowHeadersVisible = false;
            DataGridView_Score.RowHeadersWidth = 51;
            DataGridView_Score.RowTemplate.Height = 80;
            DataGridView_Score.Size = new Size(441, 284);
            DataGridView_Score.TabIndex = 28;
            DataGridView_Score.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Score.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Score.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Score.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Score.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Score.ThemeStyle.RowsStyle.Height = 80;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            panel4.BackColor = Color.FromArgb(0, 71, 160);
            panel4.Location = new Point(465, 95);
            panel4.Name = "panel4";
            panel4.Size = new Size(10, 292);
            panel4.TabIndex = 97;
            // 
            // ScoreForm
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(panel4);
            Controls.Add(DataGridView_Score);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(DataGridView_Student);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ScoreForm";
            Text = "ScoreForm";
            Load += ScoreForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Score).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label7;
        private Panel panel2;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Student;
        private Panel panel3;
        private Button button_Add;
        private TextBox TextBox_StudentId;
        private Button button_Clear;
        private Label label1;
        private Label label2;
        private TextBox TextBox_Score;
        private TextBox TextBox_Description;
        private Label label5;
        private ComboBox ComboBox_SelectCourse;
        private Label label3;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Score;
        private Label label4;
        private Panel panel4;
    }
}
namespace Student_Management_System
{
    partial class ManageCourseForm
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label7 = new Label();
            panel2 = new Panel();
            DataGridView_Course = new Guna.UI2.WinForms.Guna2DataGridView();
            panel3 = new Panel();
            Button_Clear = new Button();
            button_Delete = new Button();
            button_Update = new Button();
            TextBox_Search = new TextBox();
            Button_Search = new Button();
            TextBox_Id = new TextBox();
            label10 = new Label();
            TextBox_SubjectName = new TextBox();
            label11 = new Label();
            label12 = new Label();
            TextBox_Hour = new TextBox();
            TextBox_Description = new TextBox();
            label13 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Course).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 97);
            panel1.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(351, 29);
            label7.Name = "label7";
            label7.Size = new Size(226, 37);
            label7.TabIndex = 0;
            label7.Text = "Manage Course";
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
            // DataGridView_Course
            // 
            DataGridView_Course.AllowUserToAddRows = false;
            DataGridView_Course.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.White;
            DataGridView_Course.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            DataGridView_Course.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DataGridView_Course.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle5.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            DataGridView_Course.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            DataGridView_Course.ColumnHeadersHeight = 24;
            DataGridView_Course.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            DataGridView_Course.DefaultCellStyle = dataGridViewCellStyle6;
            DataGridView_Course.GridColor = Color.FromArgb(231, 229, 255);
            DataGridView_Course.Location = new Point(12, 153);
            DataGridView_Course.Name = "DataGridView_Course";
            DataGridView_Course.RowHeadersVisible = false;
            DataGridView_Course.RowHeadersWidth = 51;
            DataGridView_Course.RowTemplate.Height = 80;
            DataGridView_Course.Size = new Size(902, 234);
            DataGridView_Course.TabIndex = 24;
            DataGridView_Course.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Course.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Course.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Course.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.RowsStyle.Height = 80;
            DataGridView_Course.CellContentClick += DataGridView_Course_CellContentClick;
            DataGridView_Course.Click += DataGridView_Course_Click_1;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Controls.Add(TextBox_Id);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(TextBox_SubjectName);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(TextBox_Hour);
            panel3.Controls.Add(TextBox_Description);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(Button_Clear);
            panel3.Controls.Add(button_Delete);
            panel3.Controls.Add(button_Update);
            panel3.Location = new Point(0, 401);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 292);
            panel3.TabIndex = 27;
            // 
            // Button_Clear
            // 
            Button_Clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Button_Clear.BackColor = Color.FromArgb(0, 71, 160);
            Button_Clear.FlatStyle = FlatStyle.Flat;
            Button_Clear.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Clear.ForeColor = Color.White;
            Button_Clear.Location = new Point(474, 236);
            Button_Clear.Name = "Button_Clear";
            Button_Clear.Size = new Size(143, 44);
            Button_Clear.TabIndex = 97;
            Button_Clear.Text = "Clear";
            Button_Clear.UseVisualStyleBackColor = false;
            Button_Clear.Click += Button_Clear_Click;
            // 
            // button_Delete
            // 
            button_Delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Delete.BackColor = Color.Red;
            button_Delete.FlatStyle = FlatStyle.Flat;
            button_Delete.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Delete.ForeColor = Color.White;
            button_Delete.Location = new Point(770, 235);
            button_Delete.Name = "button_Delete";
            button_Delete.Size = new Size(143, 44);
            button_Delete.TabIndex = 94;
            button_Delete.Text = "Delete";
            button_Delete.UseVisualStyleBackColor = false;
            button_Delete.Click += button_Delete_Click;
            // 
            // button_Update
            // 
            button_Update.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Update.BackColor = Color.OliveDrab;
            button_Update.FlatStyle = FlatStyle.Flat;
            button_Update.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Update.ForeColor = Color.White;
            button_Update.Location = new Point(623, 235);
            button_Update.Name = "button_Update";
            button_Update.Size = new Size(143, 44);
            button_Update.TabIndex = 93;
            button_Update.Text = "Update";
            button_Update.UseVisualStyleBackColor = false;
            button_Update.Click += button_Update_Click;
            // 
            // TextBox_Search
            // 
            TextBox_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            TextBox_Search.Location = new Point(554, 107);
            TextBox_Search.Name = "TextBox_Search";
            TextBox_Search.Size = new Size(198, 34);
            TextBox_Search.TabIndex = 61;
            // 
            // Button_Search
            // 
            Button_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_Search.BackColor = Color.Goldenrod;
            Button_Search.FlatStyle = FlatStyle.Flat;
            Button_Search.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Search.ForeColor = Color.White;
            Button_Search.Location = new Point(770, 103);
            Button_Search.Name = "Button_Search";
            Button_Search.Size = new Size(143, 44);
            Button_Search.TabIndex = 62;
            Button_Search.Text = "Search";
            Button_Search.UseVisualStyleBackColor = false;
            Button_Search.Click += Button_Search_Click;
            // 
            // TextBox_Id
            // 
            TextBox_Id.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Id.Location = new Point(355, 45);
            TextBox_Id.Name = "TextBox_Id";
            TextBox_Id.Size = new Size(198, 34);
            TextBox_Id.TabIndex = 123;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label10.AutoSize = true;
            label10.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(0, 71, 160);
            label10.Location = new Point(355, 16);
            label10.Name = "label10";
            label10.Size = new Size(119, 26);
            label10.TabIndex = 122;
            label10.Text = "Subject id :";
            // 
            // TextBox_SubjectName
            // 
            TextBox_SubjectName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_SubjectName.Location = new Point(40, 45);
            TextBox_SubjectName.Name = "TextBox_SubjectName";
            TextBox_SubjectName.Size = new Size(198, 34);
            TextBox_SubjectName.TabIndex = 117;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label11.AutoSize = true;
            label11.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(0, 71, 160);
            label11.Location = new Point(40, 16);
            label11.Name = "label11";
            label11.Size = new Size(157, 26);
            label11.TabIndex = 116;
            label11.Text = "Subject Name :";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label12.AutoSize = true;
            label12.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(0, 71, 160);
            label12.Location = new Point(40, 92);
            label12.Name = "label12";
            label12.Size = new Size(73, 26);
            label12.TabIndex = 118;
            label12.Text = "Hour : ";
            // 
            // TextBox_Hour
            // 
            TextBox_Hour.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Hour.Location = new Point(40, 121);
            TextBox_Hour.Name = "TextBox_Hour";
            TextBox_Hour.Size = new Size(198, 34);
            TextBox_Hour.TabIndex = 119;
            // 
            // TextBox_Description
            // 
            TextBox_Description.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Description.Location = new Point(40, 199);
            TextBox_Description.Name = "TextBox_Description";
            TextBox_Description.Size = new Size(353, 34);
            TextBox_Description.TabIndex = 121;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label13.AutoSize = true;
            label13.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label13.ForeColor = Color.FromArgb(0, 71, 160);
            label13.Location = new Point(40, 170);
            label13.Name = "label13";
            label13.Size = new Size(133, 26);
            label13.TabIndex = 120;
            label13.Text = "Description :";
            label13.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ManageCourseForm
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(TextBox_Search);
            Controls.Add(Button_Search);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(DataGridView_Course);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ManageCourseForm";
            Text = "ManageCourseForm";
            Load += ManageCourseForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Course).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label7;
        private Panel panel2;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Course;
        private Panel panel3;
        private Button button_Delete;
        private Button button_Update;
        private Button Button_Clear;
        private TextBox TextBox_Search;
        private Button Button_Search;
        private TextBox TextBox_Id;
        private Label label10;
        private TextBox TextBox_SubjectName;
        private Label label11;
        private Label label12;
        private TextBox TextBox_Hour;
        private TextBox TextBox_Description;
        private Label label13;
    }
}
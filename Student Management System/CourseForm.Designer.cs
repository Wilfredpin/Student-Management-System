namespace Student_Management_System
{
    partial class CourseForm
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
            panel1 = new Panel();
            label7 = new Label();
            panel2 = new Panel();
            DataGridView_Course = new Guna.UI2.WinForms.Guna2DataGridView();
            panel3 = new Panel();
            button_Add = new Button();
            TextBox_SubjectName = new TextBox();
            button_Clear = new Button();
            label1 = new Label();
            label2 = new Label();
            TextBox_Hour = new TextBox();
            TextBox_Description = new TextBox();
            label5 = new Label();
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
            panel1.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(362, 29);
            label7.Name = "label7";
            label7.Size = new Size(179, 37);
            label7.TabIndex = 0;
            label7.Text = "New Course";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(0, 71, 160);
            panel2.Location = new Point(0, 387);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 8);
            panel2.TabIndex = 23;
            // 
            // DataGridView_Course
            // 
            DataGridView_Course.AllowUserToAddRows = false;
            DataGridView_Course.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            DataGridView_Course.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DataGridView_Course.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DataGridView_Course.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DataGridView_Course.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            DataGridView_Course.ColumnHeadersHeight = 24;
            DataGridView_Course.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            DataGridView_Course.DefaultCellStyle = dataGridViewCellStyle3;
            DataGridView_Course.GridColor = Color.FromArgb(231, 229, 255);
            DataGridView_Course.Location = new Point(12, 103);
            DataGridView_Course.Name = "DataGridView_Course";
            DataGridView_Course.RowHeadersVisible = false;
            DataGridView_Course.RowHeadersWidth = 51;
            DataGridView_Course.RowTemplate.Height = 80;
            DataGridView_Course.Size = new Size(902, 284);
            DataGridView_Course.TabIndex = 21;
            DataGridView_Course.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Course.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Course.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Course.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.RowsStyle.Height = 80;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(224, 224, 224);
            panel3.Controls.Add(button_Add);
            panel3.Controls.Add(TextBox_SubjectName);
            panel3.Controls.Add(button_Clear);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(TextBox_Hour);
            panel3.Controls.Add(TextBox_Description);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(0, 401);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 292);
            panel3.TabIndex = 24;
            // 
            // button_Add
            // 
            button_Add.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Add.BackColor = Color.FromArgb(0, 71, 160);
            button_Add.FlatStyle = FlatStyle.Flat;
            button_Add.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Add.ForeColor = Color.White;
            button_Add.Location = new Point(769, 238);
            button_Add.Name = "button_Add";
            button_Add.Size = new Size(143, 44);
            button_Add.TabIndex = 86;
            button_Add.Text = "Add";
            button_Add.UseVisualStyleBackColor = false;
            button_Add.Click += button_Add_Click;
            // 
            // TextBox_SubjectName
            // 
            TextBox_SubjectName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_SubjectName.Location = new Point(21, 46);
            TextBox_SubjectName.Name = "TextBox_SubjectName";
            TextBox_SubjectName.Size = new Size(198, 34);
            TextBox_SubjectName.TabIndex = 71;
            // 
            // button_Clear
            // 
            button_Clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Clear.BackColor = Color.Goldenrod;
            button_Clear.FlatStyle = FlatStyle.Flat;
            button_Clear.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Clear.ForeColor = Color.White;
            button_Clear.Location = new Point(622, 238);
            button_Clear.Name = "button_Clear";
            button_Clear.Size = new Size(143, 44);
            button_Clear.TabIndex = 85;
            button_Clear.Text = "Clear";
            button_Clear.UseVisualStyleBackColor = false;
            button_Clear.Click += button_Clear_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 71, 160);
            label1.Location = new Point(21, 17);
            label1.Name = "label1";
            label1.Size = new Size(157, 26);
            label1.TabIndex = 70;
            label1.Text = "Subject Name :";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 71, 160);
            label2.Location = new Point(21, 93);
            label2.Name = "label2";
            label2.Size = new Size(73, 26);
            label2.TabIndex = 72;
            label2.Text = "Hour : ";
            // 
            // TextBox_Hour
            // 
            TextBox_Hour.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Hour.Location = new Point(21, 122);
            TextBox_Hour.Name = "TextBox_Hour";
            TextBox_Hour.Size = new Size(198, 34);
            TextBox_Hour.TabIndex = 73;
            // 
            // TextBox_Description
            // 
            TextBox_Description.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Description.Location = new Point(21, 200);
            TextBox_Description.Name = "TextBox_Description";
            TextBox_Description.Size = new Size(353, 34);
            TextBox_Description.TabIndex = 80;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 71, 160);
            label5.Location = new Point(21, 171);
            label5.Name = "label5";
            label5.Size = new Size(133, 26);
            label5.TabIndex = 79;
            label5.Text = "Description :";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // CourseForm
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(DataGridView_Course);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "CourseForm";
            Text = "CourseForm1";
            Load += CourseForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Course).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label7;
        private Panel panel2;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Course;
        private Panel panel3;
        private Button button_Add;
        private TextBox TextBox_SubjectName;
        private Button button_Clear;
        private Label label1;
        private Label label2;
        private TextBox TextBox_Hour;
        private TextBox TextBox_Description;
        private Label label5;
    }
}
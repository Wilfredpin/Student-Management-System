namespace Student_Management_System
{
    partial class ManageScore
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
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            TextBox_Search = new TextBox();
            Button_Search = new Button();
            panel1 = new Panel();
            label7 = new Label();
            panel2 = new Panel();
            DataGridView_Course = new Guna.UI2.WinForms.Guna2DataGridView();
            panel3 = new Panel();
            TextBox_Id = new TextBox();
            label3 = new Label();
            TextBox_SubjectName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            TextBox_Hour = new TextBox();
            TextBox_Description = new TextBox();
            label5 = new Label();
            Button_Clear = new Button();
            button_Delete = new Button();
            button_Update = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Course).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // TextBox_Search
            // 
            TextBox_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            TextBox_Search.Location = new Point(563, 107);
            TextBox_Search.Name = "TextBox_Search";
            TextBox_Search.Size = new Size(198, 34);
            TextBox_Search.TabIndex = 66;
            // 
            // Button_Search
            // 
            Button_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_Search.BackColor = Color.Goldenrod;
            Button_Search.FlatStyle = FlatStyle.Flat;
            Button_Search.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Search.ForeColor = Color.White;
            Button_Search.Location = new Point(779, 103);
            Button_Search.Name = "Button_Search";
            Button_Search.Size = new Size(143, 44);
            Button_Search.TabIndex = 67;
            Button_Search.Text = "Search";
            Button_Search.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 97);
            panel1.TabIndex = 64;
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
            label7.Click += label7_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(0, 71, 160);
            panel2.Location = new Point(8, 387);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 8);
            panel2.TabIndex = 65;
            // 
            // DataGridView_Course
            // 
            DataGridView_Course.AllowUserToAddRows = false;
            DataGridView_Course.AllowUserToDeleteRows = false;
            dataGridViewCellStyle10.BackColor = Color.White;
            DataGridView_Course.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            DataGridView_Course.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DataGridView_Course.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle11.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            DataGridView_Course.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            DataGridView_Course.ColumnHeadersHeight = 24;
            DataGridView_Course.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            DataGridView_Course.DefaultCellStyle = dataGridViewCellStyle12;
            DataGridView_Course.GridColor = Color.FromArgb(231, 229, 255);
            DataGridView_Course.Location = new Point(20, 153);
            DataGridView_Course.Name = "DataGridView_Course";
            DataGridView_Course.RowHeadersVisible = false;
            DataGridView_Course.RowHeadersWidth = 51;
            DataGridView_Course.RowTemplate.Height = 80;
            DataGridView_Course.Size = new Size(902, 234);
            DataGridView_Course.TabIndex = 63;
            DataGridView_Course.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Course.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Course.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Course.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.RowsStyle.Height = 80;
            // 
            // panel3
            // 
            panel3.Controls.Add(Button_Clear);
            panel3.Controls.Add(TextBox_Id);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(button_Delete);
            panel3.Controls.Add(TextBox_SubjectName);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(button_Update);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(TextBox_Hour);
            panel3.Controls.Add(TextBox_Description);
            panel3.Controls.Add(label5);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 401);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 292);
            panel3.TabIndex = 68;
            // 
            // TextBox_Id
            // 
            TextBox_Id.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Id.Location = new Point(335, 44);
            TextBox_Id.Name = "TextBox_Id";
            TextBox_Id.Size = new Size(198, 34);
            TextBox_Id.TabIndex = 104;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(0, 71, 160);
            label3.Location = new Point(335, 15);
            label3.Name = "label3";
            label3.Size = new Size(119, 26);
            label3.TabIndex = 103;
            label3.Text = "Subject id :";
            // 
            // TextBox_SubjectName
            // 
            TextBox_SubjectName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_SubjectName.Location = new Point(20, 44);
            TextBox_SubjectName.Name = "TextBox_SubjectName";
            TextBox_SubjectName.Size = new Size(198, 34);
            TextBox_SubjectName.TabIndex = 98;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 71, 160);
            label1.Location = new Point(20, 15);
            label1.Name = "label1";
            label1.Size = new Size(157, 26);
            label1.TabIndex = 97;
            label1.Text = "Subject Name :";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 71, 160);
            label2.Location = new Point(20, 91);
            label2.Name = "label2";
            label2.Size = new Size(73, 26);
            label2.TabIndex = 99;
            label2.Text = "Hour : ";
            // 
            // TextBox_Hour
            // 
            TextBox_Hour.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Hour.Location = new Point(20, 120);
            TextBox_Hour.Name = "TextBox_Hour";
            TextBox_Hour.Size = new Size(198, 34);
            TextBox_Hour.TabIndex = 100;
            // 
            // TextBox_Description
            // 
            TextBox_Description.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TextBox_Description.Location = new Point(20, 198);
            TextBox_Description.Name = "TextBox_Description";
            TextBox_Description.Size = new Size(353, 34);
            TextBox_Description.TabIndex = 102;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 71, 160);
            label5.Location = new Point(20, 169);
            label5.Name = "label5";
            label5.Size = new Size(133, 26);
            label5.TabIndex = 101;
            label5.Text = "Description :";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Button_Clear
            // 
            Button_Clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Button_Clear.BackColor = Color.FromArgb(0, 71, 160);
            Button_Clear.FlatStyle = FlatStyle.Flat;
            Button_Clear.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Clear.ForeColor = Color.White;
            Button_Clear.Location = new Point(484, 237);
            Button_Clear.Name = "Button_Clear";
            Button_Clear.Size = new Size(143, 44);
            Button_Clear.TabIndex = 107;
            Button_Clear.Text = "Clear";
            Button_Clear.UseVisualStyleBackColor = false;
            // 
            // button_Delete
            // 
            button_Delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Delete.BackColor = Color.Red;
            button_Delete.FlatStyle = FlatStyle.Flat;
            button_Delete.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Delete.ForeColor = Color.White;
            button_Delete.Location = new Point(780, 236);
            button_Delete.Name = "button_Delete";
            button_Delete.Size = new Size(143, 44);
            button_Delete.TabIndex = 106;
            button_Delete.Text = "Delete";
            button_Delete.UseVisualStyleBackColor = false;
            // 
            // button_Update
            // 
            button_Update.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Update.BackColor = Color.OliveDrab;
            button_Update.FlatStyle = FlatStyle.Flat;
            button_Update.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Update.ForeColor = Color.White;
            button_Update.Location = new Point(633, 236);
            button_Update.Name = "button_Update";
            button_Update.Size = new Size(143, 44);
            button_Update.TabIndex = 105;
            button_Update.Text = "Update";
            button_Update.UseVisualStyleBackColor = false;
            // 
            // ManageScore
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(panel3);
            Controls.Add(TextBox_Search);
            Controls.Add(Button_Search);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(DataGridView_Course);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "ManageScore";
            Text = "ManageScore";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Course).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBox_Search;
        private Button Button_Search;
        private Panel panel1;
        private Label label7;
        private Panel panel2;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Course;
        private Panel panel3;
        private TextBox TextBox_Id;
        private Label label3;
        private TextBox TextBox_SubjectName;
        private Label label1;
        private Label label2;
        private TextBox TextBox_Hour;
        private TextBox TextBox_Description;
        private Label label5;
        private Button Button_Clear;
        private Button button_Delete;
        private Button button_Update;
    }
}
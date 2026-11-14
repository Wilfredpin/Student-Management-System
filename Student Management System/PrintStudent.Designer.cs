namespace Student_Management_System
{
    partial class PrintStudent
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
            panel2 = new Panel();
            panel1 = new Panel();
            label7 = new Label();
            DataGridView_Student = new Guna.UI2.WinForms.Guna2DataGridView();
            panel3 = new Panel();
            Button_Print = new Button();
            radioButton_All = new RadioButton();
            radioButton_Female = new RadioButton();
            radioButton_Male = new RadioButton();
            label4 = new Label();
            comboBox_class = new ComboBox();
            label1 = new Label();
            button_search = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(0, 71, 160);
            panel2.Location = new Point(0, 6);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 8);
            panel2.TabIndex = 63;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Location = new Point(-2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 90);
            panel1.TabIndex = 62;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(343, 29);
            label7.Name = "label7";
            label7.Size = new Size(253, 37);
            label7.TabIndex = 0;
            label7.Text = "Print Student List";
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
            DataGridView_Student.Location = new Point(10, 141);
            DataGridView_Student.Name = "DataGridView_Student";
            DataGridView_Student.RowHeadersVisible = false;
            DataGridView_Student.RowHeadersWidth = 51;
            DataGridView_Student.RowTemplate.Height = 80;
            DataGridView_Student.Size = new Size(919, 438);
            DataGridView_Student.TabIndex = 61;
            DataGridView_Student.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Student.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Student.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Student.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.RowsStyle.Height = 80;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Controls.Add(Button_Print);
            panel3.Controls.Add(radioButton_All);
            panel3.Controls.Add(radioButton_Female);
            panel3.Controls.Add(radioButton_Male);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(panel2);
            panel3.Location = new Point(0, 585);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 108);
            panel3.TabIndex = 66;
            // 
            // Button_Print
            // 
            Button_Print.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Button_Print.BackColor = Color.FromArgb(0, 71, 160);
            Button_Print.FlatStyle = FlatStyle.Flat;
            Button_Print.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Print.ForeColor = Color.White;
            Button_Print.Location = new Point(779, 52);
            Button_Print.Name = "Button_Print";
            Button_Print.Size = new Size(143, 44);
            Button_Print.TabIndex = 68;
            Button_Print.Text = "Print";
            Button_Print.UseVisualStyleBackColor = false;
            Button_Print.Click += Button_Print_Click;
            // 
            // radioButton_All
            // 
            radioButton_All.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton_All.AutoSize = true;
            radioButton_All.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_All.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_All.Location = new Point(304, 38);
            radioButton_All.Name = "radioButton_All";
            radioButton_All.Size = new Size(57, 30);
            radioButton_All.TabIndex = 67;
            radioButton_All.TabStop = true;
            radioButton_All.Text = "All";
            radioButton_All.UseVisualStyleBackColor = true;
            // 
            // radioButton_Female
            // 
            radioButton_Female.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton_Female.AutoSize = true;
            radioButton_Female.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Female.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Female.Location = new Point(195, 38);
            radioButton_Female.Name = "radioButton_Female";
            radioButton_Female.Size = new Size(103, 30);
            radioButton_Female.TabIndex = 66;
            radioButton_Female.TabStop = true;
            radioButton_Female.Text = "Female";
            radioButton_Female.UseVisualStyleBackColor = true;
            // 
            // radioButton_Male
            // 
            radioButton_Male.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            radioButton_Male.AutoSize = true;
            radioButton_Male.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Male.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Male.Location = new Point(113, 38);
            radioButton_Male.Name = "radioButton_Male";
            radioButton_Male.Size = new Size(78, 30);
            radioButton_Male.TabIndex = 65;
            radioButton_Male.TabStop = true;
            radioButton_Male.Text = "Male";
            radioButton_Male.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 71, 160);
            label4.Location = new Point(12, 42);
            label4.Name = "label4";
            label4.Size = new Size(94, 26);
            label4.TabIndex = 64;
            label4.Text = "Gender :";
            // 
            // comboBox_class
            // 
            comboBox_class.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBox_class.FormattingEnabled = true;
            comboBox_class.Location = new Point(575, 96);
            comboBox_class.Name = "comboBox_class";
            comboBox_class.Size = new Size(198, 34);
            comboBox_class.TabIndex = 67;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 71, 160);
            label1.Location = new Point(430, 99);
            label1.Name = "label1";
            label1.Size = new Size(139, 26);
            label1.TabIndex = 68;
            label1.Text = "Select Class :";
            // 
            // button_search
            // 
            button_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_search.BackColor = Color.FromArgb(0, 71, 160);
            button_search.FlatStyle = FlatStyle.Flat;
            button_search.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_search.ForeColor = Color.White;
            button_search.Location = new Point(779, 93);
            button_search.Name = "button_search";
            button_search.Size = new Size(143, 44);
            button_search.TabIndex = 69;
            button_search.Text = "Search";
            button_search.UseVisualStyleBackColor = false;
            button_search.Click += button_search_Click;
            // 
            // PrintStudent
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(button_search);
            Controls.Add(label1);
            Controls.Add(comboBox_class);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(DataGridView_Student);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "PrintStudent";
            Text = "Print";
            Load += Print_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBox_Search;
        private Panel panel2;
        private Panel panel1;
        private Label label7;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Student;
        private Panel panel3;
        private RadioButton radioButton_Female;
        private RadioButton radioButton_Male;
        private Label label4;
        private RadioButton radioButton_All;
        private Button Button_Print;
        private ComboBox comboBox_class;
        private Label label1;
        private Button button_search;
    }
}
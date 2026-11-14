namespace Student_Management_System
{
    partial class PrintCourse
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
            button_search = new Button();
            panel1 = new Panel();
            label7 = new Label();
            DataGridView_Course = new Guna.UI2.WinForms.Guna2DataGridView();
            TextBox_Search = new TextBox();
            panel2 = new Panel();
            Button_PrintCourse = new Button();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Course).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // button_search
            // 
            button_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_search.BackColor = Color.FromArgb(0, 71, 160);
            button_search.FlatStyle = FlatStyle.Flat;
            button_search.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_search.ForeColor = Color.White;
            button_search.Location = new Point(780, 93);
            button_search.Name = "button_search";
            button_search.Size = new Size(143, 44);
            button_search.TabIndex = 75;
            button_search.Text = "Search";
            button_search.UseVisualStyleBackColor = false;
            button_search.Click += button_search_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 90);
            panel1.TabIndex = 71;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(343, 29);
            label7.Name = "label7";
            label7.Size = new Size(281, 37);
            label7.TabIndex = 0;
            label7.Text = "Wdemy Course List";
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
            DataGridView_Course.Location = new Point(11, 141);
            DataGridView_Course.Name = "DataGridView_Course";
            DataGridView_Course.RowHeadersVisible = false;
            DataGridView_Course.RowHeadersWidth = 51;
            DataGridView_Course.RowTemplate.Height = 80;
            DataGridView_Course.Size = new Size(919, 438);
            DataGridView_Course.TabIndex = 70;
            DataGridView_Course.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Course.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Course.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Course.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Course.ThemeStyle.RowsStyle.Height = 80;
            // 
            // TextBox_Search
            // 
            TextBox_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            TextBox_Search.Location = new Point(588, 99);
            TextBox_Search.Name = "TextBox_Search";
            TextBox_Search.Size = new Size(186, 34);
            TextBox_Search.TabIndex = 76;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(Button_PrintCourse);
            panel2.Location = new Point(0, 568);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 125);
            panel2.TabIndex = 77;
            // 
            // Button_PrintCourse
            // 
            Button_PrintCourse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_PrintCourse.BackColor = Color.FromArgb(0, 71, 160);
            Button_PrintCourse.FlatStyle = FlatStyle.Flat;
            Button_PrintCourse.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_PrintCourse.ForeColor = Color.White;
            Button_PrintCourse.Location = new Point(779, 69);
            Button_PrintCourse.Name = "Button_PrintCourse";
            Button_PrintCourse.Size = new Size(143, 44);
            Button_PrintCourse.TabIndex = 78;
            Button_PrintCourse.Text = "Print";
            Button_PrintCourse.UseVisualStyleBackColor = false;
            Button_PrintCourse.Click += Button_PrintCourse_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(0, 71, 160);
            panel3.Location = new Point(0, 554);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 8);
            panel3.TabIndex = 78;
            panel3.Paint += panel3_Paint;
            // 
            // PrintCourse
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(TextBox_Search);
            Controls.Add(button_search);
            Controls.Add(panel1);
            Controls.Add(DataGridView_Course);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "PrintCourse";
            Text = "PrintForm";
            Load += PrintCourse_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Course).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_search;
        private Panel panel1;
        private Label label7;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Course;
        private TextBox TextBox_Search;
        private Panel panel2;
        private Panel panel3;
        private Button Button_PrintCourse;
    }
}
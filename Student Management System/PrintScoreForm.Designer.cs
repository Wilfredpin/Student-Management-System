namespace Student_Management_System
{
    partial class PrintScoreForm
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            TextBox_Search = new TextBox();
            button_search = new Button();
            panel1 = new Panel();
            label7 = new Label();
            DataGridView_Score = new Guna.UI2.WinForms.Guna2DataGridView();
            panel2 = new Panel();
            Button_PrintCourse = new Button();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Score).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // TextBox_Search
            // 
            TextBox_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            TextBox_Search.Location = new Point(589, 100);
            TextBox_Search.Name = "TextBox_Search";
            TextBox_Search.Size = new Size(186, 34);
            TextBox_Search.TabIndex = 82;
            // 
            // button_search
            // 
            button_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_search.BackColor = Color.FromArgb(0, 71, 160);
            button_search.FlatStyle = FlatStyle.Flat;
            button_search.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_search.ForeColor = Color.White;
            button_search.Location = new Point(781, 94);
            button_search.Name = "button_search";
            button_search.Size = new Size(143, 44);
            button_search.TabIndex = 81;
            button_search.Text = "Search";
            button_search.UseVisualStyleBackColor = false;
            button_search.Click += button_search_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 90);
            panel1.TabIndex = 80;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(338, 22);
            label7.Name = "label7";
            label7.Size = new Size(294, 37);
            label7.TabIndex = 0;
            label7.Text = "Wdemy Student List";
            label7.Click += label7_Click;
            // 
            // DataGridView_Score
            // 
            DataGridView_Score.AllowUserToAddRows = false;
            DataGridView_Score.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = Color.White;
            DataGridView_Score.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            DataGridView_Score.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DataGridView_Score.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle8.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            DataGridView_Score.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            DataGridView_Score.ColumnHeadersHeight = 24;
            DataGridView_Score.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            DataGridView_Score.DefaultCellStyle = dataGridViewCellStyle9;
            DataGridView_Score.GridColor = Color.FromArgb(231, 229, 255);
            DataGridView_Score.Location = new Point(12, 142);
            DataGridView_Score.Name = "DataGridView_Score";
            DataGridView_Score.RowHeadersVisible = false;
            DataGridView_Score.RowHeadersWidth = 51;
            DataGridView_Score.RowTemplate.Height = 80;
            DataGridView_Score.Size = new Size(919, 397);
            DataGridView_Score.TabIndex = 79;
            DataGridView_Score.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Score.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Score.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Score.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Score.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Score.ThemeStyle.RowsStyle.Height = 80;
            // 
            // panel2
            // 
            panel2.Controls.Add(Button_PrintCourse);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 562);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 131);
            panel2.TabIndex = 83;
            // 
            // Button_PrintCourse
            // 
            Button_PrintCourse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_PrintCourse.BackColor = Color.FromArgb(0, 71, 160);
            Button_PrintCourse.FlatStyle = FlatStyle.Flat;
            Button_PrintCourse.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_PrintCourse.ForeColor = Color.White;
            Button_PrintCourse.Location = new Point(780, 75);
            Button_PrintCourse.Name = "Button_PrintCourse";
            Button_PrintCourse.Size = new Size(143, 44);
            Button_PrintCourse.TabIndex = 78;
            Button_PrintCourse.Text = "Print";
            Button_PrintCourse.UseVisualStyleBackColor = false;
            Button_PrintCourse.Click += Button_PrintCourse_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 71, 160);
            panel3.Location = new Point(0, 548);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 8);
            panel3.TabIndex = 84;
            // 
            // PrintScoreForm
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(TextBox_Search);
            Controls.Add(button_search);
            Controls.Add(panel1);
            Controls.Add(DataGridView_Score);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "PrintScoreForm";
            Text = "PrintScoreForm";
            Load += PrintScoreForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Score).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox TextBox_Search;
        private Button button_search;
        private Panel panel1;
        private Label label7;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Score;
        private Panel panel2;
        private Button Button_PrintCourse;
        private Panel panel3;
    }
}
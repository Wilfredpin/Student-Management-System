namespace Student_Management_System
{
    partial class Register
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
            DataGridView_Student = new Guna.UI2.WinForms.Guna2DataGridView();
            panel1 = new Panel();
            label7 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            button_Add = new Button();
            TextBox_FirstName = new TextBox();
            button_Clear = new Button();
            label1 = new Label();
            TextBox_Phone = new TextBox();
            label2 = new Label();
            label6 = new Label();
            TextBox_LastName = new TextBox();
            button_Upload = new Button();
            label3 = new Label();
            PictureBox_Photo = new PictureBox();
            BirthDate = new DateTimePicker();
            TextBox_Address = new TextBox();
            label4 = new Label();
            label5 = new Label();
            radioButton_Male = new RadioButton();
            radioButton_Female = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PictureBox_Photo).BeginInit();
            SuspendLayout();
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
            DataGridView_Student.Location = new Point(12, 99);
            DataGridView_Student.Name = "DataGridView_Student";
            DataGridView_Student.RowHeadersVisible = false;
            DataGridView_Student.RowHeadersWidth = 51;
            DataGridView_Student.RowTemplate.Height = 80;
            DataGridView_Student.Size = new Size(902, 284);
            DataGridView_Student.TabIndex = 3;
            DataGridView_Student.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Student.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Student.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Student.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.RowsStyle.Height = 80;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 97);
            panel1.TabIndex = 19;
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
            label7.Text = "Registration";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(0, 71, 160);
            panel2.Location = new Point(0, 383);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 8);
            panel2.TabIndex = 20;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Controls.Add(button_Add);
            panel3.Controls.Add(TextBox_FirstName);
            panel3.Controls.Add(button_Clear);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(TextBox_Phone);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(TextBox_LastName);
            panel3.Controls.Add(button_Upload);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(PictureBox_Photo);
            panel3.Controls.Add(BirthDate);
            panel3.Controls.Add(TextBox_Address);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(radioButton_Male);
            panel3.Controls.Add(radioButton_Female);
            panel3.Location = new Point(0, 389);
            panel3.Name = "panel3";
            panel3.Size = new Size(934, 304);
            panel3.TabIndex = 21;
            // 
            // button_Add
            // 
            button_Add.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Add.BackColor = Color.FromArgb(0, 71, 160);
            button_Add.FlatStyle = FlatStyle.Flat;
            button_Add.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Add.ForeColor = Color.White;
            button_Add.Location = new Point(773, 245);
            button_Add.Name = "button_Add";
            button_Add.Size = new Size(143, 44);
            button_Add.TabIndex = 52;
            button_Add.Text = "Add";
            button_Add.UseVisualStyleBackColor = false;
            // 
            // TextBox_FirstName
            // 
            TextBox_FirstName.Anchor = AnchorStyles.None;
            TextBox_FirstName.Location = new Point(179, 21);
            TextBox_FirstName.Name = "TextBox_FirstName";
            TextBox_FirstName.Size = new Size(198, 34);
            TextBox_FirstName.TabIndex = 37;
            // 
            // button_Clear
            // 
            button_Clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Clear.BackColor = Color.Goldenrod;
            button_Clear.FlatStyle = FlatStyle.Flat;
            button_Clear.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Clear.ForeColor = Color.White;
            button_Clear.Location = new Point(626, 245);
            button_Clear.Name = "button_Clear";
            button_Clear.Size = new Size(143, 44);
            button_Clear.TabIndex = 51;
            button_Clear.Text = "Clear";
            button_Clear.UseVisualStyleBackColor = false;
            button_Clear.Click += button_Clear_Click_1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 71, 160);
            label1.Location = new Point(48, 24);
            label1.Name = "label1";
            label1.Size = new Size(125, 26);
            label1.TabIndex = 36;
            label1.Text = "First Name :";
            // 
            // TextBox_Phone
            // 
            TextBox_Phone.Anchor = AnchorStyles.None;
            TextBox_Phone.Location = new Point(179, 182);
            TextBox_Phone.Name = "TextBox_Phone";
            TextBox_Phone.Size = new Size(212, 34);
            TextBox_Phone.TabIndex = 50;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 71, 160);
            label2.Location = new Point(414, 24);
            label2.Name = "label2";
            label2.Size = new Size(123, 26);
            label2.TabIndex = 38;
            label2.Text = "Last Name :";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(0, 71, 160);
            label6.Location = new Point(87, 185);
            label6.Name = "label6";
            label6.Size = new Size(82, 26);
            label6.TabIndex = 49;
            label6.Text = "Phone :";
            // 
            // TextBox_LastName
            // 
            TextBox_LastName.Anchor = AnchorStyles.None;
            TextBox_LastName.Location = new Point(541, 21);
            TextBox_LastName.Name = "TextBox_LastName";
            TextBox_LastName.Size = new Size(198, 34);
            TextBox_LastName.TabIndex = 39;
            // 
            // button_Upload
            // 
            button_Upload.Anchor = AnchorStyles.None;
            button_Upload.BackColor = Color.LightGray;
            button_Upload.FlatStyle = FlatStyle.Flat;
            button_Upload.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Upload.ForeColor = Color.FromArgb(0, 71, 160);
            button_Upload.Location = new Point(773, 143);
            button_Upload.Name = "button_Upload";
            button_Upload.Size = new Size(143, 44);
            button_Upload.TabIndex = 48;
            button_Upload.Text = "Upload";
            button_Upload.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(0, 71, 160);
            label3.Location = new Point(27, 91);
            label3.Name = "label3";
            label3.Size = new Size(146, 26);
            label3.TabIndex = 40;
            label3.Text = "Date Of Birth :";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PictureBox_Photo
            // 
            PictureBox_Photo.Anchor = AnchorStyles.None;
            PictureBox_Photo.BackColor = Color.Gainsboro;
            PictureBox_Photo.Location = new Point(773, 18);
            PictureBox_Photo.Name = "PictureBox_Photo";
            PictureBox_Photo.Size = new Size(143, 119);
            PictureBox_Photo.TabIndex = 47;
            PictureBox_Photo.TabStop = false;
            // 
            // BirthDate
            // 
            BirthDate.Anchor = AnchorStyles.None;
            BirthDate.Location = new Point(179, 85);
            BirthDate.Name = "BirthDate";
            BirthDate.Size = new Size(236, 34);
            BirthDate.TabIndex = 41;
            // 
            // TextBox_Address
            // 
            TextBox_Address.Anchor = AnchorStyles.None;
            TextBox_Address.Location = new Point(179, 140);
            TextBox_Address.Name = "TextBox_Address";
            TextBox_Address.Size = new Size(560, 34);
            TextBox_Address.TabIndex = 46;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 71, 160);
            label4.Location = new Point(440, 89);
            label4.Name = "label4";
            label4.Size = new Size(94, 26);
            label4.TabIndex = 42;
            label4.Text = "Gender :";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 71, 160);
            label5.Location = new Point(72, 143);
            label5.Name = "label5";
            label5.Size = new Size(101, 26);
            label5.TabIndex = 45;
            label5.Text = "Address :";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // radioButton_Male
            // 
            radioButton_Male.Anchor = AnchorStyles.None;
            radioButton_Male.AutoSize = true;
            radioButton_Male.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Male.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Male.Location = new Point(541, 85);
            radioButton_Male.Name = "radioButton_Male";
            radioButton_Male.Size = new Size(78, 30);
            radioButton_Male.TabIndex = 43;
            radioButton_Male.TabStop = true;
            radioButton_Male.Text = "Male";
            radioButton_Male.UseVisualStyleBackColor = true;
            // 
            // radioButton_Female
            // 
            radioButton_Female.Anchor = AnchorStyles.None;
            radioButton_Female.AutoSize = true;
            radioButton_Female.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Female.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Female.Location = new Point(623, 85);
            radioButton_Female.Name = "radioButton_Female";
            radioButton_Female.Size = new Size(103, 30);
            radioButton_Female.TabIndex = 44;
            radioButton_Female.TabStop = true;
            radioButton_Female.Text = "Female";
            radioButton_Female.UseVisualStyleBackColor = true;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(934, 693);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(DataGridView_Student);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            Load += Register_Load;
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PictureBox_Photo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Student;
        private Panel panel1;
        private Label label7;
        private Panel panel2;
        private Panel panel3;
        private Button button_Add;
        private TextBox TextBox_FirstName;
        private Button button_Clear;
        private Label label1;
        private TextBox TextBox_Phone;
        private Label label2;
        private Label label6;
        private TextBox TextBox_LastName;
        private Button button_Upload;
        private Label label3;
        private PictureBox PictureBox_Photo;
        private DateTimePicker BirthDate;
        private TextBox TextBox_Address;
        private Label label4;
        private Label label5;
        private RadioButton radioButton_Male;
        private RadioButton radioButton_Female;
    }
}
namespace Student_Management_System
{
    partial class ManageStudentForm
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
            TextBox_Id = new TextBox();
            label8 = new Label();
            Clear = new Button();
            button_Delete = new Button();
            button_Update = new Button();
            TextBox_Phone = new TextBox();
            label6 = new Label();
            button_Upload = new Button();
            PictureBox_Photo = new PictureBox();
            TextBox_Address = new TextBox();
            label5 = new Label();
            radioButton_Female = new RadioButton();
            radioButton_Male = new RadioButton();
            label4 = new Label();
            BirthDate = new DateTimePicker();
            label3 = new Label();
            TextBox_LastName = new TextBox();
            label2 = new Label();
            TextBox_FirstName = new TextBox();
            label1 = new Label();
            Button_Search = new Button();
            TextBox_Search = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PictureBox_Photo).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(0, 71, 160);
            panel2.Location = new Point(3, 423);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 8);
            panel2.TabIndex = 40;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 90);
            panel1.TabIndex = 39;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(343, 29);
            label7.Name = "label7";
            label7.Size = new Size(254, 37);
            label7.TabIndex = 0;
            label7.Text = "Manage Students";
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
            DataGridView_Student.Location = new Point(12, 141);
            DataGridView_Student.Name = "DataGridView_Student";
            DataGridView_Student.RowHeadersVisible = false;
            DataGridView_Student.RowHeadersWidth = 51;
            DataGridView_Student.RowTemplate.Height = 80;
            DataGridView_Student.Size = new Size(919, 270);
            DataGridView_Student.TabIndex = 23;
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
            panel3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.Controls.Add(TextBox_Id);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(Clear);
            panel3.Controls.Add(button_Delete);
            panel3.Controls.Add(button_Update);
            panel3.Controls.Add(TextBox_Phone);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(button_Upload);
            panel3.Controls.Add(PictureBox_Photo);
            panel3.Controls.Add(TextBox_Address);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(radioButton_Female);
            panel3.Controls.Add(radioButton_Male);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(BirthDate);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(TextBox_LastName);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(TextBox_FirstName);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(0, 431);
            panel3.Name = "panel3";
            panel3.Size = new Size(931, 260);
            panel3.TabIndex = 41;
            // 
            // TextBox_Id
            // 
            TextBox_Id.Anchor = AnchorStyles.None;
            TextBox_Id.Location = new Point(633, 128);
            TextBox_Id.Name = "TextBox_Id";
            TextBox_Id.Size = new Size(105, 34);
            TextBox_Id.TabIndex = 61;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.None;
            label8.AutoSize = true;
            label8.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(0, 71, 160);
            label8.Location = new Point(556, 131);
            label8.Name = "label8";
            label8.Size = new Size(71, 26);
            label8.TabIndex = 60;
            label8.Text = "Id No :";
            // 
            // Clear
            // 
            Clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Clear.BackColor = Color.FromArgb(0, 71, 160);
            Clear.FlatStyle = FlatStyle.Flat;
            Clear.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Clear.ForeColor = Color.White;
            Clear.Location = new Point(470, 206);
            Clear.Name = "Clear";
            Clear.Size = new Size(143, 44);
            Clear.TabIndex = 59;
            Clear.Text = "Clear";
            Clear.UseVisualStyleBackColor = false;
            Clear.Click += Clear_Click_1;
            // 
            // button_Delete
            // 
            button_Delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Delete.BackColor = Color.Red;
            button_Delete.FlatStyle = FlatStyle.Flat;
            button_Delete.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Delete.ForeColor = Color.White;
            button_Delete.Location = new Point(767, 205);
            button_Delete.Name = "button_Delete";
            button_Delete.Size = new Size(143, 44);
            button_Delete.TabIndex = 58;
            button_Delete.Text = "Delete";
            button_Delete.UseVisualStyleBackColor = false;
            button_Delete.Click += button_Delete_Click_1;
            // 
            // button_Update
            // 
            button_Update.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Update.BackColor = Color.OliveDrab;
            button_Update.FlatStyle = FlatStyle.Flat;
            button_Update.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Update.ForeColor = Color.White;
            button_Update.Location = new Point(620, 205);
            button_Update.Name = "button_Update";
            button_Update.Size = new Size(143, 44);
            button_Update.TabIndex = 57;
            button_Update.Text = "Update";
            button_Update.UseVisualStyleBackColor = false;
            button_Update.Click += button_Update_Click_1;
            // 
            // TextBox_Phone
            // 
            TextBox_Phone.Anchor = AnchorStyles.None;
            TextBox_Phone.Location = new Point(173, 170);
            TextBox_Phone.Name = "TextBox_Phone";
            TextBox_Phone.Size = new Size(212, 34);
            TextBox_Phone.TabIndex = 56;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(0, 71, 160);
            label6.Location = new Point(81, 173);
            label6.Name = "label6";
            label6.Size = new Size(82, 26);
            label6.TabIndex = 55;
            label6.Text = "Phone :";
            // 
            // button_Upload
            // 
            button_Upload.Anchor = AnchorStyles.None;
            button_Upload.BackColor = Color.LightGray;
            button_Upload.FlatStyle = FlatStyle.Flat;
            button_Upload.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Upload.ForeColor = Color.FromArgb(0, 71, 160);
            button_Upload.Location = new Point(767, 131);
            button_Upload.Name = "button_Upload";
            button_Upload.Size = new Size(143, 44);
            button_Upload.TabIndex = 54;
            button_Upload.Text = "Upload";
            button_Upload.UseVisualStyleBackColor = false;
            // 
            // PictureBox_Photo
            // 
            PictureBox_Photo.Anchor = AnchorStyles.None;
            PictureBox_Photo.BackColor = Color.Gainsboro;
            PictureBox_Photo.Location = new Point(767, 6);
            PictureBox_Photo.Name = "PictureBox_Photo";
            PictureBox_Photo.Size = new Size(143, 119);
            PictureBox_Photo.TabIndex = 53;
            PictureBox_Photo.TabStop = false;
            // 
            // TextBox_Address
            // 
            TextBox_Address.Anchor = AnchorStyles.None;
            TextBox_Address.Location = new Point(173, 128);
            TextBox_Address.Name = "TextBox_Address";
            TextBox_Address.Size = new Size(358, 34);
            TextBox_Address.TabIndex = 52;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 71, 160);
            label5.Location = new Point(66, 131);
            label5.Name = "label5";
            label5.Size = new Size(101, 26);
            label5.TabIndex = 51;
            label5.Text = "Address :";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // radioButton_Female
            // 
            radioButton_Female.Anchor = AnchorStyles.None;
            radioButton_Female.AutoSize = true;
            radioButton_Female.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Female.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Female.Location = new Point(617, 73);
            radioButton_Female.Name = "radioButton_Female";
            radioButton_Female.Size = new Size(103, 30);
            radioButton_Female.TabIndex = 50;
            radioButton_Female.TabStop = true;
            radioButton_Female.Text = "Female";
            radioButton_Female.UseVisualStyleBackColor = true;
            // 
            // radioButton_Male
            // 
            radioButton_Male.Anchor = AnchorStyles.None;
            radioButton_Male.AutoSize = true;
            radioButton_Male.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Male.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Male.Location = new Point(535, 73);
            radioButton_Male.Name = "radioButton_Male";
            radioButton_Male.Size = new Size(78, 30);
            radioButton_Male.TabIndex = 49;
            radioButton_Male.TabStop = true;
            radioButton_Male.Text = "Male";
            radioButton_Male.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 71, 160);
            label4.Location = new Point(434, 77);
            label4.Name = "label4";
            label4.Size = new Size(94, 26);
            label4.TabIndex = 48;
            label4.Text = "Gender :";
            // 
            // BirthDate
            // 
            BirthDate.Anchor = AnchorStyles.None;
            BirthDate.Location = new Point(173, 73);
            BirthDate.Name = "BirthDate";
            BirthDate.Size = new Size(236, 34);
            BirthDate.TabIndex = 47;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(0, 71, 160);
            label3.Location = new Point(21, 79);
            label3.Name = "label3";
            label3.Size = new Size(146, 26);
            label3.TabIndex = 46;
            label3.Text = "Date Of Birth :";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TextBox_LastName
            // 
            TextBox_LastName.Anchor = AnchorStyles.None;
            TextBox_LastName.Location = new Point(535, 9);
            TextBox_LastName.Name = "TextBox_LastName";
            TextBox_LastName.Size = new Size(198, 34);
            TextBox_LastName.TabIndex = 45;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 71, 160);
            label2.Location = new Point(408, 12);
            label2.Name = "label2";
            label2.Size = new Size(123, 26);
            label2.TabIndex = 44;
            label2.Text = "Last Name :";
            // 
            // TextBox_FirstName
            // 
            TextBox_FirstName.Anchor = AnchorStyles.None;
            TextBox_FirstName.Location = new Point(173, 9);
            TextBox_FirstName.Name = "TextBox_FirstName";
            TextBox_FirstName.Size = new Size(198, 34);
            TextBox_FirstName.TabIndex = 43;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 71, 160);
            label1.Location = new Point(42, 12);
            label1.Name = "label1";
            label1.Size = new Size(125, 26);
            label1.TabIndex = 42;
            label1.Text = "First Name :";
            // 
            // Button_Search
            // 
            Button_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Button_Search.BackColor = Color.Goldenrod;
            Button_Search.FlatStyle = FlatStyle.Flat;
            Button_Search.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Button_Search.ForeColor = Color.White;
            Button_Search.Location = new Point(789, 92);
            Button_Search.Name = "Button_Search";
            Button_Search.Size = new Size(143, 44);
            Button_Search.TabIndex = 60;
            Button_Search.Text = "Search";
            Button_Search.UseVisualStyleBackColor = false;
            Button_Search.Click += Button_Search_Click;
            // 
            // TextBox_Search
            // 
            TextBox_Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            TextBox_Search.Location = new Point(573, 96);
            TextBox_Search.Name = "TextBox_Search";
            TextBox_Search.Size = new Size(198, 34);
            TextBox_Search.TabIndex = 60;
            // 
            // ManageStudentForm
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(TextBox_Search);
            Controls.Add(Button_Search);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(DataGridView_Student);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ManageStudentForm";
            Text = "ManageStudentForm";
            Load += ManageStudentForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PictureBox_Photo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Panel panel1;
        private Label label7;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Student;
        private Panel panel3;
        private Button Clear;
        private Button button_Delete;
        private Button button_Update;
        private TextBox TextBox_Phone;
        private Label label6;
        private Button button_Upload;
        private PictureBox PictureBox_Photo;
        private TextBox TextBox_Address;
        private Label label5;
        private RadioButton radioButton_Female;
        private RadioButton radioButton_Male;
        private Label label4;
        private DateTimePicker BirthDate;
        private Label label3;
        private TextBox TextBox_LastName;
        private Label label2;
        private TextBox TextBox_FirstName;
        private Label label1;
        private Button Button_Search;
        private TextBox TextBox_Search;
        private TextBox TextBox_Id;
        private Label label8;
    }
}
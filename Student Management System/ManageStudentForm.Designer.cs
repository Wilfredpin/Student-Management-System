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
            DataGridView_Student = new Guna.UI2.WinForms.Guna2DataGridView();
            TextBox_FirstName = new TextBox();
            label1 = new Label();
            Clear = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PictureBox_Photo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 71, 160);
            panel2.Location = new Point(0, 393);
            panel2.Name = "panel2";
            panel2.Size = new Size(934, 8);
            panel2.TabIndex = 40;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 71, 160);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 97);
            panel1.TabIndex = 39;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("DM Sans 14pt SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(343, 32);
            label7.Name = "label7";
            label7.Size = new Size(239, 37);
            label7.TabIndex = 0;
            label7.Text = "Manage Student";
            // 
            // button_Delete
            // 
            button_Delete.BackColor = Color.Red;
            button_Delete.FlatStyle = FlatStyle.Flat;
            button_Delete.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Delete.ForeColor = Color.White;
            button_Delete.Location = new Point(760, 638);
            button_Delete.Name = "button_Delete";
            button_Delete.Size = new Size(143, 44);
            button_Delete.TabIndex = 38;
            button_Delete.Text = "Delete";
            button_Delete.UseVisualStyleBackColor = false;
            button_Delete.Click += button_Delete_Click;
            // 
            // button_Update
            // 
            button_Update.BackColor = Color.OliveDrab;
            button_Update.FlatStyle = FlatStyle.Flat;
            button_Update.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Update.ForeColor = Color.White;
            button_Update.Location = new Point(613, 638);
            button_Update.Name = "button_Update";
            button_Update.Size = new Size(143, 44);
            button_Update.TabIndex = 37;
            button_Update.Text = "Update";
            button_Update.UseVisualStyleBackColor = false;
            button_Update.Click += button_Update_Click;
            // 
            // TextBox_Phone
            // 
            TextBox_Phone.Location = new Point(166, 575);
            TextBox_Phone.Name = "TextBox_Phone";
            TextBox_Phone.Size = new Size(212, 34);
            TextBox_Phone.TabIndex = 36;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(0, 71, 160);
            label6.Location = new Point(74, 578);
            label6.Name = "label6";
            label6.Size = new Size(82, 26);
            label6.TabIndex = 35;
            label6.Text = "Phone :";
            // 
            // button_Upload
            // 
            button_Upload.BackColor = Color.LightGray;
            button_Upload.FlatStyle = FlatStyle.Flat;
            button_Upload.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Upload.ForeColor = Color.FromArgb(0, 71, 160);
            button_Upload.Location = new Point(760, 536);
            button_Upload.Name = "button_Upload";
            button_Upload.Size = new Size(143, 44);
            button_Upload.TabIndex = 34;
            button_Upload.Text = "Upload";
            button_Upload.UseVisualStyleBackColor = false;
            // 
            // PictureBox_Photo
            // 
            PictureBox_Photo.BackColor = Color.Gainsboro;
            PictureBox_Photo.Location = new Point(760, 411);
            PictureBox_Photo.Name = "PictureBox_Photo";
            PictureBox_Photo.Size = new Size(143, 119);
            PictureBox_Photo.TabIndex = 33;
            PictureBox_Photo.TabStop = false;
            // 
            // TextBox_Address
            // 
            TextBox_Address.Location = new Point(166, 533);
            TextBox_Address.Name = "TextBox_Address";
            TextBox_Address.Size = new Size(560, 34);
            TextBox_Address.TabIndex = 32;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 71, 160);
            label5.Location = new Point(59, 536);
            label5.Name = "label5";
            label5.Size = new Size(101, 26);
            label5.TabIndex = 31;
            label5.Text = "Address :";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // radioButton_Female
            // 
            radioButton_Female.AutoSize = true;
            radioButton_Female.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Female.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Female.Location = new Point(610, 478);
            radioButton_Female.Name = "radioButton_Female";
            radioButton_Female.Size = new Size(103, 30);
            radioButton_Female.TabIndex = 30;
            radioButton_Female.TabStop = true;
            radioButton_Female.Text = "Female";
            radioButton_Female.UseVisualStyleBackColor = true;
            // 
            // radioButton_Male
            // 
            radioButton_Male.AutoSize = true;
            radioButton_Male.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            radioButton_Male.ForeColor = Color.FromArgb(0, 71, 160);
            radioButton_Male.Location = new Point(528, 478);
            radioButton_Male.Name = "radioButton_Male";
            radioButton_Male.Size = new Size(78, 30);
            radioButton_Male.TabIndex = 29;
            radioButton_Male.TabStop = true;
            radioButton_Male.Text = "Male";
            radioButton_Male.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 71, 160);
            label4.Location = new Point(427, 482);
            label4.Name = "label4";
            label4.Size = new Size(94, 26);
            label4.TabIndex = 28;
            label4.Text = "Gender :";
            // 
            // BirthDate
            // 
            BirthDate.Location = new Point(166, 478);
            BirthDate.Name = "BirthDate";
            BirthDate.Size = new Size(236, 34);
            BirthDate.TabIndex = 27;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(0, 71, 160);
            label3.Location = new Point(14, 484);
            label3.Name = "label3";
            label3.Size = new Size(146, 26);
            label3.TabIndex = 26;
            label3.Text = "Date Of Birth :";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TextBox_LastName
            // 
            TextBox_LastName.Location = new Point(528, 414);
            TextBox_LastName.Name = "TextBox_LastName";
            TextBox_LastName.Size = new Size(198, 34);
            TextBox_LastName.TabIndex = 25;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 71, 160);
            label2.Location = new Point(401, 417);
            label2.Name = "label2";
            label2.Size = new Size(123, 26);
            label2.TabIndex = 24;
            label2.Text = "Last Name :";
            // 
            // DataGridView_Student
            // 
            DataGridView_Student.AllowUserToAddRows = false;
            DataGridView_Student.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            DataGridView_Student.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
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
            DataGridView_Student.Location = new Point(12, 109);
            DataGridView_Student.Name = "DataGridView_Student";
            DataGridView_Student.RowHeadersVisible = false;
            DataGridView_Student.RowHeadersWidth = 51;
            DataGridView_Student.RowTemplate.Height = 80;
            DataGridView_Student.Size = new Size(902, 284);
            DataGridView_Student.TabIndex = 23;
            DataGridView_Student.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            DataGridView_Student.ThemeStyle.BackColor = Color.Gainsboro;
            DataGridView_Student.ThemeStyle.HeaderStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.HeaderStyle.Height = 24;
            DataGridView_Student.ThemeStyle.RowsStyle.Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DataGridView_Student.ThemeStyle.RowsStyle.Height = 80;
            // 
            // TextBox_FirstName
            // 
            TextBox_FirstName.Location = new Point(166, 414);
            TextBox_FirstName.Name = "TextBox_FirstName";
            TextBox_FirstName.Size = new Size(198, 34);
            TextBox_FirstName.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 71, 160);
            label1.Location = new Point(35, 417);
            label1.Name = "label1";
            label1.Size = new Size(125, 26);
            label1.TabIndex = 21;
            label1.Text = "First Name :";
            // 
            // Clear
            // 
            Clear.BackColor = Color.FromArgb(0, 71, 160);
            Clear.FlatStyle = FlatStyle.Flat;
            Clear.Font = new Font("DM Sans 14pt SemiBold", 11.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Clear.ForeColor = Color.White;
            Clear.Location = new Point(463, 639);
            Clear.Name = "Clear";
            Clear.Size = new Size(143, 44);
            Clear.TabIndex = 41;
            Clear.Text = "Clear";
            Clear.UseVisualStyleBackColor = false;
            Clear.Click += Clear_Click;
            // 
            // ManageStudentForm
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 693);
            Controls.Add(Clear);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button_Delete);
            Controls.Add(button_Update);
            Controls.Add(TextBox_Phone);
            Controls.Add(label6);
            Controls.Add(button_Upload);
            Controls.Add(PictureBox_Photo);
            Controls.Add(TextBox_Address);
            Controls.Add(label5);
            Controls.Add(radioButton_Female);
            Controls.Add(radioButton_Male);
            Controls.Add(label4);
            Controls.Add(BirthDate);
            Controls.Add(label3);
            Controls.Add(TextBox_LastName);
            Controls.Add(label2);
            Controls.Add(DataGridView_Student);
            Controls.Add(TextBox_FirstName);
            Controls.Add(label1);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ManageStudentForm";
            Text = "ManageStudentForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PictureBox_Photo).EndInit();
            ((System.ComponentModel.ISupportInitialize)DataGridView_Student).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Panel panel1;
        private Label label7;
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
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_Student;
        private TextBox TextBox_FirstName;
        private Label label1;
        private Button Clear;
    }
}
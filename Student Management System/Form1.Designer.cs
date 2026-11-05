namespace Student_Management_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel_slide = new Panel();
            button_Exit = new Button();
            panel_ScoreSubMenu = new Panel();
            button_ScorePrint = new Button();
            button_ManageScore = new Button();
            button_NewScore = new Button();
            button_Score = new Button();
            panel_CourseSubMenu = new Panel();
            Button_CoursePrint = new Button();
            button_ManageCourse = new Button();
            button_NewCourse = new Button();
            button_Course = new Button();
            panel_StudentSubMenu = new Panel();
            button_StudentPrint = new Button();
            button_Status = new Button();
            button_ManageStudent = new Button();
            button_Registration = new Button();
            Button_Student = new Button();
            panel1_Logo = new Panel();
            panel_slide.SuspendLayout();
            panel_ScoreSubMenu.SuspendLayout();
            panel_CourseSubMenu.SuspendLayout();
            panel_StudentSubMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panel_slide
            // 
            panel_slide.AutoScroll = true;
            panel_slide.BackColor = Color.FromArgb(0, 71, 160);
            panel_slide.Controls.Add(button_Exit);
            panel_slide.Controls.Add(panel_ScoreSubMenu);
            panel_slide.Controls.Add(button_Score);
            panel_slide.Controls.Add(panel_CourseSubMenu);
            panel_slide.Controls.Add(button_Course);
            panel_slide.Controls.Add(panel_StudentSubMenu);
            panel_slide.Controls.Add(Button_Student);
            panel_slide.Controls.Add(panel1_Logo);
            panel_slide.Dock = DockStyle.Left;
            panel_slide.Location = new Point(0, 0);
            panel_slide.Margin = new Padding(4);
            panel_slide.Name = "panel_slide";
            panel_slide.Size = new Size(220, 603);
            panel_slide.TabIndex = 0;
            // 
            // button_Exit
            // 
            button_Exit.Dock = DockStyle.Top;
            button_Exit.FlatAppearance.BorderSize = 0;
            button_Exit.FlatStyle = FlatStyle.Flat;
            button_Exit.ForeColor = Color.White;
            button_Exit.Location = new Point(0, 794);
            button_Exit.Margin = new Padding(4);
            button_Exit.Name = "button_Exit";
            button_Exit.Padding = new Padding(10);
            button_Exit.Size = new Size(199, 50);
            button_Exit.TabIndex = 6;
            button_Exit.Text = "Exit";
            button_Exit.TextAlign = ContentAlignment.MiddleLeft;
            button_Exit.UseVisualStyleBackColor = true;
            // 
            // panel_ScoreSubMenu
            // 
            panel_ScoreSubMenu.BackColor = Color.FromArgb(0, 71, 200);
            panel_ScoreSubMenu.Controls.Add(button_ScorePrint);
            panel_ScoreSubMenu.Controls.Add(button_ManageScore);
            panel_ScoreSubMenu.Controls.Add(button_NewScore);
            panel_ScoreSubMenu.Dock = DockStyle.Top;
            panel_ScoreSubMenu.Location = new Point(0, 634);
            panel_ScoreSubMenu.Name = "panel_ScoreSubMenu";
            panel_ScoreSubMenu.Size = new Size(199, 160);
            panel_ScoreSubMenu.TabIndex = 5;
            // 
            // button_ScorePrint
            // 
            button_ScorePrint.Dock = DockStyle.Top;
            button_ScorePrint.FlatAppearance.BorderSize = 0;
            button_ScorePrint.FlatStyle = FlatStyle.Flat;
            button_ScorePrint.ForeColor = Color.White;
            button_ScorePrint.Location = new Point(0, 100);
            button_ScorePrint.Name = "button_ScorePrint";
            button_ScorePrint.Padding = new Padding(25, 0, 0, 0);
            button_ScorePrint.Size = new Size(199, 50);
            button_ScorePrint.TabIndex = 4;
            button_ScorePrint.Text = "Print";
            button_ScorePrint.TextAlign = ContentAlignment.MiddleLeft;
            button_ScorePrint.UseVisualStyleBackColor = true;
            button_ScorePrint.Click += button_ScorePrint_Click;
            // 
            // button_ManageScore
            // 
            button_ManageScore.Dock = DockStyle.Top;
            button_ManageScore.FlatAppearance.BorderSize = 0;
            button_ManageScore.FlatStyle = FlatStyle.Flat;
            button_ManageScore.ForeColor = Color.White;
            button_ManageScore.Location = new Point(0, 50);
            button_ManageScore.Name = "button_ManageScore";
            button_ManageScore.Padding = new Padding(25, 0, 0, 0);
            button_ManageScore.Size = new Size(199, 50);
            button_ManageScore.TabIndex = 2;
            button_ManageScore.Text = "Manage Score";
            button_ManageScore.TextAlign = ContentAlignment.MiddleLeft;
            button_ManageScore.UseVisualStyleBackColor = true;
            button_ManageScore.Click += button_ManageScore_Click;
            // 
            // button_NewScore
            // 
            button_NewScore.Dock = DockStyle.Top;
            button_NewScore.FlatAppearance.BorderSize = 0;
            button_NewScore.FlatStyle = FlatStyle.Flat;
            button_NewScore.ForeColor = Color.White;
            button_NewScore.Location = new Point(0, 0);
            button_NewScore.Name = "button_NewScore";
            button_NewScore.Padding = new Padding(25, 0, 0, 0);
            button_NewScore.Size = new Size(199, 50);
            button_NewScore.TabIndex = 1;
            button_NewScore.Text = "New Score";
            button_NewScore.TextAlign = ContentAlignment.MiddleLeft;
            button_NewScore.UseVisualStyleBackColor = true;
            button_NewScore.Click += button_NewScore_Click;
            // 
            // button_Score
            // 
            button_Score.Dock = DockStyle.Top;
            button_Score.FlatAppearance.BorderSize = 0;
            button_Score.FlatStyle = FlatStyle.Flat;
            button_Score.ForeColor = Color.White;
            button_Score.Location = new Point(0, 584);
            button_Score.Margin = new Padding(4);
            button_Score.Name = "button_Score";
            button_Score.Padding = new Padding(10);
            button_Score.Size = new Size(199, 50);
            button_Score.TabIndex = 4;
            button_Score.Text = "Score";
            button_Score.TextAlign = ContentAlignment.MiddleLeft;
            button_Score.UseVisualStyleBackColor = true;
            button_Score.Click += button_Score_Click;
            // 
            // panel_CourseSubMenu
            // 
            panel_CourseSubMenu.BackColor = Color.FromArgb(0, 71, 200);
            panel_CourseSubMenu.Controls.Add(Button_CoursePrint);
            panel_CourseSubMenu.Controls.Add(button_ManageCourse);
            panel_CourseSubMenu.Controls.Add(button_NewCourse);
            panel_CourseSubMenu.Dock = DockStyle.Top;
            panel_CourseSubMenu.Location = new Point(0, 427);
            panel_CourseSubMenu.Name = "panel_CourseSubMenu";
            panel_CourseSubMenu.Size = new Size(199, 157);
            panel_CourseSubMenu.TabIndex = 3;
            // 
            // Button_CoursePrint
            // 
            Button_CoursePrint.Dock = DockStyle.Top;
            Button_CoursePrint.FlatAppearance.BorderSize = 0;
            Button_CoursePrint.FlatStyle = FlatStyle.Flat;
            Button_CoursePrint.ForeColor = Color.White;
            Button_CoursePrint.Location = new Point(0, 100);
            Button_CoursePrint.Name = "Button_CoursePrint";
            Button_CoursePrint.Padding = new Padding(25, 0, 0, 0);
            Button_CoursePrint.Size = new Size(199, 50);
            Button_CoursePrint.TabIndex = 4;
            Button_CoursePrint.Text = "Print";
            Button_CoursePrint.TextAlign = ContentAlignment.MiddleLeft;
            Button_CoursePrint.UseVisualStyleBackColor = true;
            Button_CoursePrint.Click += Button_CoursePrint_Click;
            // 
            // button_ManageCourse
            // 
            button_ManageCourse.Dock = DockStyle.Top;
            button_ManageCourse.FlatAppearance.BorderSize = 0;
            button_ManageCourse.FlatStyle = FlatStyle.Flat;
            button_ManageCourse.ForeColor = Color.White;
            button_ManageCourse.Location = new Point(0, 50);
            button_ManageCourse.Name = "button_ManageCourse";
            button_ManageCourse.Padding = new Padding(25, 0, 0, 0);
            button_ManageCourse.Size = new Size(199, 50);
            button_ManageCourse.TabIndex = 2;
            button_ManageCourse.Text = "Manage Course";
            button_ManageCourse.TextAlign = ContentAlignment.MiddleLeft;
            button_ManageCourse.UseVisualStyleBackColor = true;
            button_ManageCourse.Click += button_ManageCourse_Click;
            // 
            // button_NewCourse
            // 
            button_NewCourse.Dock = DockStyle.Top;
            button_NewCourse.FlatAppearance.BorderSize = 0;
            button_NewCourse.FlatStyle = FlatStyle.Flat;
            button_NewCourse.ForeColor = Color.White;
            button_NewCourse.Location = new Point(0, 0);
            button_NewCourse.Name = "button_NewCourse";
            button_NewCourse.Padding = new Padding(25, 0, 0, 0);
            button_NewCourse.Size = new Size(199, 50);
            button_NewCourse.TabIndex = 1;
            button_NewCourse.Text = "New Course";
            button_NewCourse.TextAlign = ContentAlignment.MiddleLeft;
            button_NewCourse.UseVisualStyleBackColor = true;
            button_NewCourse.Click += button_NewCourse_Click;
            // 
            // button_Course
            // 
            button_Course.Dock = DockStyle.Top;
            button_Course.FlatAppearance.BorderSize = 0;
            button_Course.FlatStyle = FlatStyle.Flat;
            button_Course.ForeColor = Color.White;
            button_Course.Location = new Point(0, 377);
            button_Course.Margin = new Padding(4);
            button_Course.Name = "button_Course";
            button_Course.Padding = new Padding(10);
            button_Course.Size = new Size(199, 50);
            button_Course.TabIndex = 2;
            button_Course.Text = "Course";
            button_Course.TextAlign = ContentAlignment.MiddleLeft;
            button_Course.UseVisualStyleBackColor = true;
            button_Course.Click += button_Course_Click;
            // 
            // panel_StudentSubMenu
            // 
            panel_StudentSubMenu.BackColor = Color.FromArgb(0, 71, 200);
            panel_StudentSubMenu.Controls.Add(button_StudentPrint);
            panel_StudentSubMenu.Controls.Add(button_Status);
            panel_StudentSubMenu.Controls.Add(button_ManageStudent);
            panel_StudentSubMenu.Controls.Add(button_Registration);
            panel_StudentSubMenu.Dock = DockStyle.Top;
            panel_StudentSubMenu.Location = new Point(0, 166);
            panel_StudentSubMenu.Name = "panel_StudentSubMenu";
            panel_StudentSubMenu.Size = new Size(199, 211);
            panel_StudentSubMenu.TabIndex = 1;
            // 
            // button_StudentPrint
            // 
            button_StudentPrint.Dock = DockStyle.Top;
            button_StudentPrint.FlatAppearance.BorderSize = 0;
            button_StudentPrint.FlatStyle = FlatStyle.Flat;
            button_StudentPrint.ForeColor = Color.White;
            button_StudentPrint.Location = new Point(0, 150);
            button_StudentPrint.Name = "button_StudentPrint";
            button_StudentPrint.Padding = new Padding(25, 0, 0, 0);
            button_StudentPrint.Size = new Size(199, 50);
            button_StudentPrint.TabIndex = 4;
            button_StudentPrint.Text = "Print";
            button_StudentPrint.TextAlign = ContentAlignment.MiddleLeft;
            button_StudentPrint.UseVisualStyleBackColor = true;
            button_StudentPrint.Click += button_StudentPrint_Click;
            // 
            // button_Status
            // 
            button_Status.Dock = DockStyle.Top;
            button_Status.FlatAppearance.BorderSize = 0;
            button_Status.FlatStyle = FlatStyle.Flat;
            button_Status.ForeColor = Color.White;
            button_Status.Location = new Point(0, 100);
            button_Status.Name = "button_Status";
            button_Status.Padding = new Padding(25, 0, 0, 0);
            button_Status.Size = new Size(199, 50);
            button_Status.TabIndex = 3;
            button_Status.Text = "Status";
            button_Status.TextAlign = ContentAlignment.MiddleLeft;
            button_Status.UseVisualStyleBackColor = true;
            button_Status.Click += button_Status_Click;
            // 
            // button_ManageStudent
            // 
            button_ManageStudent.Dock = DockStyle.Top;
            button_ManageStudent.FlatAppearance.BorderSize = 0;
            button_ManageStudent.FlatStyle = FlatStyle.Flat;
            button_ManageStudent.ForeColor = Color.White;
            button_ManageStudent.Location = new Point(0, 50);
            button_ManageStudent.Name = "button_ManageStudent";
            button_ManageStudent.Padding = new Padding(25, 0, 0, 0);
            button_ManageStudent.Size = new Size(199, 50);
            button_ManageStudent.TabIndex = 2;
            button_ManageStudent.Text = "Manage Student";
            button_ManageStudent.TextAlign = ContentAlignment.MiddleLeft;
            button_ManageStudent.UseVisualStyleBackColor = true;
            button_ManageStudent.Click += button_ManageStudent_Click;
            // 
            // button_Registration
            // 
            button_Registration.Dock = DockStyle.Top;
            button_Registration.FlatAppearance.BorderSize = 0;
            button_Registration.FlatStyle = FlatStyle.Flat;
            button_Registration.ForeColor = Color.White;
            button_Registration.Location = new Point(0, 0);
            button_Registration.Name = "button_Registration";
            button_Registration.Padding = new Padding(25, 0, 0, 0);
            button_Registration.Size = new Size(199, 50);
            button_Registration.TabIndex = 1;
            button_Registration.Text = "Registration";
            button_Registration.TextAlign = ContentAlignment.MiddleLeft;
            button_Registration.UseVisualStyleBackColor = true;
            button_Registration.Click += button_Registration_Click;
            // 
            // Button_Student
            // 
            Button_Student.Dock = DockStyle.Top;
            Button_Student.FlatAppearance.BorderSize = 0;
            Button_Student.FlatStyle = FlatStyle.Flat;
            Button_Student.ForeColor = Color.White;
            Button_Student.Location = new Point(0, 116);
            Button_Student.Margin = new Padding(4);
            Button_Student.Name = "Button_Student";
            Button_Student.Padding = new Padding(10);
            Button_Student.Size = new Size(199, 50);
            Button_Student.TabIndex = 1;
            Button_Student.Text = "Student";
            Button_Student.TextAlign = ContentAlignment.MiddleLeft;
            Button_Student.UseVisualStyleBackColor = true;
            Button_Student.Click += Button_Student_Click;
            // 
            // panel1_Logo
            // 
            panel1_Logo.Dock = DockStyle.Top;
            panel1_Logo.Location = new Point(0, 0);
            panel1_Logo.Margin = new Padding(4);
            panel1_Logo.Name = "panel1_Logo";
            panel1_Logo.Size = new Size(199, 116);
            panel1_Logo.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1132, 603);
            Controls.Add(panel_slide);
            Font = new Font("DM Sans 14pt", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MinimumSize = new Size(1150, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel_slide.ResumeLayout(false);
            panel_ScoreSubMenu.ResumeLayout(false);
            panel_CourseSubMenu.ResumeLayout(false);
            panel_StudentSubMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_slide;
        private Button Button_Student;
        private Panel panel1_Logo;
        private Panel panel_StudentSubMenu;
        private Button button_StudentPrint;
        private Button button_Status;
        private Button button_ManageStudent;
        private Button button_Registration;
        private Panel panel_ScoreSubMenu;
        private Button button_ScorePrint;
        private Button button_ManageScore;
        private Button button_NewScore;
        private Button button_Score;
        private Panel panel_CourseSubMenu;
        private Button Button_CoursePrint;
        private Button button_ManageCourse;
        private Button button_NewCourse;
        private Button button_Course;
        private Button button_Exit;
    }
}

namespace Student_Management_System
{
    public partial class MainForm : Form
    {
        StudentClass student = new StudentClass();
        public MainForm()
        {
            InitializeComponent();
            CustomizeDesign();
            StudentCount();

        }

        private void CustomizeDesign()
        {
            panel_StudentSubMenu.Visible = false;
            panel_CourseSubMenu.Visible = false;
            panel_ScoreSubMenu.Visible = false;
        }

        private void HideSubMenu()
        {
            if (panel_StudentSubMenu.Visible == true)
            {
                panel_StudentSubMenu.Visible = false;
            }

            if (panel_CourseSubMenu.Visible == true)
            {
                panel_CourseSubMenu.Visible = false;
            }
            if (panel_ScoreSubMenu.Visible == true)
            {
                panel_ScoreSubMenu.Visible = false;
            }
        }

        private void ShowSubMenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                HideSubMenu();
                submenu.Visible = true;
            }
            else
            {
                submenu.Visible = false;
            }
        }

        private void Button_Student_Click(object sender, EventArgs e)
        {
            ShowSubMenu(panel_StudentSubMenu);
        }
        #region StudentSubMenu
        private void button_Registration_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Register());
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ManageStudent_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ManageStudentForm());
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_Status_Click(object sender, EventArgs e)
        {
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_StudentPrint_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PrintStudent());
            //..
            //..Your code
            //..
            HideSubMenu();
        }


        #endregion
        private void button_Course_Click(object sender, EventArgs e)
        {
            ShowSubMenu(panel_CourseSubMenu);
        }
        #region CourseSubMenu
        private void button_NewCourse_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CourseForm());
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ManageCourse_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ManageCourseForm());
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void Button_CoursePrint_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PrintCourse());
            //..
            //..Your code
            //..
            HideSubMenu();
        }
        #endregion
        private void button_Score_Click(object sender, EventArgs e)
        {
            ShowSubMenu(panel_ScoreSubMenu);
        }
        #region ScoreSubMenu
        private void button_NewScore_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ScoreForm());
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ManageScore_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ManageScore());
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ScorePrint_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PrintScoreForm());
            //..
            //..Your code
            //..
            HideSubMenu();
        }
        #endregion

        private void MainForm_Load(object sender, EventArgs e)
        {
         
        }

        // create a function to display student count
        private void StudentCount()
        {
            // Display the values
            label_TotalStudent.Text = "Total Students : " + student.TotalStudent();
            label_MaleStudent.Text = "Male : " + student.MaleStudent();
            label_FemaleStudent.Text = "Female : " + student.FemaleStudent();
        }

        //To show register form in mainform
        private Form activeForm = null;
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel_Main.Controls.Add(childForm);
            panel_Main.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void button_Dashboard_Click(object sender, EventArgs e)
        {
            if(activeForm !=null)
            {
                activeForm.Close();
            }
            panel_Main.Controls.Add(panel_Cover);
            StudentCount();
        }
    }
}

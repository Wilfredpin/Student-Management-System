namespace Student_Management_System
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            CustomizeDesign();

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
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ManageStudent_Click(object sender, EventArgs e)
        {
            //..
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
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ManageCourse_Click(object sender, EventArgs e)
        {
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void Button_CoursePrint_Click(object sender, EventArgs e)
        {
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
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ManageScore_Click(object sender, EventArgs e)
        {
            //..
            //..Your code
            //..
            HideSubMenu();
        }

        private void button_ScorePrint_Click(object sender, EventArgs e)
        {
            //..
            //..Your code
            //..
            HideSubMenu();
        }
        #endregion

    }
}

using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CollageManagementApplication
{
    public partial class AddCourseForm : Form
    {
        public AddCourseForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {



        }

        private void AddCourseForm_Load(object sender, EventArgs e)
        {
            LoadForm();
            HideDepartment();
        }

        private void LoadForm()
        {
            Stuff Staff = new Stuff();
            txtAddCourseId.Text = Staff.GetMaxCourseID();

            DataTable st = Staff.GetDepartmemt();
            cmbDepartment.DataSource = st;
            cmbDepartment.DisplayMember = "DepartmentName";
            cmbDepartment.ValueMember = "DepartmentId";
            cmbDepartment.SelectedIndex = -1;
            cmbDepartment.Text = "Select Department";

            DataTable dt = Staff.GetCourse(null);
            cmbAddSubjectCourse.DataSource = dt;
            cmbAddSubjectCourse.DisplayMember = "CourseName";
            cmbAddSubjectCourse.ValueMember = "CourseId";
            cmbAddSubjectCourse.SelectedIndex = -1;
            cmbAddSubjectCourse.Text = "Select Course";

            DataTable dtStaff = Staff.GetStaff();
            cmbAddSubjectStaff.DataSource = dtStaff;
            cmbAddSubjectStaff.DisplayMember = "StaffName";
            cmbAddSubjectStaff.ValueMember = "StaffId";
            cmbAddSubjectStaff.SelectedIndex = -1;
            cmbAddSubjectStaff.Text = "Select Stuff to Be Assigned";
        }
        public string AddCourses()
        {
            Stuff staff = new Stuff();
            staff.CourseName = txtCourseName.Text;
            staff.CourseDuration = txtCourseDuration.Text;
            String a = staff.AddCourse(cmbDepartment.SelectedValue.ToString());
            return a;
        }

        private void btnSaveCourse_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to add this course?",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                if (AddCourses() != null)
                {
                    MessageBox.Show("Course added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Course Add Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                cmbDepartment.SelectedIndex = -1;
                cmbDepartment.Text = "Select Department";
                txtCourseName.Text = "";
                txtCourseDuration.Text = "";
            }
            else
            {
                MessageBox.Show("Course add operation cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        //Coded By Partha P Jana
        public void AddSubject()
        {
            Subject subject = new Subject();
            subject.SubjectName = txtSubjectName.Text;
            subject.CourseId = cmbAddSubjectCourse.SelectedValue.ToString();
            subject.SubjectStaffID = cmbAddSubjectStaff.SelectedValue.ToString();
            string message = subject.AddSubject();
            MessageBox.Show(message);
        }
        private void btnAddSubject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSubjectName.Text.Trim()))
            {
                MessageBox.Show("Please Enter Subject Name");
            }
            else
            {
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to add this subject?",
                    "Confirm Add",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    AddSubject();

                    txtSubjectName.Text = "";
                    cmbAddSubjectCourse.SelectedIndex = -1;
                    cmbAddSubjectStaff.SelectedIndex = -1;
                    cmbAddSubjectCourse.Text = "Select Course";
                    cmbAddSubjectStaff.Text = "Select Staff to Be Assigned";

                    MessageBox.Show("Subject added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Add subject operation cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }


        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainDashboard dashboard = (MainDashboard)this.ParentForm;

            if (dashboard != null)
            {
                dashboard.Loadfrom(new CourseManagement());
            }
        }

        private void AddDepartment()
        {
            Department dap = new Department();
            string deptName = txtDepartment.Text.Trim();

            if (string.IsNullOrEmpty(deptName))
            {
                MessageBox.Show("Please enter a department name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string message = dap.AddDepartment(deptName);

            if (message != null)
            {
                MessageBox.Show(message, "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDepartment.Clear();
                LoadForm();
                HideDepartment();
            }
            else
                MessageBox.Show("An error occurred while adding department.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnSaveDepartment_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to add this department?",
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                AddDepartment();
                MessageBox.Show("Department added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Add department operation cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private void HideDepartment()
        {
            pnlAddDepartment.Hide();
            lblAddDepartment.Hide();
            lblDepartmentName.Hide();
            txtDepartment.Hide();
            btnSaveDepartment.Hide();
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            pnlAddDepartment.Show();
            lblAddDepartment.Show();
            lblDepartmentName.Show();
            txtDepartment.Show();
            btnSaveDepartment.Show();
        }
    }
}

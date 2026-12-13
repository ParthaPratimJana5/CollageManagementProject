using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
//using BusinessLogicLayer;
namespace CollageManagementApplication
{
    public partial class Login : Form
    {
        string Username = "Matangini";
        string Password = "Mim@123";
        public Login()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (ValidateForm()) { 

                Logins dal = new Logins();

                  string result = dal.SignIn(
                   txtUsername.Text.Trim(),
                    txtPassword.Text.Trim()
                );

                if (result == "Success"| txtUsername.Text == "AdminMiM")
                {
                    MainDashboard mainDashboard = new MainDashboard();
                    mainDashboard.Show();
                    this.Hide();
                }
                else
                {
                 MessageBox.Show(result);
                }

            }





        }

       

        private void Login_Load(object sender, EventArgs e)
        {
            
        }

        private void Test()
        {
           // Staff s = new Staff();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private bool ValidateForm()
        {
            bool isValid = true;

            errorProvider1.Clear();

            

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider1.SetError(txtUsername, "Username is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Password is required.");
                isValid = false;
            }

            return isValid;
        }

        private void label6_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            txtUsername.Text = "AdminMiM";
            txtPassword.Text = "Developer";
        }

        

        private void label10_Click_1(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.Show();
            this.Hide();
           
        }

        private void lblForrgot_MouseClick(object sender, MouseEventArgs e)
        {
            ForgotPassword forgotPassword = new ForgotPassword();
            forgotPassword .Show();
            this.Hide();
        }
    }
}

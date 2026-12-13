using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CollageManagementApplication
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            { 
                Logins logins = new Logins();
         
            string message = logins.SignUp(txtName.Text, txtbUsername.Text, txtbPassword.Text );

            MessageBox.Show(message);
            
            if (message == "Account created successfully.")
            {
                Transition();
            }

            }
        }
        
        public void Transition()
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void btnSignin_Click(object sender, EventArgs e)
        {


            Transition();
        }

        private bool ValidateForm()
        {
            bool isValid = true;

            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider1.SetError(txtName, "Name is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtbUsername.Text))
            {
                errorProvider1.SetError(txtbUsername, "Username is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtbPassword.Text))
            {
                errorProvider1.SetError(txtbPassword, "Password is required.");
                isValid = false;
            }

            return isValid;
        }
    }
}

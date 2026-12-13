using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CollageManagementApplication
{
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

       

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
            if (txtCreditentials.Text == "MIMAdmin")
            {
                DataEntry();
            }

        }

        private void DataEntry()
        {
        errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                errorProvider1.SetError(txtUserName, "Enter Username");
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                errorProvider1.SetError(txtNewPassword, "Enter New Password");
                txtNewPassword.Focus();
                return;
            }

Logins login = new Logins();

login.UserName = txtUserName.Text.Trim();
login.Password = txtNewPassword.Text.Trim();

string message = login.ResetPassword();

MessageBox.Show(
    message,
    "Password Reset",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);

txtUserName.Clear();
txtNewPassword.Clear();

txtUserName.Focus();

Transition();}
        public void Transition()
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void label3_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            txtCreditentials.Text = "MIMAdmin";
        }

        private void lblSignUp_Click(object sender, EventArgs e)
        {
            Transition();
        }
    }
}

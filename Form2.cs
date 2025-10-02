using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ONT_PROJECT_Windows_Application
{
    public partial class Form2: Form
    {
        private Form1 loginForm;
        public Form2(Form1 callerForm)
        {
            InitializeComponent();
            loginForm = callerForm;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirm = txtConPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirm))
            {
                lblMessage.Text = "Please enter both password fields.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (password == confirm && password != "")
            {
                lblMessage.Text = "Passwords match! ✅";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                // Open Form3
                loginForm.SetRegisteredCredentials(username, password);
                loginForm.Show();
                this.Hide();

            }
            else
            {
                lblMessage.Text = "Passwords do NOT match ❌";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

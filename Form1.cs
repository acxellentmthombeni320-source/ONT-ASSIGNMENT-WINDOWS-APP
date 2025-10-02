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
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string registeredUsername = "";
        private string registeredPassword = "";
        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == registeredUsername && password == registeredPassword)
            {
                Form3 f3 = new Form3(username, this);

                f3.Show();
                this.Hide();
            }
            else
            {
                lblMessage.Text = "Invalid username or password ❌";
                lblMessage.ForeColor = Color.Red;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Form2 button1 = new Form2(this);

            button1.Show();
            this.Hide();
        }
        public void SetRegisteredCredentials(string username, string password)
        {
            registeredUsername = username;
            registeredPassword = password;
        }
    }
}

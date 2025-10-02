using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ONT_PROJECT_Windows_Application
{
    public partial class Form3: Form
    {
        private Form previousForm;
        public Form3(string username, Form callerForm)
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome" +"  "+  username + "!";
            previousForm = callerForm;
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            
            
                previousForm.Show();
                this.Hide();
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}

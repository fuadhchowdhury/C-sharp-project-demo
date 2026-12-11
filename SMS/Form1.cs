using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace SMS
{
    public partial class Form1 : Form
    {
        private string uname = "fuad", pass = "1234";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        { 
            if (chkShowPass.Checked)
            {
                txtPass.PasswordChar = '\0'; 
            }
            else
            {
                txtPass.PasswordChar = '*';  
            }
        }

       

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //validation
            lblUnameError.Text = lblPassError.Text = "";
            if (txtUname.Text == "" && txtPass.Text == "")
            {
                lblUnameError.Text = "Please enter username!";
                lblPassError.Text = "Please enter password!";
            }
            else if (txtUname.Text == "")
            {
                lblUnameError.Text = "Please enter username!";
            }
            else if (txtPass.Text == "")
            {
                lblPassError.Text = "Please enter password!";
            }
            else
            {     //verfication
                if (txtUname.Text == uname && txtPass.Text == pass)
                {
                    MessageBox.Show("Successfully logged in!");
                    Home h = new Home(uname);
                    h.Show();
                    this.Hide();
                }
                else
                    MessageBox.Show("Invalid username and password!");
            }
        }
    }
}

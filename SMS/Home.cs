using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS
{
    public partial class Home : Form
    {
        private string currentUser;
        public Home(string uname)
        {
            InitializeComponent();
            currentUser = uname;

        }

        private void Home_Load(object sender, EventArgs e)
        {

        }
    }
}

using InheritanceAct;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InheritanceAct
{
    public partial class Form1 : Form
    {
        Administrator admin =
    new Administrator("Jasper", "Admin1", "Hakdog12345");
        public Form1()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            bool result = admin.verifyLogin(
         textBox2.Text.Trim(),
         textBox3.Text.Trim());

            if (result)
            {
                MessageBox.Show("Login Succesfull!");
            }
            else
            {
                 MessageBox.Show("Login Failed!");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
          if (textBox4.Text.Trim()== "")
            {
                MessageBox.Show("Invalid.");
                return;

            }
            admin.updatePassword(textBox4.Text);

            MessageBox.Show("Password Updated");
        }
     
       

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Invalid.");
                return;
            }

            admin.updateAdminName(textBox1.Text);

            MessageBox.Show("Admin Name Updated");
        }
    }
}

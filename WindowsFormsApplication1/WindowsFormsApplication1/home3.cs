using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class home3 : Form
    {
        public home3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           // this.Hide();
            AddNewueser us = new AddNewueser();
            us.ShowDialog();
           // us = null;
           // this.Show();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CHANGEPWD C = new CHANGEPWD();
            C.ShowDialog();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            USERVIEW v = new USERVIEW();
            v.ShowDialog();
            this.Close();
        }

        private void home3_Load(object sender, EventArgs e)
        {

        }
    }
}

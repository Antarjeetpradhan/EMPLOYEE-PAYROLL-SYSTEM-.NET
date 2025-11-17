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
    public partial class HOME2 : Form
    {
        public HOME2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EMP_DETAILS D = new EMP_DETAILS();
            D.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            viewEmp D = new viewEmp();
            D.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            deleteFrom d = new deleteFrom();
            d.ShowDialog();
        }
    }
}

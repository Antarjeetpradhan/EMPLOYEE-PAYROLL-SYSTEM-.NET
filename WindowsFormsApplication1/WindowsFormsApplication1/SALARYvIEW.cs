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
    public partial class SALARYvIEW : Form
    {
        public SALARYvIEW()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VIEWSALARY V = new VIEWSALARY();
            V.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SalaryPart1 SA = new SalaryPart1();
            SA.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
           print SP = new print();
            SP.ShowDialog();
        }
    }
}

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
    public partial class USERHOME : Form
    {
        public USERHOME()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            HOME2 H2 = new HOME2();
            H2.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ATTEND2 AP = new ATTEND2();
            AP.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            SALARYvIEW sf = new SALARYvIEW();
            sf.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            REPORTEMP rp = new REPORTEMP();
            rp.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            EMP_PROFILE P = new EMP_PROFILE();
            P.ShowDialog();
        }
    }
}

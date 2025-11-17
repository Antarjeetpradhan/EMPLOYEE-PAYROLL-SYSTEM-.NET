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
    public partial class ATTEND2 : Form
    {
        public ATTEND2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AttenEmp AT = new AttenEmp();
            AT.ShowDialog();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            viewAttendance p = new viewAttendance();
            p.ShowDialog();
            
        }

        private void ATTEND2_Load(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void eMPLOYEEDETAILSToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void aDDNEWEMPLOYEEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMP_DETAILS ep = new EMP_DETAILS();
            ep.ShowDialog();
        }

        private void aDDNEWUSERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewueser us = new AddNewueser();
            us.ShowDialog();
        }

        private void sEARCHEMPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //searchFrm SE = new searchFrm();
            //SE.ShowDialog();
        }

        private void iMPORTToolStripMenuItem_Click(object sender, EventArgs e)

        {
            //AttenEmp a1 = new AttenEmp();
            //a1.ShowDialog();
                
        }

        private void pROFILEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EMP_PROFILE SE = new EMP_PROFILE();
            SE.ShowDialog();
        }

        private void dAILYATTENDENCEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AttenEmp a1 = new AttenEmp();
            a1.ShowDialog();
        }

        private void uPLOADATTENDANCEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalaryPart1 sf = new SalaryPart1();
            sf.ShowDialog();
        }

        private void HomePage_Load(object sender, EventArgs e)
        {

        }

        private void salarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void sENDMSGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SEND_MEG MSG = new SEND_MEG();
            MSG.ShowDialog();
        }

        private void pREPARESALARYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalaryFrm SW = new SalaryFrm();
            SW.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            HOME2 H2 = new HOME2();
            H2.ShowDialog();
        }
      
        

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            home3 H = new home3();
            H.ShowDialog();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ATTEND2 AP = new ATTEND2();
            AP.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SALARYvIEW S = new SALARYvIEW();
            S.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            EMP_PROFILE P = new EMP_PROFILE();
            P.ShowDialog();
        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            home3 H = new home3();
            H.ShowDialog();
        }

        private void button6_Click_2(object sender, EventArgs e)
        {
            HOME2 H2 = new HOME2();
            H2.ShowDialog();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            ATTEND2 AP = new ATTEND2();
            AP.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            SALARYvIEW sf = new SALARYvIEW();
            sf.ShowDialog();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            EMP_PROFILE P = new EMP_PROFILE();
            P.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            REPORTEMP rp = new REPORTEMP();
            rp.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
           
          
        }
    }
}

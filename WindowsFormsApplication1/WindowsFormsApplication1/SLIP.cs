using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Data.Sql;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
namespace WindowsFormsApplication1
{
    public partial class SLIP : Form
    {
        SqlConnection con = new SqlConnection();
        public SLIP()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
           // e.Graphics.DrawImage(bitmap, 0, 0);
        }

        private void SLIP_Load(object sender, EventArgs e)
        {
           

        }

        private void printPreviewControl1_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Please Enter EmpCode !");
                    return;

                }
                con.Open();
                SqlCommand comand = new SqlCommand("select * from  INFO_SALARY  WHERE EMPCODE='" + textBox1.Text + "'",  con);
                SqlDataReader rd = comand.ExecuteReader();
                while (rd.Read())
                {
                    //MessageBox.Show(rd.GetValue(28).ToString());
                   empname .Text = rd.GetValue(1).ToString();
                    // designation.Text = rd.GetValue(1).ToString();
                    month1.Text = rd.GetValue(1).ToString();
                    month1.Text = rd.GetValue(4).ToString();
                    year1.Text = rd.GetValue(5).ToString();
                    salary.Text = rd.GetValue(2).ToString();
                    MD.Text = rd.GetValue(6).ToString();
                    HRL.Text = rd.GetValue(3).ToString();
                    AT.Text = rd.GetValue(12).ToString();
                    OT.Text = rd.GetValue(11).ToString();
                    ESI.Text = rd.GetValue(8).ToString();
                    PF.Text = rd.GetValue(7).ToString();






                }
                con.Close();

            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
                return;
            }

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void label31_Click_1(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
      //  Bitmap bitmap;
        private void button3_Click(object sender, EventArgs e)
        {
            //Panel panel = new Panel();
            //this.Controls.Add(panel);


            //Graphics graphics = panel.CreateGraphics();
            //Size size = this.ClientSize;
            //bitmap = new Bitmap(size.Width, size.Height, graphics);
            //graphics = Graphics.FromImage(bitmap);
            //Point point = PointToScreen(panel.Location);
            //graphics.CopyFromScreen(point.X, point.Y, 0, 0, size);
            //printPreviewDialog1.Document = printDocument1;
            //printPreviewDialog1.ShowDialog();
        }

        private void printPreviewControl2_Click(object sender, EventArgs e)
        {

        }
      
        private void printPreviewControl2_Click_1(object sender, EventArgs e)
        {
          
        }

        private void printPreviewControl2_Click_2(object sender, EventArgs e)
        {

        }

        private void printDocument2_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float X = 80;
            float Y = 30;
            float X1 = 1000;
            float Y1 = 200;
            string ENAME;
            ENAME = "ABCD";
            Font ff = new Font("ARIAL", 20);
            Font ff1 = new Font("century", 50);
            Font ff2 = new Font("arial black", 20);
            SolidBrush P1 = new SolidBrush(Color.Blue);
            SolidBrush P2 = new SolidBrush(Color.Brown);
            SolidBrush P3 = new SolidBrush(Color.Black);
            Pen PP = new Pen(Color.Black);
            Pen PP3 = new Pen(Color.Black);
            e.Graphics.DrawString("SRINATH UNVERSITY", ff1, P2, X - 60, Y);
            e.Graphics.DrawString("SALARY SLIP", ff, P1, X + 200, Y + 100);
            e.Graphics.DrawLine(PP, X - 80, Y + 170, X1, Y1);
            e.Graphics.DrawString("EMPLOYEE NAME", ff2, P3, X - 70, Y + 250);
            e.Graphics.DrawString(ENAME, ff2, P3, X + 250, Y + 250);
            e.Graphics.DrawString("EMPLOYEE_CODE", ff2, P3, X - 70, Y + 300);
            e.Graphics.DrawString("DEPARTMENT", ff2, P3, X - 70, Y + 350);
            e.Graphics.DrawString("DESIGNATION", ff2, P3, X - 70, Y + 400);
            e.Graphics.DrawString("BANK NAME", ff2, P3, X - 70, Y + 450);
            e.Graphics.DrawString("A/C NO.", ff2, P3, X - 70, Y + 500);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }
    }
    }


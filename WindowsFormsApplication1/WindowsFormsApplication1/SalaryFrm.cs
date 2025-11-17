using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class SalaryFrm : Form
    {
        SqlConnection con = new SqlConnection();
        public SalaryFrm()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
            
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void SalaryFrm_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox2.Text == "")
                {
                    MessageBox.Show("Please Enter EmpCode !");
                    return;

                }
                con.Open();
                SqlCommand comand = new SqlCommand("select  EMP_DETAILS.EMPNAME , INFO_SALARY.TOTAL_EMP_SALARY FROM EMP_DETAILS INNER JOIN INFO_SALARY ON EMP_DETAILS.EMP_CODE='" + textBox2.Text + "'", con);
                SqlDataReader rd = comand.ExecuteReader();
                while (rd.Read())
                {
                    //MessageBox.Show(rd.GetValue(28).ToString());
                    //textBox1.Text = rd.GetValue(22).ToString();
                    textBox7.Text = rd.GetValue(0).ToString();
                    //textBox5.Text = rd.GetValue(30).ToString();
                    //textBox6.Text = rd.GetValue(4).ToString();
                    //textBox22.Text = rd.GetValue(14).ToString();
                    //textBox25.Text = rd.GetValue(13).ToString();
                    //textBox3.Text = rd.GetValue(31).ToString();
                    //textBox4.Text = rd.GetValue(8).ToString();
                    //textBox28.Text = rd.GetValue(29).ToString();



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

        private void label34_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

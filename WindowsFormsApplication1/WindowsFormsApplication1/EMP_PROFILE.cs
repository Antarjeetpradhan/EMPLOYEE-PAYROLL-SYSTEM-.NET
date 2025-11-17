using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
    public partial class EMP_PROFILE : Form
    {
        SqlConnection con = new SqlConnection();
        public EMP_PROFILE()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            HomePage P1 = new HomePage();
            P1.ShowDialog();
            this.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if(textBox1.Text=="")
                {
                    MessageBox.Show("Please Enter EmpCode !");
                    return;

                }
                con.Open();
                SqlCommand comand = new SqlCommand("select * from EMP_DETAILS WHERE EMP_CODE='" + textBox1.Text + "'", con);
                SqlDataReader rd = comand.ExecuteReader();
                while (rd.Read())
                {
                    //MessageBox.Show(rd.GetValue(28).ToString());
                    textBox3.Text = rd.GetValue(0).ToString();
                    textBox4.Text = rd.GetValue(1).ToString();
                    textBox5.Text = rd.GetValue(24).ToString();
                    textBox6.Text = rd.GetValue(30).ToString();
                    textBox7.Text = rd.GetValue(31).ToString();
                    pictureBox1.Load(rd.GetValue(28).ToString());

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
    }
}

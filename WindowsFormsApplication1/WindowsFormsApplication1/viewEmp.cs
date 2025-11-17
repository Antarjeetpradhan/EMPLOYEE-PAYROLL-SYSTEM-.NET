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
    public partial class viewEmp : Form
    {
        SqlConnection con = new SqlConnection();
        private object textBox2;

        //private readonly object con;

        public viewEmp()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }
        //void BindData()
        //{
        //    SqlCommand comand = new SqlCommand("select * from  EMP_DETAILS WHERE EMP_CODE='" + textBox1.Text + "'", con);
        //    SqlDataAdapter sd = new SqlDataAdapter(comand);
        //    DataTable dt = new DataTable();
        //    sd.Fill(dt);
        //    dataGridView1.DataSource = dt;
        //}
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand comand = new SqlCommand("select * from  EMP_DETAILS WHERE EMP_CODE='" + textBox1.Text + "'", con);
                SqlDataAdapter sd = new SqlDataAdapter(comand);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;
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


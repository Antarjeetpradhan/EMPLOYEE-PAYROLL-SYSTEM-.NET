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
    public partial class deleteFrom : Form
    {
        //private SqlConnection con;
        SqlConnection con = new SqlConnection();

        public deleteFrom()
        {
            
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }
        void BindData()
        {
            SqlCommand comand = new SqlCommand("select * from  EMP_DETAILS where EMP_CODE ='" + int.Parse(textBox1.Text) + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comand);
            //sd.SelectCommand = comand;
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter EmpCode.");
                return;
            }
            if (MessageBox.Show("Are you sure to delete data ?.", "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                con.Open();
                SqlCommand CMD = new SqlCommand("delete EMP_DETAILS where EMP_CODE ='" + int.Parse(textBox1.Text) + "'", con);
                CMD.ExecuteNonQuery();
                con.Close();
                BindData();
            }

            else
            {
                MessageBox.Show("Data not deleted");

            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            BindData();


        }
    }
    }
    

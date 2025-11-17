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

namespace WindowsFormsApplication1
{
    public partial class AddNewueser : Form
    {
        public AddNewueser()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text=="")
            {
                MessageBox.Show("Enter Valid user name");
                return;
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Enter Valid Password");
                return;
            }
            if (comboBox1.Text == "")
            {
                MessageBox.Show("SELECT USER TYPE");
                return;
            }
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            con.Open();
            string name = textBox1.Text;
            string password = textBox2.Text;
            SqlCommand CMD = new SqlCommand();
            CMD.Connection = con;
            CMD.CommandText = "insert into LoginTable(name,password,TYPE)values('"+name+ "','" +password+ "','" + comboBox1 + "')";
            CMD.ExecuteNonQuery();
            
            
                MessageBox.Show("Successfully Stored ! ");
                textBox1.Clear();
                textBox2.Clear();
                return;

                    }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AddNewueser_Load(object sender, EventArgs e)
        {
           
        }
    }  
    }


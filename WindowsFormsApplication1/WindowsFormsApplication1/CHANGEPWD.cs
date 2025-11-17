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
    public partial class CHANGEPWD : Form
    {
        SqlConnection con = new SqlConnection();

        public CHANGEPWD()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter Username");
                textBox1.Focus();
                return;
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Enter Current Password");
                textBox2.Focus();
                return;
            }
            if (textBox3.Text == "")
            {
                MessageBox.Show("Enter New Password");
                textBox3.Focus();
                return;
            }
            if (textBox4.Text == "")
            {
                MessageBox.Show("Confirm new password");
                textBox4.Focus();
                return;
            }
            if (textBox3.Text != textBox4.Text)
            {
                MessageBox.Show("Check new password");
                textBox3.Clear();
                textBox4.Clear();
                textBox3.Focus();
                return;
            }
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "update LoginTable set password='" + textBox3.Text + "' where name='" + textBox1.Text + "' and password='" + textBox2.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Password Changed");
        }

        private void CHANGEPWD_Load(object sender, EventArgs e)
        {

        }
    }
}


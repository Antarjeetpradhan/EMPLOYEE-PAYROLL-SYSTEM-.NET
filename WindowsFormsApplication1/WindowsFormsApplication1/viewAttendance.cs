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
    public partial class viewAttendance : Form
    {
        SqlConnection con = new SqlConnection();
        public viewAttendance()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter YEAR");
                return;
            }
            if (comboBox1.Text == "") 
            {
                MessageBox.Show("Enter MONTH");
                return;
            }
            try
            {
                SqlCommand comand = new SqlCommand("select * from ATTENDANCE where MONTH = '"+comboBox1.Text+"' and year = '"+textBox1.Text+"'", con);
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

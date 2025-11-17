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
    public partial class user_login : Form
    {
        SqlConnection con = new SqlConnection();
        public user_login()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 obj = new Form1();
            obj.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show(" please! Enter username ");
                return;
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show(" please! Enter valid password ");
                return;
            }
            //// if (comboBox1.Text == "")
            //{
            //    MessageBox.Show(" please! SELECT USER TYPE ");
            //    return;
            //}
           
            con.Open();
            string name = textBox1.Text;
            string password = textBox2.Text;
            SqlCommand cmd = new SqlCommand();
            cmd.Connection  = con;
            cmd.CommandText="select * from userlogin where userName='" + textBox2.Text + "'and password='" + textBox1.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            // string cmb = comboBox1.SelectedItem.ToString();
            if (dt.Rows.Count > 0)
            {
                //for (i = 0; i < dt.Rows.Count; i++)
                //{
                //    if (dt.Rows[i]["type"].ToString() == this.cmd)
                //    {
                //        MessageBox.Show("Login sucess Welcome to Homepage");
                //        this.Hide();
                //        if (comboBox1.SelectedIndex == 0)
                //        {

                this.Hide();
                USERHOME h = new USERHOME();
                h.ShowDialog();
                this.Close();
            }
            else
            {
                //EMP_DETAILS h1 = new EMP_DETAILS();
                //h1.ShowDialog();
                //this.Close();
                MessageBox.Show("Invalid Login please check username and password");
                return;
            }



            con.Close();
            //  MessageBox.Show(dataTimePicker1.Value.ToString);
            //text1.Text
        }

       
    }

    
    }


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
    public partial class Form1 : Form
    {
        private string cmd;
        private object comboBox1;

        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // panel1.BackColor = Color.FromArgb(98, 2, 0,0);
        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {



        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {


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
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            con.Open();
            string name = textBox1.Text;
            string password = textBox2.Text;

            SqlCommand cmd = new SqlCommand("select * from loginTable where name='" + textBox1.Text + "'and password='" + textBox2.Text + "'", con);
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


                HomePage h = new HomePage();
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

        private void button1_Click_2(object sender, EventArgs e)
        {
            user_login obj = new user_login();
            obj.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
        //private void button1_Click_1(object sender, EventArgs e)
        //{

        //}
    
        //private void label3_Click(object sender, EventArgs e)
        //{

        //    // textUser.clear();
        //    //txtPassword.clear();
        //    // txtUsername.focus();
        //}

        //private void exit_Click(object sender, EventArgs e)
        //{

        //}



        //private void Form1_Load(object sender, EventArgs e)
        //{

        //}

        //private void exit_Click_1(object sender, EventArgs e)
        //{
        //    Application.Exit();
        //}

        //private void clearField_Click(object sender, EventArgs e)
        //{
        //    textBox1.Clear();
        //    textBox2.Clear();
        //}

        //private void textBox2_TextChanged_1(object sender, EventArgs e)
        //{

        //}

        //private void label2_Click(object sender, EventArgs e)
        //{

        //}

        //private void pictureBox1_Click(object sender, EventArgs e)
        //{

        //}

        //private void label6_Click(object sender, EventArgs e)
        //{

        //}
   


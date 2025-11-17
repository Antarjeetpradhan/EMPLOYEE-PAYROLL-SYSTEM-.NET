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
using System.Net;
using System.Net.Mail;

namespace WindowsFormsApplication1
{
    public partial class SEND_MEG : Form
    {
        SqlConnection con = new SqlConnection();
        private readonly object TextBox2;
        private readonly object Textbox3;
        string email;
        public SEND_MEG()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void SEND_MEG_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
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
                SqlCommand comand = new SqlCommand("select * from EMP_DETAILS WHERE EMP_CODE='" + textBox4.Text + "'", con);
                SqlDataReader rd = comand.ExecuteReader();
                while (rd.Read())
                {
                    //MessageBox.Show(rd.GetValue(28).ToString());
                    
                    textBox6.Text = rd.GetValue(31).ToString();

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

        private class sqlconnection
        {
            public sqlconnection()
            {
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string from = "antarjeetpradhan@gmail.com";
            string toaddress = "antarjeetpradhan@gmail.com";
            string pass = "Antarjeet8252@";
            string mail = "";
            MailMessage email = new MailMessage();
            email.Subject = "testing";
            email.From = new MailAddress(from);
            email.Body = "hello sir";
            email.To.Add(new MailAddress(toaddress));



            SmtpClient smpt = new SmtpClient();
            smpt.Host = "smpt.@gmail.com";
            smpt.Port = 587;
            smpt.UseDefaultCredentials = false;
            smpt.EnableSsl = true;


            NetworkCredential nec = new NetworkCredential(from,pass);
            smpt.Credentials = nec;
            smpt.Send(email);
            MessageBox.Show("successfully send");
          
        }

        private class MaiMessage
        {
            internal readonly object To;
        }
    }
}

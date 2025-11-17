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
using Excel = Microsoft.Office.Interop.Excel;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection();

        public SqlConnection Conn { get; private set; }

        public Form1()
        {
            conn.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();

        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {


                conn.Open();
                Excel.Application EEE = new Excel.Application();
                EEE.Workbooks.Open("C:\\Users\\USER\\Desktop\\PAYROLL_SYSTEM.xlsx ");
                
                SqlCommand CMD = new SqlCommand();
                CMD.Connection = conn;
                CMD.CommandText = "Select Emp_Code,EMPNAME,DESIGNATION from Emp_details order by emp_code";
                SqlDataAdapter DA = new SqlDataAdapter();
                DA.SelectCommand = CMD;

                DataSet Ds = new DataSet();
                DA.Fill(Ds);
                int j = 7;
                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    EEE.Range["A" + j].Value = Ds.Tables[0].Rows[i].ItemArray[0].ToString();
                    EEE.Range["B" + j].Value = Ds.Tables[0].Rows[i].ItemArray[1].ToString();
                    EEE.Range["B" + j].Value = Ds.Tables[0].Rows[i].ItemArray[2].ToString();
                    j += 1;

                }
                EEE.Visible = true;
                EEE.Workbooks.Close();
            }
            catch (Exception ES)
            {
                MessageBox.Show(ES.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}

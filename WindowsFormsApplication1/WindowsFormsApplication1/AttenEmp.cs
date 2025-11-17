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

namespace WindowsFormsApplication1
{
    public partial class AttenEmp : Form
    {
        SqlConnection conn = new SqlConnection();
        public AttenEmp()
        {
            conn.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.Text == "")
                {
                    MessageBox.Show(" Plz Select Month");
                    return;
                }
                if (textBox1.Text == "")
                {
                    MessageBox.Show(" Plz ENTER YEAR");
                    return;
                }
           
                conn.Open();
                Excel.Application EEE = new Excel.Application();
                EEE.Workbooks.Open("C:\\Users\\USER\\Desktop\\PAYROLLSYSTEM1.xlsx ");
                SqlCommand CMD = new SqlCommand();
                CMD.Connection = conn;
                CMD.CommandText = "Select Emp_Code,EMPNAME,DESIGNATION from Emp_details order by emp_code";
                SqlDataAdapter DA = new SqlDataAdapter();
                DA.SelectCommand = CMD;

                DataSet Ds = new DataSet();
                DA.Fill(Ds);
                int j =8 ;
                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    EEE.Range["A" + j].Value = Ds.Tables[0].Rows[i].ItemArray[0].ToString();
                    EEE.Range["B" + j].Value = Ds.Tables[0].Rows[i].ItemArray[1].ToString();
                    EEE.Range["C" + j].Value = Ds.Tables[0].Rows[i].ItemArray[2].ToString();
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

        private void button2_Click(object sender, EventArgs e)

        {
            if (comboBox1.Text == "")
            {
                MessageBox.Show(" Plz Select Month");
                return;
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show(" Plz ENTER YEAR");
                return;
            }
            OpenFileDialog OP = new OpenFileDialog();
            OP.Filter = "Excel sheet(*.xlsx)|*.xlsx|All files(*.*)|*.*";
            openFileDialog1.ShowDialog();
           

            try
            {
                
                if (openFileDialog1.FileName=="")
                {
                    return;
                }
                if (comboBox1.Text == "")
                {
                    MessageBox.Show(" Plz Select Month");
                    return;
                }

                Excel.Application EEE = new Excel.Application();
                EEE.Workbooks.Open(openFileDialog1.FileName);
                String YEAR = textBox1.Text;
                String MONTH = comboBox1.Text;
                SqlCommand CMDDEL = new SqlCommand();
                conn.Open();
                CMDDEL.Connection = conn;

               CMDDEL.CommandText = "Delete from ATTENDANCE where MONTH ='" + comboBox1.Text + "' and year='" + textBox1.Text + "'";
                CMDDEL.ExecuteNonQuery();
                conn.Close();
                SqlCommand CMD = new SqlCommand();
                CMD.Connection = conn;
                int j = 8;
                for (int i = 0; i < 200; i++)
                {
                    if (Convert.ToInt16( EEE.Range["A" + j].Value) >0)
                    {
                        conn.Open();
                        CMD.CommandText = "insert into ATTENDANCE (EMP_CODE,EMPNAME,DESIGNATION,HALF,O_T,LEAVE,PARSENT,TOTAL_AT, [YEAR],[MONTH]) VALUES('" + EEE.Range["A" + j].Value + "' ,'" + EEE.Range["B" + j].Value + "' ,'" + EEE.Range["C" + j].Value + "' ,'" + EEE.Range["BN" + j].Value + "'  ,'" + EEE.Range["BO" + j].Value + "','" + EEE.Range["BP" + j].Value + "','" + EEE.Range["BR" + j].Value + "','" + EEE.Range["BS" + j].Value + "','" + YEAR + "', '" + MONTH + "')";
                        CMD.ExecuteNonQuery();
                        conn.Close();
                        j += 1;
                    }
                }
                //    EEE.Range["A" + j].Value = Ds.Tables[0].Rows[i].ItemArray[0].ToString();
                //    EEE.Range["B" + j].Value = Ds.Tables[0].Rows[i].ItemArray[1].ToString();
                //    EEE.Range["B" + j].Value = Ds.Tables[0].Rows[i].ItemArray[2].ToString();
                //    j += 1;

                //}
                //EEE.Visible = true;
                //EEE.Workbooks.Close();
            }

            // MessageBox.Show("Successfully Stored ! ");
            // textBox1.Clear();
            // textBox2.Clear();

            catch (Exception ES)
            {
                MessageBox.Show(ES.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show(" Plz ENTER YEAR");
                return;
            }
        }

        private void AttenEmp_Load(object sender, EventArgs e)
        {
            textBox1.Text = DateTime.Now.Year.ToString();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
                

            
        }

        private void button3_Click(object sender, EventArgs e)

        {
            if (comboBox1.Text == "")
            {
                MessageBox.Show(" Plz Select Month");
                return;
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show(" Plz ENTER YEAR");
                return;
            }
            SqlCommand comand = new SqlCommand("select * from  ATTENDANCE where MONTH ='"+comboBox1.Text+"' and year='"+textBox1.Text+"'", conn);
            SqlDataAdapter sd = new SqlDataAdapter(comand);
            DataSet dt = new DataSet();
            sd.Fill(dt);
            dataGridView1.DataSource = dt.Tables[0];
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}


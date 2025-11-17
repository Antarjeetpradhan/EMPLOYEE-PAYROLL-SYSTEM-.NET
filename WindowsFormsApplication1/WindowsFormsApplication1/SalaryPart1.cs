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
    public partial class SalaryPart1 : Form
    {
        SqlConnection con = new SqlConnection();
        private double Medical_al;
        private object CMD;
        private readonly object CMD1;
        private object DS;

        public SalaryPart1()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void SalaryPart1_Load(object sender, EventArgs e)
        {
            textBox2.Text = DateTime.Now.Year.ToString();
        }
        private void LOADDETAILS()
        {
            try
            {

                dataGridView1.Rows.Clear();
                SqlCommand CMD1 = new SqlCommand();
                SqlCommand CMD2 = new SqlCommand();
                SqlCommand CMD3 = new SqlCommand();

                CMD1.Connection = con;
                CMD2.Connection = con;
                CMD3.Connection = con;
                CMD3.CommandText = "select * from INFO_SALARY WHERE C_MONTH ='" + comboBox1.Text + "' and C_year='" + textBox2.Text + "'";
                SqlDataAdapter at = new SqlDataAdapter(CMD3);
                SqlDataAdapter DA3 = new SqlDataAdapter();
                DA3.SelectCommand = CMD3;
                DataSet DS3 = new DataSet();
                DataSet DS1 = new DataSet();
                DA3.Fill(DS3);
                //if (DS3.Tables[0].Rows.Count > 0)
                //{
                //    for (int J = 0; J < DS3.Tables[0].Rows.Count; J++)
                //    {
                //        dataGridView1.Rows.Add();

                //        dataGridView1.Rows[J].Cells[0].Value = DS3.Tables[0].Rows[J].ItemArray[0].ToString();
                //        dataGridView1.Rows[J].Cells[1].Value = DS3.Tables[0].Rows[J].ItemArray[1].ToString();
                //        dataGridView1.Rows[J].Cells[2].Value = DS3.Tables[0].Rows[J].ItemArray[2].ToString();
                //        dataGridView1.Rows[J].Cells[3].Value = DS3.Tables[0].Rows[J].ItemArray[3].ToString();
                //        dataGridView1.Rows[J].Cells[4].Value = DS3.Tables[0].Rows[J].ItemArray[6].ToString();
                //        dataGridView1.Rows[J].Cells[5].Value = DS3.Tables[0].Rows[J].ItemArray[7].ToString();
                //        dataGridView1.Rows[J].Cells[6].Value = DS3.Tables[0].Rows[J].ItemArray[8].ToString();
                //        dataGridView1.Rows[J].Cells[7].Value = DS3.Tables[0].Rows[J].ItemArray[9].ToString();
                //        dataGridView1.Rows[J].Cells[8].Value = DS3.Tables[0].Rows[J].ItemArray[10].ToString();
                //        dataGridView1.Rows[J].Cells[9].Value = DS3.Tables[0].Rows[J].ItemArray[11].ToString();
                //        dataGridView1.Rows[J].Cells[10].Value = DS3.Tables[0].Rows[J].ItemArray[12].ToString();
                //        dataGridView1.Rows[J].Cells[11].Value = DS3.Tables[0].Rows[J].ItemArray[13].ToString();
                //    }

                //}
                //else
                //{
                    //LOADDETAILS();
                    CMD1.CommandText = "SELECT EMP_CODE,EMPNAME,MONTH,YEAR,O_T,TOTAL_AT FROM ATTENDANCE where Month='" + comboBox1.Text + "' and year='" + textBox2.Text + "'";
                    SqlDataAdapter sd = new SqlDataAdapter(CMD1);
                    SqlDataAdapter DA2 = new SqlDataAdapter();
                    DataSet DS2 = new DataSet();
                    DataSet DS = new DataSet();
                    //dataGridView1.AutoGenerateColumns = false;
                    sd.Fill(DS);
                    int I;
                    double SAL;
                    double ESI;
                    double PF;
                    double medical_al;
                    double HR_AL;
                    double Ot;
                    ESI = 0;
                    SAL = 0;
                    PF = 0;
                    medical_al = 0;
                    HR_AL = 0;
                    Ot = 0;
                    for (I = 0; I < DS.Tables[0].Rows.Count; I++)
                    {
                        dataGridView1.Rows.Add();
                        dataGridView1.Rows[I].Cells[0].Value = DS.Tables[0].Rows[I].ItemArray[0];
                        dataGridView1.Rows[I].Cells[1].Value = DS.Tables[0].Rows[I].ItemArray[1];
                        dataGridView1.Rows[I].Cells[7].Value = DS.Tables[0].Rows[I].ItemArray[4];
                        dataGridView1.Rows[I].Cells[8].Value = DS.Tables[0].Rows[I].ItemArray[5];
                        CMD2.CommandText = "select Salary,HR_AL,medical_al,E_S_I,PFPR from emp_details where Emp_code='" + DS.Tables[0].Rows[I].ItemArray[0] + "'";
                        DA2.SelectCommand = CMD2;
                        DA2.Fill(DS2);
                        dataGridView1.Rows[I].Cells[2].Value = DS2.Tables[0].Rows[I].ItemArray[0];
                        dataGridView1.Rows[I].Cells[3].Value = DS2.Tables[0].Rows[I].ItemArray[1];
                        dataGridView1.Rows[I].Cells[4].Value = DS2.Tables[0].Rows[I].ItemArray[2];

                        ESI = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[3]);
                        PF = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[4]);
                        Medical_al = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[2]);
                        HR_AL = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[3]);
                        //O_T=Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[7]);


                        dataGridView1.Rows[I].Cells[6].Value = DS2.Tables[0].Rows[I].ItemArray[4];
                        SAL = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26) * Convert.ToInt32(DS.Tables[0].Rows[I].ItemArray[5]);


                        dataGridView1.Rows[I].Cells[10].Value = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26) * Convert.ToInt32(DS.Tables[0].Rows[I].ItemArray[5]);
                        dataGridView1.Rows[I].Cells[5].Value = (SAL * ESI) / 100;
                        ESI = (SAL * ESI) / 100;

                        //dataGridView1.Rows[I].Cells[6].Value = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[1]) / 26) * Convert.ToInt32(DS.Tables[0].Rows[I].ItemArray[6]);
                        dataGridView1.Rows[I].Cells[6].Value = (SAL * PF) / 100;
                        PF = (SAL * PF) / 100;
                        dataGridView1.Rows[I].Cells[9].Value = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26 / 8) * Convert.ToDouble(dataGridView1.Rows[I].Cells[7].Value);
                        Ot = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26 / 8) * Convert.ToDouble(dataGridView1.Rows[I].Cells[7].Value);
                        dataGridView1.Rows[I].Cells[11].Value = ((((SAL + Ot + medical_al + HR_AL) - PF) - ESI));
                    //}
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                dataGridView1.Rows.Clear();
                SqlCommand CMD1 = new SqlCommand();
                SqlCommand CMD2 = new SqlCommand();
                SqlCommand CMD3 = new SqlCommand();

                CMD1.Connection = con;
                CMD2.Connection = con;
                CMD3.Connection = con;
                CMD3.CommandText = "select * from INFO_SALARY WHERE C_MONTH ='" + comboBox1.Text + "' and C_year='" + textBox2.Text + "'";
                SqlDataAdapter at = new SqlDataAdapter(CMD3);
                SqlDataAdapter DA3 = new SqlDataAdapter();
                DA3.SelectCommand = CMD3;
                DataSet DS3 = new DataSet();
                DataSet DS1 = new DataSet();
                DA3.Fill(DS3);
                if (DS3.Tables[0].Rows.Count > 0)
                {
                    for (int J = 0; J < DS3.Tables[0].Rows.Count; J++)
                    {
                        dataGridView1.Rows.Add();

                        dataGridView1.Rows[J].Cells[0].Value = DS3.Tables[0].Rows[J].ItemArray[0].ToString();
                        dataGridView1.Rows[J].Cells[1].Value = DS3.Tables[0].Rows[J].ItemArray[1].ToString();
                        dataGridView1.Rows[J].Cells[2].Value = DS3.Tables[0].Rows[J].ItemArray[2].ToString(); 
                        dataGridView1.Rows[J].Cells[3].Value = DS3.Tables[0].Rows[J].ItemArray[3].ToString();
                        dataGridView1.Rows[J].Cells[4].Value = DS3.Tables[0].Rows[J].ItemArray[6].ToString();
                        dataGridView1.Rows[J].Cells[5].Value = DS3.Tables[0].Rows[J].ItemArray[7].ToString();
                        dataGridView1.Rows[J].Cells[6].Value = DS3.Tables[0].Rows[J].ItemArray[8].ToString();
                        dataGridView1.Rows[J].Cells[7].Value = DS3.Tables[0].Rows[J].ItemArray[9].ToString();
                        dataGridView1.Rows[J].Cells[8].Value = DS3.Tables[0].Rows[J].ItemArray[10].ToString();
                        dataGridView1.Rows[J].Cells[9].Value = DS3.Tables[0].Rows[J].ItemArray[11].ToString();
                        dataGridView1.Rows[J].Cells[10].Value = DS3.Tables[0].Rows[J].ItemArray[12].ToString();
                        dataGridView1.Rows[J].Cells[11].Value = DS3.Tables[0].Rows[J].ItemArray[13].ToString();
                    }

                }
                else
                {
                    //LOADDETAILS();
                    CMD1.CommandText = "SELECT EMP_CODE,EMPNAME,MONTH,YEAR,O_T,TOTAL_AT FROM ATTENDANCE where Month='"+comboBox1.Text+"' and year='"+textBox2.Text+"'";
                    SqlDataAdapter sd = new SqlDataAdapter(CMD1);
                    SqlDataAdapter DA2 = new SqlDataAdapter();
                    DataSet DS2 = new DataSet();
                    DataSet DS = new DataSet();
                    //dataGridView1.AutoGenerateColumns = false;
                    sd.Fill(DS);
                    int I;
                    double SAL;
                    double ESI;
                    double PF;
                    double medical_al;
                    double HR_AL;
                    double Ot;
                    ESI = 0;
                    SAL = 0;
                    PF = 0;
                    medical_al = 0;
                    HR_AL = 0;
                    Ot = 0;
                    for (I = 0; I < DS.Tables[0].Rows.Count; I++)
                    {
                        dataGridView1.Rows.Add();
                        dataGridView1.Rows[I].Cells[0].Value = DS.Tables[0].Rows[I].ItemArray[0];
                        dataGridView1.Rows[I].Cells[1].Value = DS.Tables[0].Rows[I].ItemArray[1];
                        dataGridView1.Rows[I].Cells[7].Value = DS.Tables[0].Rows[I].ItemArray[4];
                        dataGridView1.Rows[I].Cells[8].Value = DS.Tables[0].Rows[I].ItemArray[5];
                        
                        CMD2.CommandText = "select Salary,HR_AL,medical_al,E_S_I,PFPR from emp_details where Emp_code='" + DS.Tables[0].Rows[I].ItemArray[0] + "'";
                        DA2.SelectCommand = CMD2;
                        DA2.Fill(DS2);
                        dataGridView1.Rows[I].Cells[2].Value = DS2.Tables[0].Rows[I].ItemArray[0];
                        dataGridView1.Rows[I].Cells[3].Value = DS2.Tables[0].Rows[I].ItemArray[1];
                        dataGridView1.Rows[I].Cells[4].Value = DS2.Tables[0].Rows[I].ItemArray[2];

                        ESI = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[3]);
                        PF = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[4]);
                        Medical_al = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[2]);
                        HR_AL = Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[3]);
                        //O_T=Convert.ToDouble(DS2.Tables[0].Rows[I].ItemArray[7]);


                        dataGridView1.Rows[I].Cells[6].Value = DS2.Tables[0].Rows[I].ItemArray[4];
                        SAL = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26) * Convert.ToInt32(DS.Tables[0].Rows[I].ItemArray[5]);


                        dataGridView1.Rows[I].Cells[10].Value = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26) * Convert.ToInt32(DS.Tables[0].Rows[I].ItemArray[5]);
                        dataGridView1.Rows[I].Cells[5].Value = (SAL * ESI) / 100;
                        ESI = (SAL * ESI) / 100;

                        //dataGridView1.Rows[I].Cells[6].Value = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[1]) / 26) * Convert.ToInt32(DS.Tables[0].Rows[I].ItemArray[6]);
                        dataGridView1.Rows[I].Cells[6].Value = (SAL * PF) / 100;
                        PF = (SAL * PF) / 100;
                        dataGridView1.Rows[I].Cells[9].Value = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26 / 8) * Convert.ToDouble(dataGridView1.Rows[I].Cells[7].Value);
                        Ot = (Convert.ToInt32(DS2.Tables[0].Rows[I].ItemArray[0]) / 26 / 8) * Convert.ToDouble(dataGridView1.Rows[I].Cells[7].Value);
                        dataGridView1.Rows[I].Cells[11].Value = ((((SAL + Ot + medical_al + HR_AL) - PF) - ESI));
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           // dataGridView1.Rows[0].Cells[4].Value = "abc";

            //dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            int I;
           string C_MONTH=comboBox1.Text;
            string C_YEAR = textBox2.Text;
            SqlCommand CMDDel = new SqlCommand();
            con.Open();
            CMDDel.Connection = con;
            CMDDel.CommandText = "delete from Info_salary where C_Month='" + comboBox1.Text + "' and C_year='" + textBox2.Text + "'";
            CMDDel.ExecuteNonQuery();
            con.Close();

            for (I = 0; I < dataGridView1.Rows.Count; I++)
            {
                con.Open();
                SqlCommand CMD1 = new SqlCommand();
                CMD1.Connection = con;
                CMD1.CommandText = "insert into  INFO_SALARY(EMPCODE,EMPNAME,SALARY,HR_AL,MEDICAL_AL,PF,ESI,OVERTIME,TOTAL_ATTEND,TOTAL_AOT,TOTAL_SALARY,TOTAL_EMP_SALARY,C_MONTH,C_YEAR) VALUES('"+ dataGridView1.Rows[I].Cells[0].Value + "','" + dataGridView1.Rows[I].Cells[1].Value + "','" + dataGridView1.Rows[I].Cells[2].Value + "','" + dataGridView1.Rows[I].Cells[3].Value + "','" + dataGridView1.Rows[I].Cells[4].Value + "','" + dataGridView1.Rows[I].Cells[5].Value + "','" + dataGridView1.Rows[I].Cells[6].Value + "','" + dataGridView1.Rows[I].Cells[7].Value + "','" + dataGridView1.Rows[I].Cells[8].Value + "','" + dataGridView1.Rows[I].Cells[9].Value + "','" + dataGridView1.Rows[I].Cells[10].Value + "','" + dataGridView1.Rows[I].Cells[11].Value + "','"+C_MONTH+ "','" + C_YEAR + "')";
                CMD1.ExecuteNonQuery();
                con.Close();
                
            }

                MessageBox.Show("Successfully data is stored ! THANK YOU ");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LOADDETAILS();
        }
    }
}

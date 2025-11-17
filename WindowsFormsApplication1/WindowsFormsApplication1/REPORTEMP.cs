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
using Excel = Microsoft.Office.Interop.Excel;

namespace WindowsFormsApplication1
{
    public partial class REPORTEMP : Form
    {
        SqlConnection con = new SqlConnection();
        public REPORTEMP()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //if (textBox1.Text == "")
                //{
                //    MessageBox.Show("Please Enter EmpCode !");
                //    return;

                //}
                //if (textBox2.Text == "")
                //{
                //    MessageBox.Show("Please ENTER YEAR !");
                //    return;

                //}
                //if (comboBox1.Text == "")
                //{
                //    MessageBox.Show("Please ENTER MAONTH !");
                //    return;

                //}
                
                
                    if (textBox2.Text == "")
                    {
                        MessageBox.Show("Please ENTER YEAR !");
                        return;

                    }
                    if (comboBox1.Text == "")
                    {
                        MessageBox.Show("Please ENTER MAONTH !");
                        return;

                    }
                if (radioButton2.Checked == true)//single
                {
                    if (textBox1.Text == "")
                    {
                        MessageBox.Show("Please Enter EmpCode !");
                        return;

                    }
                    SqlCommand comand = new SqlCommand("SELECT ATTENDANCE.EMP_CODE, ATTENDANCE.EMPNAME, INFO_SALARY.SALARY, INFO_SALARY.MEDICAL_AL, INFO_SALARY.HR_AL, INFO_SALARY.C_MONTH,INFO_SALARY.C_YEAR,   ATTENDANCE.PARSENT, ATTENDANCE.LEAVE, ATTENDANCE.HALF, ATTENDANCE.O_T, INFO_SALARY.TOTAL_ATTEND, INFO_SALARY.MEDICAL_AL, INFO_SALARY.HR_AL, INFO_SALARY.TOTAL_AOT, INFO_SALARY.TOTAL_SALARY, INFO_SALARY.PF,INFO_SALARY.ESI, INFO_SALARY.TOTAL_EMP_SALARY FROM ATTENDANCE INNER JOIN INFO_SALARY ON ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE  WHERE EMPCODE='" + textBox1.Text + "' and c_month='" + comboBox1.Text + "'and C_year='" + textBox2.Text + "' and ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE", con);
                    SqlDataAdapter sd = new SqlDataAdapter(comand);
                    DataTable dt = new DataTable();
                    sd.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            
          
            else if (radioButton1.Checked == true)//all checked
            {
                SqlCommand comand = new SqlCommand("SELECT ATTENDANCE.EMP_CODE, ATTENDANCE.EMPNAME, INFO_SALARY.SALARY, INFO_SALARY.MEDICAL_AL, INFO_SALARY.HR_AL, INFO_SALARY.C_MONTH,INFO_SALARY.C_YEAR,   ATTENDANCE.PARSENT, ATTENDANCE.LEAVE, ATTENDANCE.HALF, ATTENDANCE.O_T, INFO_SALARY.TOTAL_ATTEND, INFO_SALARY.MEDICAL_AL, INFO_SALARY.HR_AL, INFO_SALARY.TOTAL_AOT, INFO_SALARY.TOTAL_SALARY, INFO_SALARY.PF,INFO_SALARY.ESI, INFO_SALARY.TOTAL_EMP_SALARY FROM ATTENDANCE INNER JOIN 00000  ON ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE  WHERE c_month='" + comboBox1.Text + "'and C_year='" + textBox2.Text + "' and ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE", con);
                SqlDataAdapter sd = new SqlDataAdapter(comand);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
    
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
                return;
            }
        }

        private void REPORTEMP_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.Text == "")
                {
                    MessageBox.Show(" Plz Select Month");
                    return;
                }
                if (textBox2.Text == "")
                {
                    MessageBox.Show(" Plz ENTER YEAR");
                    return;
                }
                
                    con.Open();
                    Excel.Application EEE = new Excel.Application();
                    EEE.Workbooks.Open("C:\\Users\\USER\\Desktop\\REPORT IN PAYROLL1.xlsx ");
                    SqlCommand CMD = new SqlCommand();
                    CMD.Connection = con;
                if (radioButton1.Checked == true)
                {
                    CMD.CommandText = "SELECT INFO_SALARY.C_MONTH,INFO_SALARY.C_YEAR , ATTENDANCE.EMP_CODE,ATTENDANCE.EMPNAME,INFO_SALARY.SALARY,INFO_SALARY.MEDICAL_AL,INFO_SALARY.HR_AL,   ATTENDANCE.PARSENT, ATTENDANCE.LEAVE,ATTENDANCE.HALF,ATTENDANCE.O_T,INFO_SALARY. TOTAL_ATTEND,INFO_SALARY.MEDICAL_AL,INFO_SALARY.HR_AL,INFO_SALARY.TOTAL_AOT,INFO_SALARY.TOTAL_SALARY ,INFO_SALARY.PF,INFO_SALARY.ESI, INFO_SALARY.TOTAL_EMP_SALARY FROM ATTENDANCE INNER JOIN INFO_SALARY ON ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE WHERE c_month='" + comboBox1.Text + "'and C_year='" + textBox2.Text + "' and ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE";
                }
                else if(radioButton2.Checked==true)
                {
                  
                    CMD.CommandText = "SELECT INFO_SALARY.C_MONTH,INFO_SALARY.C_YEAR , ATTENDANCE.EMP_CODE,ATTENDANCE.EMPNAME,INFO_SALARY.SALARY,INFO_SALARY.MEDICAL_AL,INFO_SALARY.HR_AL,   ATTENDANCE.PARSENT, ATTENDANCE.LEAVE, ATTENDANCE.HALF,ATTENDANCE.O_T,INFO_SALARY. TOTAL_ATTEND, INFO_SALARY.MEDICAL_AL,INFO_SALARY.HR_AL,INFO_SALARY.TOTAL_AOT,INFO_SALARY.TOTAL_SALARY ,INFO_SALARY.PF,INFO_SALARY.ESI, INFO_SALARY.TOTAL_EMP_SALARY FROM ATTENDANCE INNER JOIN INFO_SALARY ON ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE WHERE EMPCODE='" + textBox1.Text + "' and c_month='" + comboBox1.Text + "'and C_year='" + textBox2.Text + "' and ATTENDANCE.EMP_CODE=INFO_SALARY.EMPCODE";
                }
                SqlDataAdapter DA = new SqlDataAdapter();
                DA.SelectCommand = CMD;

                DataSet Ds = new DataSet();
                DA.Fill(Ds);
                int j = 12;
                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    EEE.Range["C" + 7].Value = Ds.Tables[0].Rows[i].ItemArray[0].ToString();
                    EEE.Range["E" + 7].Value = Ds.Tables[0].Rows[i].ItemArray[1].ToString();
                    EEE.Range["C" + j].Value = Ds.Tables[0].Rows[i].ItemArray[2].ToString();
                    EEE.Range["D" + j].Value = Ds.Tables[0].Rows[i].ItemArray[3].ToString();
                    EEE.Range["E" + j].Value = Ds.Tables[0].Rows[i].ItemArray[4].ToString();
                    EEE.Range["F" + j].Value = Ds.Tables[0].Rows[i].ItemArray[5].ToString();
                    EEE.Range["G" + j].Value = Ds.Tables[0].Rows[i].ItemArray[6].ToString();
                    EEE.Range["H" + j].Value = Ds.Tables[0].Rows[i].ItemArray[7].ToString();
                    EEE.Range["I" + j].Value = Ds.Tables[0].Rows[i].ItemArray[8].ToString();
                    EEE.Range["J" + j].Value = Ds.Tables[0].Rows[i].ItemArray[9].ToString();
                    EEE.Range["K" + j].Value = Ds.Tables[0].Rows[i].ItemArray[10].ToString();
                    EEE.Range["L" + j].Value = Ds.Tables[0].Rows[i].ItemArray[11].ToString();
                    EEE.Range["M" + j].Value = Ds.Tables[0].Rows[i].ItemArray[12].ToString();
                    EEE.Range["N" + j].Value = Ds.Tables[0].Rows[i].ItemArray[13].ToString();
                    EEE.Range["O" + j].Value = Ds.Tables[0].Rows[i].ItemArray[14].ToString();
                   EEE.Range["P" + j].Value = Ds.Tables[0].Rows[i].ItemArray[15].ToString();
                    EEE.Range["Q" + j].Value = Ds.Tables[0].Rows[i].ItemArray[16].ToString();
                    EEE.Range["R" + j].Value = Ds.Tables[0].Rows[i].ItemArray[17].ToString();
                    EEE.Range["s" + j].Value = Ds.Tables[0].Rows[i].ItemArray[18].ToString();
                   

                    j += 1;

                }
                EEE.Visible = true;
                //EEE.Workbooks.Close();
            }
            catch (Exception ES)
            {
                MessageBox.Show(ES.Message);
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
    }


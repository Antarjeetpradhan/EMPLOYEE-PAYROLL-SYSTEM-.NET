using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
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
    public partial class print : Form
    {
        SqlConnection con = new SqlConnection();
        public print()
        {
            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void printPreviewControl1_Click(object sender, EventArgs e)
        {

        }
        //public void MAXEMPCODE()
        //{
        //    SqlCommand CMD1 = new SqlCommand();
        //    CMD1.Connection = con;
        //    CMD1.CommandText = "SELECT MAX(EMP_CODE) FROM ";
        //    SqlDataAdapter DA = new SqlDataAdapter();
        //    DataSet DS = new DataSet();
        //    DA.SelectCommand = CMD1;
        //    DA.Fill(DS);
        //    if (DBNull.Value.Equals((DS.Tables[0].Rows[0].ItemArray[0])) == true)
        //    {
        //        e.Graphics.DrawString(rd.GetValue(6).ToString(), fff2, P3, X + 150, Y + 560);
        //    }
        //    else
        //    {
        //        textBox1.Text = (Convert.ToInt16(DS.Tables[0].Rows[0].ItemArray[0]) + 1).ToString();
        //    }

        //}
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            { 
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please Enter EmpCode !");
                return;

            }
            con.Open();
            SqlCommand comand = new SqlCommand("select EMP_DETAILS.DESIGNATION,INFO_SALARY.EMPCODE, INFO_SALARY.EMPNAME, EMP_DETAILS.BANK, EMP_DETAILS.AC, EMP_DETAILS.SALARY, EMP_DETAILS.Medical_al, EMP_DETAILS.HR_AL,INFO_SALARY.TOTAL_AOT,INFO_SALARY.PF,INFO_SALARY.ESI,INFO_SALARY.TOTAL_EMP_SALARY FROM EMP_DETAILS INNER JOIN INFO_SALARY ON EMP_DETAILS.EMP_CODE=INFO_SALARY.EMPCODE  WHERE EMPCODE='" + textBox1.Text + "'" , con);
            SqlDataReader rd = comand.ExecuteReader();
            while (rd.Read())
            {
                float X = 80;
            float Y = 30;
            float X1 = 1000;
            float Y1 = 200;
            string ENAME;
                    
            ENAME = "ABCD";
            Font ff = new Font("ARIAL", 20);
            Font ff1 = new Font("century", 40);
            Font ff2 = new Font("arial black", 18);
                    Font ff3 = new Font("arial black", 15);
                    Font fff2 = new Font("arial black", 13);
                    SolidBrush P1 = new SolidBrush(Color.Blue);
            SolidBrush P2 = new SolidBrush(Color.Brown);
            SolidBrush P3 = new SolidBrush(Color.Black);

                    SolidBrush P4 = new SolidBrush(Color.Black);
                    Pen PP = new Pen(Color.Black);
            Pen PP3= new Pen(Color.Black);
                    e.Graphics.DrawString("Employee Payroll Management System", ff3, P4, 187 , 10);
                    e.Graphics.DrawString("SRINATH UNVERSITY", ff1, P2, 100 , Y);
                    e.Graphics.DrawString("JAMSHEDPUR,JHARKHAND", ff2, P2, 200, Y+60);
                    e.Graphics.DrawString("SALARY RECEIPT", ff2, P4, X + 190, Y+100);
            e.Graphics.DrawLine(PP, X-80, Y+140,X1,170);
                    e.Graphics.DrawString("SL.NO :", ff2, P4, 10, Y + 150);
                    e.Graphics.DrawString("DATE :", ff2, P4, 530, Y + 150);

                    e.Graphics.DrawString("EMPLOYEE NAME :", ff2, P3, X-70 , Y + 200);
           e.Graphics.DrawString(rd.GetValue(2).ToString(), ff2, P3, X + 250, Y + 200);

            e.Graphics.DrawString("EMPLOYEE_CODE :", ff2, P3, X - 70, Y + 230);
                    e.Graphics.DrawString(rd.GetValue(1).ToString(), ff2, P3, X + 250, Y + 230);

                    e.Graphics.DrawString("DEPARTMENT   :", ff2, P3, X - 70, Y + 260);
                    e.Graphics.DrawString(rd.GetValue(0).ToString(), ff2, P3, X + 250, Y + 260);

                    e.Graphics.DrawString("DESIGNATION   :", ff2, P3, X - 70, Y + 290);
                        e.Graphics.DrawString(rd.GetValue(0).ToString(), ff2, P3, X + 250, Y + 290);

                    e.Graphics.DrawString("BANK NAME   :", ff2, P3, X - 70, Y + 320);
                    e.Graphics.DrawString(rd.GetValue(3).ToString(), ff2, P3, X + 250, Y + 320);

                    e.Graphics.DrawString("A/C NO.   :", ff2, P3, X - 70, Y + 350);
                    e.Graphics.DrawString(rd.GetValue(4).ToString(), ff2, P3, X + 250, Y + 350);
                    e.Graphics.DrawLine(PP, 0, 450, X1, Y1+250);
                    e.Graphics.DrawString("EARNINGS", ff2, P3, X - 70, Y1+250);
                    e.Graphics.DrawString("Basic salary :", ff3, P3, X - 70, Y + 500);
                    e.Graphics.DrawString(rd.GetValue(5).ToString(), fff2, P3, X+150, Y + 500);


                    e.Graphics.DrawString("HRA           :", ff3, P3, X - 70, Y + 530);
                    //e.Graphics.DrawString(rd.GetValue(5).ToString(), ff2, P3, X + 150, Y + 530);
                    e.Graphics.DrawString("MED.AL        :", ff3, P3, X - 70, Y + 560);
                    e.Graphics.DrawString(rd.GetValue(6).ToString(), fff2, P3, X + 150, Y + 560);
                    e.Graphics.DrawString("HRA AL.       :", ff3, P3, X - 70, Y + 590);
                    e.Graphics.DrawString(rd.GetValue(7).ToString(), fff2, P3, X + 150, Y + 590);
                    e.Graphics.DrawString("Other Earning :", ff3, P3, X - 70, Y + 620);
                    //e.Graphics.DrawString(rd.GetValue(8).ToString(), ff2, P3, X + 150, Y + 620);
                    e.Graphics.DrawString("O.T PAY         :", ff3, P3, X - 70, Y + 650);
                    e.Graphics.DrawString(rd.GetValue(8).ToString(), fff2, P3, X + 150, Y + 650);
                    e.Graphics.DrawString("TOTAL EARNING :", ff3, P3, X - 70, Y + 680);
                    //e.Graphics.DrawString(rd.GetValue(5).ToString(), ff2, P3, X + 150, Y + 680);
                    e.Graphics.DrawString("AMOUNT", ff2, P3, X+130, Y1 + 250);
                    e.Graphics.DrawString("DEDUCTION", ff2, P3, X + 330, Y1 + 250);
                    e.Graphics.DrawString("P.F :", ff3, P3, X +330, Y + 500);
                    e.Graphics.DrawString(rd.GetValue(9).ToString(), fff2, P3, X + 570, Y + 500);
                    e.Graphics.DrawString("E.S.I :", ff3, P3, X + 330, Y + 530);
                    e.Graphics.DrawString(rd.GetValue(10).ToString(), fff2, P3, X + 570, Y + 530);
                    e.Graphics.DrawString("Provident fund :", ff3, P3, X + 330, Y + 560);
                    e.Graphics.DrawString("TDS :", ff3, P3, X + 330, Y + 590);
                    e.Graphics.DrawString("Other Adv.:", ff3, P3, X + 330, Y + 620);
                    e.Graphics.DrawString("Profes. Tax :", ff3, P3, X + 330, Y + 650);
                    e.Graphics.DrawString("Other deduction  :", ff3, P3, X + 330, Y + 680);
                    e.Graphics.DrawLine(PP, 0, 780, X1, Y1 + 580);
                    e.Graphics.DrawString("AMOUNT", ff2, P3, X + 550, Y1 + 250);
                  
                
                    e.Graphics.DrawLine(PP, 0, 500, X1, Y1 + 300);
                    e.Graphics.DrawString("NET PAY :", ff2, P3, X -70, Y + 760);
                    e.Graphics.DrawString(rd.GetValue(11).ToString(), fff2, P3, X +200, Y + 760);
                    e.Graphics.DrawString("IN WORD :", ff2, P3, X - 70, Y + 800);
                    e.Graphics.DrawImage(Bitmap.FromFile("C:\\Users\\USER\\Pictures\\Camera Roll\\ap.jpeg"),new Rectangle(50,870,123,75));
                    e.Graphics.DrawString("Prepared By ", ff2, P3, X , Y + 950);
                    e.Graphics.DrawString("Received By ", ff2, P3, X +400, Y + 950);
                    //e.Graphics.DrawString("AA", ff, P1, X, Y);

                    //e.Graphics.DrawLine(PP, X, Y,X1,Y1);
                    //e.Graphics.DrawLine(PP, X+10, Y+10, X1+20, Y1+20);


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
        private void button1_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
       
    }
    }
}

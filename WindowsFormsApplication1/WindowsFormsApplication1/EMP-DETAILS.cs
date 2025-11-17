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
    public partial class EMP_DETAILS : Form
    {
        SqlConnection con = new SqlConnection();
        private string FATHERNAME;
        string AA = "";
        private object OpenFileDialog1;

        public string EMPNAME { get; private set; }
        public string HR_AL { get; private set; }

        public EMP_DETAILS()
        {

            con.ConnectionString = "Data Source=ANTARJEET\\SQLEXPRESS;Initial Catalog=payroll;Integrated Security=True";
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Show();


        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void EMP_DETAILS_Load(object sender, EventArgs e)
        {
            MAXEMPCODE();
            BindData();

        }
        public void MAXEMPCODE()
        {
            SqlCommand CMD1 = new SqlCommand();
            CMD1.Connection = con;
            CMD1.CommandText = "SELECT MAX(EMP_CODE) FROM EMP_DETAILS";
            SqlDataAdapter DA = new SqlDataAdapter();
            DataSet DS = new DataSet();
            DA.SelectCommand = CMD1;
            DA.Fill(DS);
            if (DBNull.Value.Equals((DS.Tables[0].Rows[0].ItemArray[0])) == true)
            {
                textBox1.Text = "1";
            }
            else
            {
                textBox1.Text = (Convert.ToInt16(DS.Tables[0].Rows[0].ItemArray[0]) + 1).ToString();
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter Valid Employee code");
                return;
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Enter Employee Name");
                return;
            }
            if (comboBox1.Text == "")
            {
                MessageBox.Show("Enter DEPARTMENT");
                return;
            }
            if (textBox17.Text == "")
            {
                MessageBox.Show("Enter aadhar no");
                return;

            }
            if (textBox3.Text == "")
            {
                MessageBox.Show("Enter DESIGNATION");
                return;
            }
            if (textBox4.Text == "")
            {
                MessageBox.Show("Enter Father Name");
                return;
            }
            if (dateTimePicker1.Text == "")
            {
                MessageBox.Show("Enter Date of birth");
                return;
            }
            if (textBox5.Text == "")
            {
                MessageBox.Show("Enter Address");
                return;
            }
            if (textBox6.Text == "")
            {
                MessageBox.Show("Enter Tempory Address");
                return;
            }
            if (radioButton1.Text == "")
            {
                MessageBox.Show("Select MARITAL");
                return;
            }
            if (radioButton3.Text == "")
            {
                MessageBox.Show("Select Gender");
                return;
            }
            if (openFileDialog2.FileName == "")
            {
                MessageBox.Show("upload photo");
                return;
            }
            if (radioButton6.Text == "")
            {
                MessageBox.Show("Select Employee type");
                return;
            }
            if (radioButton8.Text == "")
            {
                MessageBox.Show("Select Employee Status");
                return;
            }


            con.Open();
            string EMPCODE = textBox1.Text;
            string EMPNAME = textBox2.Text;
            string DEPARTMENT = comboBox1.Text;
            string DESIGNATION = textBox3.Text;
            string FATHERNAME = textBox4.Text;
            string DTEOFBIRTH = dateTimePicker1.Text;
            string ADDRESS = textBox5.Text;
            string TEMPADDRESS = textBox6.Text;
            string MARITAL = "";
            string GENDER = "";
            string EMPTYPE = "";
            string EMPSTATUS = "";
            string UAN = textBox7.Text;
            string PF = textBox8.Text;
            string ESIC = textBox9.Text;
            string AC = textBox10.Text;
            string BANK = comboBox2.Text;
            string IFSC = textBox11.Text;
            string NOMINEE = textBox12.Text;
            string DTEOFJOINING = dateTimePicker2.Text;
            string DTEOFSET = dateTimePicker3.Text;
            string PFPR = textBox13.Text;
            string E_S_I = textBox14.Text;
            string WORKMAN = textBox15.Text;
            string RFID = textBox16.Text;
            string aadhar = textBox17.Text;
            string SALARY = textBox19.Text;
            string medical_al = textBox20.Text;
            string HR_Al = textBox21.Text;
            string PHONE_NO = textBox22.Text;
            string E_MAIL = textBox23.Text;
            SqlCommand CMD = new SqlCommand();
            CMD.Connection = con;

            if (radioButton3.Checked == true)
            {
                GENDER = "MALE";
            }
            else if (radioButton4.Checked == true)
            {
                GENDER = "FEMALE";
            }


            if (radioButton1.Checked == true)
            {
                MARITAL = "MARRIED";
            }
            else if (radioButton2.Checked == true)
            {
                MARITAL = "NON MARRIED";
            }



            if (radioButton6.Checked == true)
            {
                EMPTYPE = "DALY";
            }
            else if (radioButton7.Checked == true)

            {
                EMPTYPE = "MONTHLY";
            }



            if (radioButton8.Checked == true)
            {
                EMPSTATUS = "ACTIVE";
            }
            else if (radioButton9.Checked == true)
            {
                EMPSTATUS = "UNACTIVE";
            }
            //con.Open();
            SqlCommand cmd1 = new SqlCommand();
            cmd1.Connection = con;
            if (openFileDialog2.FileName != "openFileDialog2")
            {
                System.IO.File.Copy(openFileDialog2.FileName, AA);
            }
            cmd1.CommandText = "delete from EMP_DETAILS where EMP_CODE='" + EMPCODE + "'";
            cmd1.ExecuteNonQuery();
            con.Close();



            con.Open();
            CMD.CommandText = "insert into  EMP_DETAILS(EMP_CODE,EMPNAME,DEPARTMENT, DESIGNATION,FATHERNAME ,DTEOFBIRTH,ADDRESS , TEMPADDRESS,MARITAL,GENDER,EMPTYPE,EMPSTATUS, UAN,PF,ESIC, AC,BANK,IFSC, NOMINEE,DTEOFJOINING , DTEOFSET,PFPR,E_S_I,WORKMAN,RFID,aadhar,photos,SALARY,medical_al,HR_AL,PHONE_NO,E_MAIL)values('" + EMPCODE + "', '" + EMPNAME + "', '" + DEPARTMENT + "', '" + DESIGNATION + "', '" + FATHERNAME + "', '" + DTEOFBIRTH + "','" + ADDRESS + "', '" + TEMPADDRESS + "', '" + MARITAL + "', '" + GENDER + "', '" + EMPTYPE + "', '" + EMPSTATUS + "', '" + UAN + "', '" + PF + "', '" + ESIC + "', '" + AC + "','" + BANK + "', '" + IFSC + "', '" + NOMINEE + "','" + DTEOFJOINING + "', '" + DTEOFSET + "', '" + PFPR + "', '" + E_S_I + "', '" + WORKMAN + "', '" + RFID + "','" + aadhar + "','" + AA + "','" + SALARY + "','" + medical_al + "','" + HR_AL + "','" + PHONE_NO + "','" + E_MAIL + "')";
            CMD.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Successfully data is stored ! THANK YOU ");
            BindData();
            textBox1.Clear();
            textBox2.Clear();
            //comboBox1.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox19.Clear();
            textBox20.Clear();
            textBox21.Clear();
            textBox22.Clear();
            textBox23.Clear();


            return;



        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //EMP_DETAILS f1 = new EMP_DETAILS();
            //f1.ShowDialog();


            textBox1.Clear();
            textBox2.Clear();
            //comboBox1.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox23.Clear();
            textBox22.Clear();
            pictureBox.Image = null;
            //pictureBox.Image.Dispose();
            MAXEMPCODE();


        }
        void BindData()
        {
            SqlCommand comand = new SqlCommand("select * from  EMP_DETAILS", con);
            SqlDataAdapter sd = new SqlDataAdapter(comand);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            //dataGridView1.DataSource = dt;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e) { }
        //    if (textBox16.Text == " ")
        //    {
        //        MessageBox.Show("Enter EmpCode.");
        //        return;
        //    }
        //    //con.Open();
        ////    SqlCommand Comand=new SqlCommand("update  EMP_DETAILS set  EMPNAME ='" +EMPNAME + "',FATHERNAME='" + FATHERNAME + "', where EMPCODE='" + int.Parse(textBox18.Text)+"' ",con);
        //  //  Comand.ExecuteNonQuery();
        //    //con.Close();
        //    MessageBox.Show("update succesfully updated");
        //  //  BindData();

            //}

            // private void button6_Click_1(object sender, EventArgs e)
            //{
            //    if (textBox18.Text == " ")
            //    {
            //        MessageBox.Show("Enter EmpCode.");
            //        return;
            //    }        
            //        if (MessageBox.Show("Are you sure to delete data ?.", "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes) 
            //        {
            //            con.Open();
            //            SqlCommand CMD = new SqlCommand("delete EMP_DETAILS where EMP_CODE ='" + int.Parse(textBox18.Text) + "'", con);
            //            CMD.ExecuteNonQuery();
            //            con.Close();                
            //            BindData();
            //        }

            //    else
            //    {
            //        MessageBox.Show("Data not deleted");

            //    }
            //}

            // private void button5_Click(object sender, EventArgs e)
            //{
            //try {

            //    con.Open();
            //    SqlCommand comand = new SqlCommand("select * from EMP_DETAILS WHERE EMP_CODE='" + textBox18.Text + "'", con);
            //    SqlDataReader rd = comand.ExecuteReader();
            //    while (rd.Read())
            //    {
            //        //MessageBox.Show(rd.GetValue(28).ToString());
            //        textBox1.Text = rd.GetValue(23).ToString();
            //        textBox2.Text = rd.GetValue(0).ToString();
            //        textBox3.Text = rd.GetValue(22).ToString();
            //        comboBox1.Text = rd.GetValue(1).ToString();
            //        textBox4.Text = rd.GetValue(2).ToString();
            //        textBox17.Text = rd.GetValue(24).ToString();
            //        dateTimePicker1.Text = rd.GetValue(3).ToString();
            //        dateTimePicker2.Text = rd.GetValue(16).ToString();
            //        dateTimePicker3.Text = rd.GetValue(17).ToString();
            //        textBox5.Text = rd.GetValue(4).ToString();
            //        textBox6.Text = rd.GetValue(5).ToString();
            //        textBox7.Text = rd.GetValue(10).ToString();
            //        textBox8.Text = rd.GetValue(11).ToString();
            //        textBox9.Text = rd.GetValue(12).ToString();
            //        textBox10.Text = rd.GetValue(13).ToString();
            //        comboBox2.Text = rd.GetValue(29).ToString();
            //        textBox11.Text = rd.GetValue(14).ToString();
            //        textBox12.Text = rd.GetValue(15).ToString();
            //        textBox13.Text = rd.GetValue(18).ToString();
            //        textBox14.Text = rd.GetValue(19).ToString();
            //        textBox15.Text = rd.GetValue(20).ToString();
            //        textBox16.Text = rd.GetValue(21).ToString();
            //        textBox19.Text = rd.GetValue(25).ToString();
            //        textBox20.Text = rd.GetValue(26).ToString();
            //        textBox21.Text = rd.GetValue(27).ToString();
            //        textBox22.Text = rd.GetValue(30).ToString();
            //        textBox23.Text = rd.GetValue(31).ToString();
            //        pictureBox.Load(rd.GetValue(28).ToString());
            //        AA = rd.GetValue(28).ToString();
            //    }
            //    con.Close();
            //    BindData();
            //}
            //catch(Exception ex)
            //{
            //    con.Close();
            //    MessageBox.Show(ex.Message);
            //    return;
            //}


            //}

        private void button4_Click_1(object sender, EventArgs e)
        {
            //System.IO.File.Copy("source path", "dest");
            openFileDialog2.ShowDialog();
            if(openFileDialog2.FileName != "openFileDialog2")
            {
                pictureBox.Load(openFileDialog2.FileName);
                AA = "D:\\WindowsFormsApplication1\\WindowsFormsApplication1\\images\\" + textBox1.Text + ".jpeg";
            }
            //MessageBox.Show(openFileDialog2.FileName);
           
            //System.IO.File.Copy(openFileDialog2.FileName, AA);
            //MessageBox.Show(AA);
            //SqlCommand CMD = new SqlCommand();
            //CMD.Connection = con;
            //CMD.CommandText="select * from EMP_DETAILS where EMPCODE ='"+textBox1+"'";
            //SqlDataAdapter DA = new SqlDataAdapter();








        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            if (textBox16.Text == " ")
            {
                MessageBox.Show("Enter EmpCode.");
                return;
            }
            con.Open();
            SqlCommand Comand = new SqlCommand("update  EMP_DETAILS set  EMPNAME ='" + EMPNAME + "',FATHERNAME='" + FATHERNAME + "', where EMP_CODE='" + int.Parse(textBox16.Text) + "' ", con);
            Comand.ExecuteNonQuery();

            con.Close();
            MessageBox.Show("update succesfully updated");
            //  BindData();

        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {

                con.Open();
                SqlCommand comand = new SqlCommand("select * from EMP_DETAILS WHERE EMP_CODE='" + textBox16.Text + "'", con);
                SqlDataReader rd = comand.ExecuteReader();
                while (rd.Read())
                {
                    //MessageBox.Show(rd.GetValue(28).ToString());
                    textBox1.Text = rd.GetValue(23).ToString();
                    textBox2.Text = rd.GetValue(0).ToString();
                    textBox3.Text = rd.GetValue(22).ToString();
                    comboBox1.Text = rd.GetValue(1).ToString();
                    textBox4.Text = rd.GetValue(2).ToString();
                    textBox17.Text = rd.GetValue(24).ToString();
                    dateTimePicker1.Text = rd.GetValue(3).ToString();
                    dateTimePicker2.Text = rd.GetValue(16).ToString();
                    dateTimePicker3.Text = rd.GetValue(17).ToString();
                    textBox5.Text = rd.GetValue(4).ToString();
                    textBox6.Text = rd.GetValue(5).ToString();
                    textBox7.Text = rd.GetValue(10).ToString();
                    textBox8.Text = rd.GetValue(11).ToString();
                    textBox9.Text = rd.GetValue(12).ToString();
                    textBox10.Text = rd.GetValue(13).ToString();
                    comboBox2.Text = rd.GetValue(29).ToString();
                    textBox11.Text = rd.GetValue(14).ToString();
                    textBox12.Text = rd.GetValue(15).ToString();
                    textBox13.Text = rd.GetValue(18).ToString();
                    textBox14.Text = rd.GetValue(19).ToString();
                    textBox15.Text = rd.GetValue(20).ToString();
                    textBox16.Text = rd.GetValue(21).ToString();
                    textBox19.Text = rd.GetValue(25).ToString();
                    textBox20.Text = rd.GetValue(26).ToString();
                    textBox21.Text = rd.GetValue(27).ToString();
                    textBox22.Text = rd.GetValue(30).ToString();
                    textBox23.Text = rd.GetValue(31).ToString();
                    pictureBox.Load(rd.GetValue(28).ToString());
                    AA = rd.GetValue(28).ToString();
                }
                con.Close();
                BindData();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
                return;
            }


        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }
    }
    } 
    

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Employee_Tracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();



        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                if (loginuname.Text.Trim()==""&& loginpass.Text.Trim()=="") { 

                
                }
                else if (loginuname.Text=="Admin"&&loginpass.Text=="Admin@123")
                {
                    Admindashboard emp = new Admindashboard();
                    emp.Show();
                    this.Hide();

                }
                else {
                 SqlConnection conn = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog=emp_tracker;Integrated Security=true");
                conn.Open();
                SqlCommand logincmd = new SqlCommand("sp_login", conn);
                logincmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@uname", SqlDbType.VarChar);
                logincmd.Parameters.Add(p1).Value = loginuname.Text;
                SqlParameter p2 = new SqlParameter("@conPass", SqlDbType.VarChar);
                logincmd.Parameters.Add(p2).Value = loginpass.Text;
                SqlDataAdapter ad = new SqlDataAdapter(logincmd);
                DataSet ds = new DataSet();
                ad.Fill(ds);
              //  int a = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString());
                int a = Convert.ToInt32(ds.Tables[0].Rows.Count);
                if (a > 0)
                {
                    MessageBox.Show("Login Successfull");
                    Empdashboard Ed = new Empdashboard();
                    Ed.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid UserName or PassWord");
                }
                conn.Close();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

              

            
           }

        private void button1_Click_1(object sender, EventArgs e)
        {
            loginuname.Clear();
            loginpass.Clear();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ForgetPassword Fp = new ForgetPassword();
            Fp.Show();
            this.Hide();


        }
    }
}

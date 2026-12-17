using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;

namespace Employee_Tracker
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();

        }


        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            regid.Clear();
            regname.Clear();
            regemail.Clear();
            regpass.Clear();
            regconfirmpass.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Registerbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (regid.Text != "" && regname.Text != "" && regemail.Text != "" && regpass.Text != "" && regconfirmpass.Text != "")
                {
                    SqlConnection conn = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog= emp_tracker;Integrated Security=true");
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_register", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@id", SqlDbType.Int);
                    cmd.Parameters.Add(p1).Value = regid.Text;

                    SqlParameter p2 = new SqlParameter("@uname", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = regname.Text;

                    SqlParameter p3 = new SqlParameter("@email", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = regemail.Text;

                    SqlParameter p4 = new SqlParameter("@regPass", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = regpass.Text;

                    SqlParameter p5 = new SqlParameter("@conPass", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = regconfirmpass.Text;
                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show("Registered Successfully");

                    }
                    else
                    {
                        MessageBox.Show("Registration Failed");
                        conn.Close();
                    }


                }
                else {
                    MessageBox.Show("Please fill all the details");
                }




            }


            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }




        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 F = new Form1();
            F.Show();
            this.Hide();
        }
    }
}
        
    

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_Tracker
{
    public partial class salary : Form
    {
        public salary()
        {
            InitializeComponent();
        }

        private void salary_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.ForeColor = Color.Green;
            radioButton2.ForeColor = Color.Red;

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Venkat");
            comboBox1.Items.Add("Arun");
            
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.ForeColor = Color.Red;
            radioButton2.ForeColor = Color.Green;


            comboBox1.Items.Clear();
            comboBox1.Items.Add("viji");
            comboBox1.Items.Add("ajay");
            comboBox1.Items.Add("kalaiselvi");

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "Arun")
            {
                salarytextbox1.Text = "120000";
            }
            else if (comboBox1.SelectedItem.ToString() == "Venkat") 
            {
                salarytextbox1.Text = "150000";
            }
            else if (comboBox1.SelectedItem.ToString() == "viji")
            {
                salarytextbox1.Text = "40000";
            }
            else if (comboBox1.SelectedItem.ToString() == "ajay")
            {
                salarytextbox1.Text = "40000";
            }
            else if (comboBox1.SelectedItem.ToString() == "kalaiselvi")
            {
                salarytextbox1.Text = "30000";
            }
            else
            {
                salarytextbox1.Text = "0";

            }
        }

        private void salbonus_TextChanged(object sender, EventArgs e)
        {
            if(salbonus.Text.Length>0)
            {
                saltotal.Text =(Convert.ToInt32(salarytextbox1.Text)+ Convert.ToInt32(salbonus.Text)).ToString();
            }
        }

        private void login_Click(object sender, EventArgs e)
        {
            
            SqlConnection conn = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog=emp_tracker;Integrated Security=true");
            conn.Open();

            SqlCommand cmd = new SqlCommand("sp_salary", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter p1 = new SqlParameter("@SalName",SqlDbType.VarChar );
            cmd.Parameters.Add(p1).Value = comboBox1.SelectedItem.ToString();
            SqlParameter p2 = new SqlParameter("@Saltotalsalary",SqlDbType.Float);
             cmd.Parameters.Add(p2).Value = salarytextbox1.Text;
            SqlParameter p3 = new SqlParameter("@salbonous",SqlDbType.Float);
             cmd.Parameters.Add(p3).Value = salbonus.Text;
            SqlParameter p4 = new SqlParameter("@Totalsal", SqlDbType.Float);
            cmd.Parameters.Add(p4).Value = saltotal.Text;

            int a = cmd.ExecuteNonQuery();

            if(a>0)
            {
                MessageBox.Show("Salary details are successfully Saved");

            }
            else
            {
                MessageBox.Show("Salary not saved ");
            }
            conn.Close();



        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog= emp_tracker;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Sp_sal_fetch", con);
            cmd.CommandType = CommandType.StoredProcedure;
           SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            con.Close();



        }
    }
}

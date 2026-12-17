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

namespace Employee_Tracker
{
    public partial class Admindashboard : Form
    {
        public Admindashboard()
        {
            InitializeComponent();
           
        }

        private void ADDEmp_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog=emp_tracker;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_emp_details", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter p1 = new SqlParameter("@empid", SqlDbType.VarChar);
            cmd.Parameters.Add(p1).Value = addid.Text;
            SqlParameter p2 = new SqlParameter("@empName", SqlDbType.VarChar);
            cmd.Parameters.Add(p2).Value = addname.Text;
           SqlParameter p3 = new SqlParameter("@empGender", SqlDbType.VarChar);
            string Gender  = radioButton1.Checked? "Male":"Female";
            cmd.Parameters.AddWithValue("@empGender",Gender);
            SqlParameter p4 = new SqlParameter("@emAge", SqlDbType.VarChar);
            cmd.Parameters.Add(p4).Value = addage.Text;
            SqlParameter p5 = new SqlParameter("@empDep", SqlDbType.VarChar);
            cmd.Parameters.Add(p5).Value = adddep.Text;
            SqlParameter p6 = new SqlParameter("@empPhone", SqlDbType.VarChar);
            cmd.Parameters.Add(p6).Value = addmob.Text;
            SqlParameter p7 = new SqlParameter("@empAddr", SqlDbType.VarChar);
            cmd.Parameters.Add(p7).Value = addaddrr.Text;
            SqlParameter p8 = new SqlParameter("@empsalary", SqlDbType.VarChar);
            cmd.Parameters.Add(p8).Value = addrole.Text;

          int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                MessageBox.Show("Employee Details Added Successfully");

            }
            else
            {
                MessageBox.Show("Employee Dedails Failed");
                conn.Close();
            }









            conn.Close();
        }

       private void button7_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog=emp_tracker;Integrated Security=true");
             con.Open();
             SqlCommand cmd = new SqlCommand("sp_fetch", con);
             cmd.CommandType = CommandType.StoredProcedure;
             SqlDataAdapter da = new SqlDataAdapter(cmd);
             DataSet ds = new DataSet();
             da.Fill(ds);
             dataGridView1.DataSource=ds.Tables[0];
             con.Close();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure to Delete?", "Confirmation Message",
                   MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                SqlConnection con = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog=emp_tracker;Integrated Security=true");
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@empid", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = searchemp.Text;
                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Employee Detail Deleted");
                }
                con.Close();
               

            }
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            addid.Clear();
            addname.Clear();
            addage.Clear();
            adddep.Clear();
            addmob.Clear();
            addaddrr.Clear();
            addrole.Clear();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog=emp_tracker;Integrated Security=true");
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_search", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter p1 = new SqlParameter("@SearchData",SqlDbType.VarChar);
            cmd.Parameters.Add(p1).Value = searchemp.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=VIJAYALAKSHMI;Initial Catalog=emp_tracker;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_Update", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter p1 = new SqlParameter("@empid", SqlDbType.VarChar);
            cmd.Parameters.Add(p1).Value = addid.Text;
            SqlParameter p2 = new SqlParameter("@empName", SqlDbType.VarChar);
            cmd.Parameters.Add(p2).Value = addname.Text;
            SqlParameter p3 = new SqlParameter("@empGender", SqlDbType.VarChar);
            string Gender = radioButton1.Checked ? "Male" : "Female";
            cmd.Parameters.AddWithValue("@empGender", Gender);
            SqlParameter p4 = new SqlParameter("@emAge", SqlDbType.VarChar);
            cmd.Parameters.Add(p4).Value = addage.Text;
            SqlParameter p5 = new SqlParameter("@empDep", SqlDbType.VarChar);
            cmd.Parameters.Add(p5).Value = adddep.Text;
            SqlParameter p6 = new SqlParameter("@empPhone", SqlDbType.VarChar);
            cmd.Parameters.Add(p6).Value = addmob.Text;
            SqlParameter p7 = new SqlParameter("@empAddr", SqlDbType.VarChar);
            cmd.Parameters.Add(p7).Value = addaddrr.Text;
            SqlParameter p8 = new SqlParameter("@empsalary", SqlDbType.VarChar);
            cmd.Parameters.Add(p8).Value = addrole.Text;

            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                MessageBox.Show("Employee Details updated Successfully");

            }
            else
            {
                MessageBox.Show("Employee Dedails update Failed");
                conn.Close();
            }









            conn.Close();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap b = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(b, new Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));
            e.Graphics.DrawImage(b, 120, 120);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();


            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                addid.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                addname.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                addage.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                adddep.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                addmob.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
                addaddrr.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();
                addrole.Text = dataGridView1.SelectedRows[0].Cells[7].Value.ToString();

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            salary sal = new salary();
                sal.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            EmpPayroll empPayroll = new EmpPayroll();
            empPayroll.Show();
            this.Hide();

        }
    }
    }

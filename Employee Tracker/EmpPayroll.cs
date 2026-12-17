using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Employee_Tracker
{
    public partial class EmpPayroll : Form
    {
        public string Gender;
        public EmpPayroll()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            file.Filter = "Image Files | *.jpg;*.jpeg;*.png;*.bmp;*.gif";
            file.Title = "Select an Employee Image ";

            if(file.ShowDialog()==DialogResult.OK)
            {
                string filePath = file.FileName;
                emppayrollpicture.Image = Image.FromFile(filePath);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            PayrollPrint p = new PayrollPrint();
            if(guna2RadioButton1.Checked)
            {
                Gender = "Male";
            }
            else if (guna2RadioButton2.Checked)
                    {
                Gender = "Female";
            }
            
            p.img = emppayrollpicture.Image;
            p.Name = guna2TextBox1.Text;
            if(guna2ComboBox1.SelectedIndex==-1)
            {
                p.Department = "";
            }
            else { 
            p.Department = guna2ComboBox1.SelectedItem.ToString();
            }
            p.salary = guna2TextBox3.Text;
            p.Bonous = guna2TextBox2.Text;
            p.Total = guna2TextBox4.Text;
            p.gender = Gender;
            p.Show();

        }

        private void EmpPayroll_Load(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
            if(guna2TextBox2.Text.Length>0)
            {
                guna2TextBox4.Text = (Convert.ToInt64(guna2TextBox3.Text) + Convert.ToInt64(guna2TextBox2.Text)).ToString();
            }
        }
    }
}

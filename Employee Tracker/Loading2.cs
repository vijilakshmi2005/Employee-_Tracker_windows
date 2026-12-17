using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_Tracker
{
    public partial class Loading2 : Form
    {
        public Loading2()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(CircleProgressBar1.Value<100)
            {
                CircleProgressBar1.Value += 1;
                label1.Text = CircleProgressBar1.Value.ToString();


            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Loading Completed");
                Form1 f = new Form1();
                f.Show();
                this.Hide();
            }
        }

        private void CircleProgressBar1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Loading2_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_Tracker
{
    public partial class PayrollPrint : Form
    {
       public string date,Name,Department,salary,Bonous,Total,gender;

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Print(this.Panel1);
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Rectangle pagearea = e.PageBounds;
          //  e.Graphics.DrawImage(bm,(pagearea.Width / 1) - (this.Panel1.Width), (this.Location.Y));
           /*- (this.Panel1.Width), (this.Location.Y));*/
            int x = (pagearea.Width - bm.Width) / 2;
            int y = 40;
            e.Graphics.DrawImage(bm, x, y);
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public Image img=null;
        public PayrollPrint()
        {
            InitializeComponent();
            date = DateTime.Now.ToString();
        }
        private void Print(Panel a)
        {
            PrinterSettings P = new PrinterSettings();
            Panel panel1= a;
             bm = new Bitmap(a.Width, a.Height);
            a.DrawToBitmap(bm, new Rectangle(0, 0, a.Width, a.Height));
            printPreviewDialog1.Document = printDocument1;
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            printPreviewDialog1.ShowDialog();

            

        }
        private Bitmap bm;


        private void PayrollPrint_Load(object sender, EventArgs e)
        {
            Printdate.Text = date;
            printimage.Image = img;

            printname.Text = Name;
            printDept.Text = Department;
            printSalary.Text = salary;
            printbonus.Text = Bonous;
            printTotal.Text = Total;
            printgender.Text = gender;

        }
    }
}

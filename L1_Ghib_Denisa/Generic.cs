using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L1_Ghib_Denisa
{
    public partial class Generic : Form
    {
        public Generic()
        {
            InitializeComponent();
        }

        private void Generic_MouseClick(object sender, MouseEventArgs e)
        {
        //    this.Visible = false;
        //    Form1 x = new Form1();
        //    x.ShowDialog();
        }

        private void start_Click(object sender, EventArgs e)
        {
            
        }

        private void start_Click_1(object sender, EventArgs e)
        {
            this.Visible = false;
            Form1 x = new Form1();
            x.ShowDialog();
        }

        private void f1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form1 x = new Form1();
            x.ShowDialog();
        }

        private void f2_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form2 x = new Form2();
            x.ShowDialog();
        }

        private void f3_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form3 x = new Form3();
            x.ShowDialog();
        }

    }
}

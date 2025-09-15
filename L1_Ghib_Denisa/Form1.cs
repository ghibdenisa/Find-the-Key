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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            usa.Visible = false;
            
        }

        bool st = false, dr = false, jump = false, cheie = false;
        int viteza = 5, j = 10, f, scor = 0, c = 10;
        int vieti;
        int v_m1 = 3;
        int v_wall = 2;


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click_1(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            wall.Top = wall.Top + v_wall;
            if (wall.Top < 160)
                v_wall = v_wall * (-1);
            if (wall.Top > 370)
                v_wall = v_wall * (-1);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) st = true;
            if (e.KeyCode == Keys.Right) dr = true;
            if (e.KeyCode == Keys.Space) jump = true;
            if (e.KeyCode == Keys.Escape) Application.Exit();
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) st = false;
            if (e.KeyCode == Keys.Right) dr = false;
            if (e.KeyCode == Keys.Space) jump = false;
        }

        void Vieti()
        {
            if (vieti == 1) 
            {
                i1.Visible = false;
            }
            if (vieti == 2)
            {
                i2.Visible = false;
            }
            if (vieti == 3)
            {
                i1.Visible = false;
                p.Visible = false;
                timer1.Stop();
                timer2.Stop();
                this.Visible = false;
                pierdut x = new pierdut();
                x.ShowDialog();
            }
        }

        void Update()
        {
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "monstri")
                {
                    if (p.Bounds.IntersectsWith(x.Bounds)) 
                    {
                        p.Left = p.Left - 50;
                        vieti += 1;
                        Vieti();
                    }

                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            txtscor.Text = "Bani culeși: " + scor + "/10";
            Update();

            m1.Top = m1.Top + v_m1;
            if (m1.Top < 70)
                v_m1 = v_m1 * (-1);
            if (m1.Top > 190)
                v_m1 = v_m1 * (-1);

            if (st)
            {
                if (p.Left > 0)
                    p.Left = p.Left - viteza;
                else
                    p.Left = p.Left + 10;
            }
            if (dr)
            {
                if (p.Left < this.Width - p.Width - 15)
                    p.Left = p.Left + viteza;
                else
                    p.Left = p.Left - 10;
            }
            if (jump)
            {
                p.Top -= 5;
                f = 3;
            }
            if(!jump)
            {
                p.Top += 7;

            }

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "ziduri")
                {
                    if(p.Bounds.IntersectsWith(x.Bounds) && !jump)
                    {
                        p.Top = x.Top - p.Height;
                        f = 0;
                        
                    }
                    if (!p.Bounds.IntersectsWith(x.Bounds) && dr || st)
                    {
                        f = 3;
                    }
                    if(p.Bounds.IntersectsWith(x.Bounds) && jump)
                    {
                        p.Top = x.Top + p.Height;
                        jump = false;
                    }
                    
                }
                
                if (x is PictureBox && (string)x.Tag == "banuti") 
                {
                    if (p.Bounds.IntersectsWith(x.Bounds) && x.Visible == true)
                    {
                        x.Visible = false;
                        scor++;
                    }
                }

                if (scor == 10)
                    usa.Visible = true;

                if(x is PictureBox && (string)x.Tag=="iedera")
                {
                    if (p.Bounds.IntersectsWith(x.Bounds))
                        x.Visible = false;
                }
            }

            if (p.Bounds.IntersectsWith(chei.Bounds))
            {
                chei.Visible = false;
                cheie = true;
            }

            if (p.Bounds.IntersectsWith(usa.Bounds) && cheie && scor >= 10)
            {
                usa.Image = Properties.Resources.usa_inchisa;
                timer1.Stop();
                timer2.Stop();
                this.Visible = false;
                Form2 x = new Form2();
                x.ShowDialog();
            }


        }

        private void RestartGame()
        {
            Form1 newWindow = new Form1();
            newWindow.Show();
            this.Hide();
        }

    }
}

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
    public partial class Form3 : Form
    {
        bool st = false, dr = false, jump = false, cheie = false;
        int viteza = 5, f, scor = 0, fundal = 8;
        int vieti;
        int v_m1 = 3;
        int v_wall = 2;
        int v_2 = 2, v1 = 4, v2 = 4, v3 = 3, v4 = 3, v5 = 3, v6 = 2;
        Image Image;

        public Form3()
        {
            InitializeComponent();
            usa.Visible = false;
            timer3.Interval = 2000;
        }

        private void Form3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) st = false;
            if (e.KeyCode == Keys.Right) dr = false;
            if (e.KeyCode == Keys.Space) jump = false;
        }

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) st = true;
            if (e.KeyCode == Keys.Right) dr = true;
            if (e.KeyCode == Keys.Space) jump = true; 
            if (e.KeyCode == Keys.Escape) Application.Exit();
        }

        void Vieti()
        {
            if (vieti == 1)
                i1.Visible = false;

            if (vieti == 2)
                i2.Visible = false;

            if (vieti == 3)
            {
                i3.Visible = false;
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
                if (x is PictureBox && ((string)x.Tag == "monstri" || (string)x.Tag == "flacara"))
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

        void flacara()
        {
            PictureBox f = new PictureBox();
            f.Size = new System.Drawing.Size(35, 18);
            f.SizeMode = PictureBoxSizeMode.StretchImage;
            f.Image = Properties.Resources.fireball;
            f.BackColor = System.Drawing.Color.Transparent;
            f.Tag = "flacara";
            f.Top = d1.Top + 53;
            f.Left = d1.Left + 70;
            this.Controls.Add(f);

            PictureBox f1 = new PictureBox();
            f1.Size = new System.Drawing.Size(35, 18);
            f1.SizeMode = PictureBoxSizeMode.StretchImage;
            f1.Image = Properties.Resources.fireball;
            f1.BackColor = System.Drawing.Color.Transparent;
            f1.Tag = "flacara";
            f1.Top = d2.Top + 53;
            f1.Left = d2.Left + 70;
            this.Controls.Add(f1);
        }
        void fmiscare()
        {
            foreach(Control x in this.Controls)
            {
                if(x is PictureBox && x.Tag=="flacara")
                    x.Left += 20;
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            flacara();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Start();
            txtscor.Text = "Bani culeși: " + scor + "/20";
            Update();
            fmiscare();

            g2.Top = g2.Top + v_2;
            if (g2.Top < -70 || g2.Top > -18)
                v_2 = -v_2;

            d2.Top += v3;
            if (d2.Top < 30 || d2.Top > 160)
                v3 = -v3;

            gandac.Top += v6;
            if (gandac.Top < -70 || gandac.Top > -20)
                v6 = -v6;

            m1.Top = m1.Top + v_m1;
            if (m1.Top < 325 || m1.Top > 380)
                v_m1 = -v_m1;

            if (st)
            {
                if (p.Left > 0)
                    p.Left = p.Left - viteza;
                else
                    p.Left = p.Left + 10;

                if (bg.Left < 0)
                {
                    bg.Left += fundal;
                    MiscareElemente("fata");
                }
            }
            if (dr)
            {
                if (p.Left < this.Width - p.Width - 15)
                    p.Left = p.Left + viteza;
                else
                    p.Left = p.Left - 10;

                if (bg.Left > -1250)
                {
                    bg.Left -= fundal;
                    MiscareElemente("spate");
                }
            }

            if (jump)
            {
                p.Top -= 5;
                f = 3;
            }

            if (!jump)
                p.Top += 7;

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "ziduri")
                {
                    if (p.Bounds.IntersectsWith(x.Bounds) && !jump)
                    {
                        p.Top = x.Top - p.Height;
                        f = 0;

                    }
                    if (!p.Bounds.IntersectsWith(x.Bounds) && dr || st)
                        f = 3;

                    if (p.Bounds.IntersectsWith(x.Bounds) && jump)
                    {
                        p.Top = x.Top + p.Height;
                        jump = false;
                    }

                    if (p.Top < 5)
                        p.Top += 3;

                    foreach (Control y in this.Controls)
                    {
                        if(y is PictureBox && (y.Tag=="flacara"))
                            if(y.Bounds.IntersectsWith(x.Bounds))
                                this.Controls.Remove(y);
                    }
                }

                if (x is PictureBox && (string)x.Tag == "banuti")
                    if (p.Bounds.IntersectsWith(x.Bounds) && x.Visible == true)
                    {
                        x.Visible = false;
                        scor++;
                    }

                if (scor == 20)
                    usa.Visible = true;

                if(x is PictureBox && (x.Tag=="usa" || x.Tag=="monstri" || x.Tag=="banuti"))
                    foreach (Control y in this.Controls)
                    {
                        if (y is PictureBox && (y.Tag == "flacara"))
                            if (y.Bounds.IntersectsWith(x.Bounds))
                                this.Controls.Remove(y);
                    }

                if (x is PictureBox && (string)x.Tag == "iedera")
                    if (p.Bounds.IntersectsWith(x.Bounds))
                        x.Visible = false;
            }

            if (p.Bounds.IntersectsWith(chei.Bounds))
            {
                chei.Visible = false;
                cheie = true;
            }

            if (p.Bounds.IntersectsWith(usa.Bounds) && cheie && scor >= 20)
            {
                usa.Image = Properties.Resources.usa_inchisa;
                timer1.Stop();
                timer2.Stop();
                this.Visible = false;
                castigator x = new castigator();
                x.ShowDialog();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            g1.Top = g1.Top + v_wall;
            if (g1.Top < -70 || g1.Top > -20)
                v_wall = -v_wall;

            d1.Top += v2;
            if (d1.Top > 248 || d1.Top < 120) 
                v2 = -v2;

            wall2.Left += v1;
            if (wall2.Left < l2.Left +5 || wall2.Left + wall2.Width > l2.Left + l2.Width -5)
                v1 = -v1;

            rock1.Left += v4;
            if (rock1.Left < lungime.Left - 90 || rock1.Left + rock1.Width > lungime.Left + lungime.Width)
            {
                v4 = -v4;
                Image = rock1.Image;
                Image.RotateFlip(RotateFlipType.Rotate180FlipY);
                rock1.Image = Image;
            }

            rock2.Left += v5;
            if (rock2.Left < lungime.Left - 150 || rock2.Left + rock2.Width > lungime.Left + lungime.Width - 60)
            {
                v5 = -v5;
                Image = rock2.Image;
                Image.RotateFlip(RotateFlipType.Rotate180FlipY);
                rock2.Image = Image;
            }
        }

        private void RestartGame()
        {
            Form3 newWindow = new Form3();
            newWindow.Show();
            this.Hide();
        }

        private void MiscareElemente(string directie)
        {
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "paianjen" || x is PictureBox && (string)x.Tag == "ziduri" || x is PictureBox && (string)x.Tag == "chei" || x is PictureBox && (string)x.Tag == "monstri" || x is PictureBox && (string)x.Tag == "iedera" || x is PictureBox && (string)x.Tag == "banuti" || x is PictureBox && (string)x.Tag == "usa" || x is PictureBox && (string)x.Tag == "ajutor")
                {
                    if (directie == "spate")
                        x.Left -= fundal;

                    if (directie == "fata")
                        x.Left += fundal;
                }
            }
        }
    }
}

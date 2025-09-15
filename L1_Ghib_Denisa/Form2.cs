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
    public partial class Form2 : Form
    {

        bool st = false, dr = false, jump = false, cheie = false;
        int viteza = 5, f, scor = 0, fundal = 8;
        int vieti;
        int v_m1 = 3;
        int v_wall = 2;
        int v_2 = 2, v2 = 3, v4 = 3, v5 = 3, v6 = 1;
        Image Image;

        public Form2()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            usa.Visible = false;
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) st = true;
            if (e.KeyCode == Keys.Right) dr = true;
            if (e.KeyCode == Keys.Space) jump = true;
            if (e.KeyCode == Keys.Escape) Application.Exit();
        }

        private void Form2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) st = false;
            if (e.KeyCode == Keys.Right) dr = false;
            if (e.KeyCode == Keys.Space) jump = false;
        }

        void Vieti()
        {
            if (vieti == 1)
                i1.Visible = false;

            if (vieti == 2)
                i2.Visible = false;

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
            txtscor.Text = "Bani culeși: " + scor + "/20";
            Update();

            gemene2.Top = gemene2.Top + v_2;
            if (gemene2.Top < 230 || gemene2.Top > 314)
                v_2 = -v_2;

            gandac.Top -= v6;
            if (gandac.Top < -75 || gandac.Top > 1)
                v6 = -v6;

            m1.Top = m1.Top + v_m1;
            if (m1.Top < 37 || m1.Top > 150)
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

                if (bg.Left > -650)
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
                }

                if (x is PictureBox && (string)x.Tag == "banuti")
                    if (p.Bounds.IntersectsWith(x.Bounds) && x.Visible == true)
                    {
                        x.Visible = false;
                        scor++;
                    }

                if (scor == 20)
                    usa.Visible = true;

                if (x is PictureBox && (string)x.Tag == "iedera")
                    if (p.Bounds.IntersectsWith(x.Bounds))
                        x.Visible = false;
            }

            if (p.Bounds.IntersectsWith(chei.Bounds))
            {
                chei.Visible = false;
                cheie = true;
            }

            if (p.Bounds.IntersectsWith(usa.Bounds) && cheie && scor>=20)
            {
                usa.Image = Properties.Resources.usa_inchisa;
                timer1.Stop();
                timer2.Stop();
                this.Visible = false;
                Form3 x = new Form3();
                x.ShowDialog();
            }
        }


        private void timer2_Tick(object sender, EventArgs e)
        {
            gemene1.Top = gemene1.Top + v_wall;
            if (gemene1.Top < 161 || gemene1.Top > 230)
                v_wall = -v_wall;

            wall2.Left -= v2;
            if (wall2.Left < lungime.Left || wall2.Left + wall2.Width > lungime.Left + lungime.Width)
                v2 = -v2;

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
            Form2 newWindow = new Form2();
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

        private void gemene1_Click(object sender, EventArgs e)
        {

        }
    }
}

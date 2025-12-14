using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form2 : Form
    {
        int sayac = 3;
        Random r = new Random();
        int oyuncu1 = 0;
        int oyuncu2 = 0;
        int say = 1; // GOL label süresi için
        int sayI = 1;
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            solduvar.BackColor = Color.Black;
            this.ControlBox = false;
            timer5.Start();
            label5.Text = sayac.ToString();

            labelGol.Visible = false;
            timerGol.Interval = 1000; // 1 saniye
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Form1 frm1 = new Form1();
                frm1.Show();
                this.Hide();
            }

            int X_raketsol = raketsol.Location.X;
            int Y_raketsol = raketsol.Location.Y;
            int X_raketsag = raketsag.Location.X;
            int Y_raketsag = raketsag.Location.Y;

            if (e.KeyCode == Keys.W && ustduvar.Bottom <= raketsol.Top)
                raketsol.Location = new Point(X_raketsol, Y_raketsol - 27);

            if (e.KeyCode == Keys.S && altduvar.Top >= raketsol.Bottom)
                raketsol.Location = new Point(X_raketsol, Y_raketsol + 27);

            if (e.KeyCode == Keys.Up && ustduvar.Bottom <= raketsag.Top)
                raketsag.Location = new Point(X_raketsag, Y_raketsag - 27);

            if (e.KeyCode == Keys.Down && altduvar.Top >= raketsag.Bottom)
                raketsag.Location = new Point(X_raketsag, Y_raketsag + 27);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int hrkt = r.Next(10, 20);
            ball.Left += hrkt;

            if (raketsag.Bottom >= ball.Top &&
                raketsag.Top <= ball.Bottom &&
                raketsag.Right >= ball.Left &&
                raketsag.Left <= ball.Right)
            {
                timer1.Enabled = false;
                timer2.Enabled = true;
            }

            // SAĞ DUVAR → SAĞ TARAF GOL YEDİ
            if (ball.Right >= sagduvar.Left)
            {
                // ---- GOL LABEL KISMI (ÇALIŞAN HALİ) ----
                timerGol.Stop();
                say = 1;
                labelGol.Text = "GOOOL";
                labelGol.Visible = true;
                timerGol.Start();
                // ---------------------------------------

                timer1.Enabled = false;
                timer3.Enabled = false;
                timer4.Enabled = false;

                ball.Location = new Point(516, 252);

                oyuncu2++;
                label2.Text = oyuncu2.ToString();

                timer2.Enabled = true;
                timer3.Enabled = true;
                if (oyuncu2 == 5)
                {
                    ball.Location = new Point(516, 252);
                    timer1.Stop();
                    timer2.Stop();
                    timer3.Stop();
                    timer4.Stop();
                    MessageBox.Show("KIRMIZI KRAL MALESEF KAZANDI");

                }
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            // bu git öğrenmek için bir yorum satırı
            int hrkt = r.Next(10, 20);
            ball.Left -= hrkt;

            if (ball.Left <= raketsol.Right &&
                ball.Bottom >= raketsol.Top &&
                ball.Top <= raketsol.Bottom)
            {
                timer2.Enabled = false;
                timer1.Enabled = true;
            }

            if (ball.Left <= solduvar.Right)
            {
                // ---- GOL LABEL KISMI (ÇALIŞAN HALİ) ----
                timer6.Stop();
                sayI = 1;
                labelGol.Text = "GOOOL";
                labelGol.Visible = true;
                timer6.Start();
                // ---------------------------------------
                timer2.Enabled = false;
                timer3.Enabled = false;
                timer4.Enabled = false;

                ball.Location = new Point(516, 252);

                oyuncu1++;
                label3.Text = oyuncu1.ToString();
                timer1.Enabled = true;
                timer3.Enabled = true;
                if (oyuncu1 ==5)
                {
                    ball.Location = new Point(516, 252);
                    timer1.Stop();
                    timer2.Stop();
                    timer3.Stop();
                    timer4.Stop();
                    MessageBox.Show("ADAMIN DİBİ MAVİ KRAL KAZNDI HERZAMANKİ GİBİ");

                }
               
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            int hrkt = r.Next(10, 20);
            ball.Top -= hrkt;

            if (ustduvar.Bottom >= ball.Top)
            {
                timer4.Enabled = true;
                timer3.Enabled = false;
            }
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            int hrkt = r.Next(10, 20);
            ball.Top += hrkt;

            if (altduvar.Top <= ball.Bottom)
            {
                timer3.Enabled = true;
                timer4.Enabled = false;
            }
        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            sayac--;
            label5.Text = sayac.ToString();

            if (sayac == 0)
            {
                timer5.Stop();
                label5.Visible = false;
                timer1.Start();
                timer3.Start();
            }
        }

        // 🔥 GOL TIMER – 1 SANİYE SONRA KAPANIR
        private void timerGol_Tick(object sender, EventArgs e)
        {
            say--;

            if (say == 0)
            {
                labelGol.Visible = false;
                timerGol.Stop();
            }
        }

        private void timer6_Tick(object sender, EventArgs e)
        {
            sayI--;

            if (sayI == 0)
            {
                labelGol.Visible = false;
                timerGol.Stop();
            }
        }

        private void ustduvar_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void raketsag_Click(object sender, EventArgs e)
        {
        }

        private void labelGol_Click(object sender, EventArgs e)
        {
        }

    }
}
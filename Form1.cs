
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Stargame
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int vaxt = 30;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;

            lblXal.Text = "Xal: 0";
            lblVaxt.Text = "Vaxt: 30";

            btnBasla.Enabled = false;
            btnUlduz.Visible = true;

            UlduzYeri();

            timer1.Start();
            timer2.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            lblVaxt.Text = "Vaxt: " + vaxt;

            if (vaxt == 0)
            {
                timer1.Stop();
                timer2.Stop();

                btnUlduz.Visible = false;
                btnBasla.Enabled = true;

                MessageBox.Show("Oyun bitdi!\nTopladığınız xal: " + xal,
                    "Nəticə");
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            UlduzYeri();
        }

        private void btnUlduz_Click(object sender, EventArgs e)
        {
            xal++;
            lblXal.Text = "Xal: " + xal;

            UlduzYeri();
        }

        private void UlduzYeri()
        {
            int x = rnd.Next(0, panel1.Width - btnUlduz.Width);
            int y = rnd.Next(0, panel1.Height - btnUlduz.Height);

            btnUlduz.Location = new Point(x, y);
        }
    }
}

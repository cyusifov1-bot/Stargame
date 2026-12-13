
namespace Stargame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnBasla;
        private System.Windows.Forms.Button btnUlduz;
        private System.Windows.Forms.Label lblXal;
        private System.Windows.Forms.Label lblVaxt;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.btnBasla = new System.Windows.Forms.Button();
            this.btnUlduz = new System.Windows.Forms.Button();
            this.lblXal = new System.Windows.Forms.Label();
            this.lblVaxt = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);

            this.panel1.SuspendLayout();
            this.SuspendLayout();

          
            this.Text = "Ulduz toplama";
            this.ClientSize = new System.Drawing.Size(820, 670);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            
            this.btnBasla.Location = new System.Drawing.Point(18, 14);
            this.btnBasla.Size = new System.Drawing.Size(150, 50);
            this.btnBasla.Text = "Başla";
            this.btnBasla.Font = new System.Drawing.Font("Arial", 14);
            this.btnBasla.Click += new System.EventHandler(this.btnBasla_Click);

            
            this.lblXal.Location = new System.Drawing.Point(205, 24);
            this.lblXal.Size = new System.Drawing.Size(150, 35);
            this.lblXal.Text = "Xal: 0";
            this.lblXal.Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold);

            
            this.lblVaxt.Location = new System.Drawing.Point(620, 24);
            this.lblVaxt.Size = new System.Drawing.Size(170, 35);
            this.lblVaxt.Text = "Vaxt: 30";
            this.lblVaxt.Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold);

            
            this.panel1.Location = new System.Drawing.Point(2, 80);
            this.panel1.Size = new System.Drawing.Size(816, 588);
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;

            
            this.btnUlduz.Location = new System.Drawing.Point(370, 250);
            this.btnUlduz.Size = new System.Drawing.Size(76, 76);
            this.btnUlduz.Text = "★";
            this.btnUlduz.Font = new System.Drawing.Font("Arial", 30);
            this.btnUlduz.ForeColor = System.Drawing.Color.Orange;
            this.btnUlduz.BackColor = System.Drawing.Color.LightGray;
            this.btnUlduz.Visible = false;
            this.btnUlduz.Click += new System.EventHandler(this.btnUlduz_Click);

            
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);

            
            this.timer2.Interval = 800;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);

            
            this.panel1.Controls.Add(this.btnUlduz);

            this.Controls.Add(this.btnBasla);
            this.Controls.Add(this.lblXal);
            this.Controls.Add(this.lblVaxt);
            this.Controls.Add(this.panel1);

            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}

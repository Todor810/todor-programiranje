namespace Viktor
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int score = 0;
        bool pogodjen = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = false;
            score = 0;
            label3.Text = "0";

            progressBar1.Value = 3;

            pictureBox1.Visible = false;

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pogodjen = false;

            int x = rnd.Next(0, this.ClientSize.Width - pictureBox1.Width);
            int y = rnd.Next(80, this.ClientSize.Height - pictureBox1.Height);

            pictureBox1.Location = new Point(x, y);

            pictureBox1.Visible = true;

            timer2.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;

            if (pogodjen == false)
            {
                progressBar1.PerformStep();
            }

            timer2.Stop();

            if (progressBar1.Value == 0)
            {
                timer1.Stop();
                timer2.Stop();
                pictureBox2.Visible = true;
                pictureBox1.Visible = true;
                pictureBox1.Location = new Point(290, 300);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            score++;

            label3.Text = score.ToString();

            pogodjen = true;

            pictureBox1.Visible = false;

            timer2.Stop();
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Visible == true)
            {
                progressBar1.PerformStep();
            }

            if (progressBar1.Value == 0)
            {
                timer1.Stop();
                timer2.Stop();
                pictureBox2.Visible = true;
                pictureBox1.Visible = true;
                pictureBox1.Location = new Point(290, 300);
            }
        }
    
    }
}

namespace WinFormsApp19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            Color renk = Color.FromArgb(
                rnd.Next(255),
                rnd.Next(255),
                rnd.Next(255)
            );
            this.BackColor = renk;
            string rgbKod = $"RGB({renk.R}, {renk.G}, {renk.B})";
            label1.Text = rgbKod;
        }
    }
}
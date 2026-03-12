namespace SayiToplama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            double sayi1 = Double.Parse(textBox1.Text);
            double sayi2 = Double.Parse(textBox2.Text);
            double toplam = sayi1 + sayi2;

            textBox3.Text = toplam.ToString();
        }
    }
}

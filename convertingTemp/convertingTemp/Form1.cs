namespace convertingTemp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double temp;
            if (!double.TryParse(textBox1.Text, out temp))
            {
                MessageBox.Show("enter a valid number to complete the conversion");
                return;
            }

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("select a conversion type");
                return;
            }
            double res;
            if (comboBox1.SelectedIndex == 0)
            {
                res = (temp * 9 / 5) + 32;
                label2.Text = $"{res:F2} Fahrenheit";
            }
            else
            {
                res = (temp - 32) * 5 / 9;
                label2.Text = $"{res:F2} Celsius";
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
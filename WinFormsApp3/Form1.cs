using System.Security.Cryptography.Xml;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            progressBar1.Minimum = 10;
            progressBar1.Maximum = 40;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double height) && double.TryParse(textBox2.Text, out double weight))
            {
                double bmi = weight / (height * height);
                label3.Text = $"BMI: {bmi:F2} - {CalculateBmiCategory(bmi)}";
                CalculateBmiBar(bmi);
            }
            else
            {
                MessageBox.Show("Podaj dane", "blad", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string CalculateBmiCategory(double bmi)
        {
            if (bmi < 18)
                return "niedowaga";
            else if (bmi < 24.9)
                return "waga poprawna";
            else if (bmi < 29.9)
                return "nadwaga";
            else
                return "otylosc";
        }

        private void CalculateBmiBar(double bmi)
        {
            if(bmi <= 10)
            {
                progressBar1.Value = 10;
            }
            else if (bmi <= 20)
            {
                progressBar1.Value = 20;
            }
            else if (bmi <= 30)
            {
                progressBar1.Value = 30;
            }
            else
            {
                progressBar1.Value = 40;
            }
        }
    }
}

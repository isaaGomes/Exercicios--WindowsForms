namespace Exercicio1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double celsius;
            double Fahrenheit;

            celsius = Convert.ToDouble(txtCelsius.Text);
            Fahrenheit = (celsius * 9 / 5) + 32;
            lblResultado.Text = Fahrenheit.ToString() + " °F";
        }
    }
}

namespace Q2_ConversorDolarReal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double dolares;
            double cotacao;
            double resultado;

            cotacao = Convert.ToDouble(txtCotacao.Text);
            dolares = Convert.ToDouble(txtDolares.Text);

            resultado = cotacao * dolares;

            lblResultado.Text = "R$" + resultado.ToString();
        }
    }
}

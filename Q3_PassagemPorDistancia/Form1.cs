using System.Diagnostics.Eventing.Reader;

namespace Q3_PassagemPorDistancia
{
    public partial class Passagem : Form
    {
        public Passagem()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double distancia;
            double preco;

            distancia = Convert.ToDouble(txtDistancia.Text);

            if(distancia <= 200)
            {
                preco = distancia * 0.50;
            }
            else
            {
                preco = distancia * 0.45;
            }

            lblResultado.Text = "R$ " + preco.ToString();
        
        
        }  

    }
}

namespace Q5_CadastroSimples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        Repositorio repo = new Repositorio();

        private void lstPessoas_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            Pessoa p = new Pessoa();

            p.Nome = txtNome.Text;
            p.Idade = Convert.ToInt32(txtIdade.Text);

            repo.pessoas.Add(p);

            lstPessoas.Items.Add(p.Nome + " - " + p.Idade);
        }
    }
}

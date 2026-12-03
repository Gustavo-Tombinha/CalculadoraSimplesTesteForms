namespace CalculadoraSimples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lbltitulo_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            int valor1 = int.Parse(txtValor1.Text);
            int valor2 = int.Parse(txtValor2.Text);
            int soma = valor1 + valor2;

            lblResultado.Text = soma.ToString();

        }

        private void btnSubtrair_Click(object sender, EventArgs e)
        {
            int valor1 = int.Parse(txtValor1.Text);
            int valor2 = int.Parse(txtValor2.Text);
            int subtrair = valor1 - valor2;

            lblResultado.Text = subtrair.ToString();
        }

        private void BtnDividir_Click(object sender, EventArgs e)
        {
            int valor1 = int.Parse(txtValor1.Text);
            int valor2 = int.Parse(txtValor2.Text);
            int dividir = valor1 % valor2;

            lblResultado.Text = dividir.ToString();
        }

        private void Bnt4_Click(object sender, EventArgs e)
        {
            int valor1 = int.Parse(txtValor1.Text);
            int valor2 = int.Parse(txtValor2.Text);
            int multiplica = valor1 * valor2;

            lblResultado.Text = multiplica.ToString();
        }
    }
}

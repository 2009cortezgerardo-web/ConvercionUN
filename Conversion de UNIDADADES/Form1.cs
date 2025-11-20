using System;
using System.Drawing;
using System.Windows.Forms;

namespace Conversion_de_UNIDADADES
{
    public partial class Form1 : Form
    {

        private const double TIPO_CAMBIO = 18.5;
    
        public Form1()
        {
            InitializeComponent();
            ConfigurarInterfaz();
        }
        private void ConfigurarInterfaz()
        {
            this.BackColor = Color.Aquamarine;
            this.Text = "Conversion de Unidades";
            
        }

        private void btnConvertirMoneda_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDolares.Text, out double dolares))
            {
                double pesos = dolares * TIPO_CAMBIO;
                txtPesos.Text = pesos.ToString("F2");

            }
            else
            {
                MessageBox.Show("Ingrese un valor numerioco valido en Dolares");
            }
            if (string.IsNullOrWhiteSpace(txtDolares.Text))
            {
                MessageBox.Show("El campo Dolares esta vacio.");
                return;
            }

        }

        private void btnConvertirTemp_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtFahrenheit.Text, out double fahrenheit))
            {
                double celsius = (fahrenheit - 32 * 5 / 9);
                txtCelsius.Text = celsius.ToString("F2");
            }
            else
            {
                MessageBox.Show("ingreseun valor numerico valido en fahrenheit");
            }
            if (string.IsNullOrWhiteSpace(txtFahrenheit.Text))
            {
                MessageBox.Show("El campo Fahrenheit esta vacio.");
                return;
            }

        }
    }
}


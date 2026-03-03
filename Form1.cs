using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class principal : Form
    {
        float numero1, numero2, resultado;
        string operacao = "";
        public principal()
        {
            InitializeComponent();
        }

        private void Calculadora_Load(object sender, EventArgs e)
        {

        }

        private void txtNumero1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSoma_Click(object sender, EventArgs e)
        {
            operacao = btnSoma.Text;

        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            operacao = btnSubtracao.Text;
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            operacao = btnMultiplicacao.Text;
        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            operacao = btnDivisao.Text;
        }

        private void txtNumero2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnResultado_Click(object sender, EventArgs e)
        {
            // ter o valor do numero 1
            numero1 = float.Parse(txtNumero1.Text);
            // ter o valor do numero 2
            numero2 = float.Parse(txtNumero2.Text);
            // ter a operação

            // gerar o resultado
            switch (operacao)
            {
                case "+":

                    resultado = numero1 + numero2;
                    break;
                    case "-":
                    resultado = numero1 - numero2;
                    break;
                    case "*":
                    resultado = numero1 * numero2;
                    break;
                    case "/":
                    resultado = numero1 / numero2;
                    break;

            }
            //mostrar o resultado
            txtResultado.Text = resultado.ToString();
        }

        private void txtResultado_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraSimples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txbEntrada_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void lblcalculo_Click(object sender, EventArgs e)
        {
            double n1 = double.Parse(txbn1.Text);
            double n2 = double.Parse(txbn2.Text);
            double resultado = 0;

            if (cmboperacao.Text == "Adição")
            {
                resultado = n1 + n2;
            }
            else if (cmboperacao.Text == "Subtração")
            {
                resultado = n1 - n2;
            }
            else if (cmboperacao.Text == "Multiplicação")
            {
                resultado = n1 * n2;
            }
            else if (cmboperacao.Text == "Divisão")
            {
                resultado = n1 / n2;
            }
            else
            {
                MessageBox.Show("opçao invalida");

            }
            lblresultado.Text = resultado.ToString();
        }
    }
}

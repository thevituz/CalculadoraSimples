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

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validação dos campos:
            // Verificar se o primeiro campo está vazio:
            if(txbN1.Text == "")
            {
                MessageBox.Show("Preencha o número 1!", "Erro!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }else if(txbN2.Text == "")
            {
                MessageBox.Show("Preencha o número 2!", "Erro!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }else if(cmbOperacao.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione uma operação!", "Erro!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                double n1 = double.Parse(txbN1.Text);
                double n2 = double.Parse(txbN2.Text);
                double resultado = 0;

                if (cmbOperacao.Text == "Adição")
                {
                    resultado = n1 + n2;
                }
                else if (cmbOperacao.Text == "Subtração")
                {
                    resultado = n1 - n2;
                }
                else if (cmbOperacao.Text == "Multiplicação")
                {
                    resultado = n1 * n2;
                }
                else if (cmbOperacao.Text == "Divisão")
                {
                    if(n2 != 0)
                    {
                        resultado = n1 / n2;
                    }
                    else
                    {
                        MessageBox.Show("Impossível dividir por zero!", "Erro!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    
                }
                else
                {
                    MessageBox.Show("Opção inválida!");
                }
                // Mostrar o resultado: 
                lblResultado.Text = resultado.ToString();
            }
        }
    }
}

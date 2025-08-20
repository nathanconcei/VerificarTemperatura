using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace VerificarTemperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerificarClima_Click(object sender, EventArgs e)
        {
            // Verificar se o campo está vazio
            if (txbGraus.Text == "")
            {
                MessageBox.Show("Digite o campo graus!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Pegas os valores da interface (Form:)
                double graus = double.Parse(txbGraus.Text);

                // Verificar se o usuario tem menos de 16 anos:
                if (graus < 15)
                {
                    // Mudar a imagem:
                    pibResultado.Image = Properties.Resources.snow;
                    lblDateTimeNow.Text = DateTime.Now.ToString("dd MMMM yyyy");
                }
                else if (graus <= 30) 
                {
                    // Mudar a imagem:
                    pibResultado.Image = Properties.Resources.pleasant;
                    lblDateTimeNow.Text = DateTime.Now.ToString("dd MMMM yyyy");
                }
                else
                {
                    pibResultado.Image = Properties.Resources.hot;
                    lblDateTimeNow.Text = DateTime.Now.ToString(" dd MMMM yyyy");
                    
                }
            }
        }
    }
}

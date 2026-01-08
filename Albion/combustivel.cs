using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Albion
{
    public partial class combustivel : Form
    {
        double distancia, combus, resultado;
        public combustivel()
        {
            InitializeComponent();
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            distancia = Convert.ToDouble(txt_distancia.Text);
            combus = Convert.ToDouble(txt_combustivel.Text);
            resultado = distancia / combus;
            lbl_resultado.Text = "O consumo total foi de: " + " " + resultado.ToString();
        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            lbl_resultado.Text = null;
            txt_combustivel.Clear();
            txt_distancia.Clear();
        }

        private void paginaInicialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            calculadora form2 = new calculadora();
            form2.Show();
            this.Hide();
        }

        private void areaTrianguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            areaT form3 = new areaT();
            form3.Show();
            this.Hide();
        }

        private void idadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            idade form4 = new idade();
            form4.Show();
            this.Hide();
        }

        private void produtoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            produto form5 = new produto();
            form5.Show();
            this.Hide();
        }

        private void combustivelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            combustivel form6 = new combustivel();
            form6.Show();
            this.Hide();
        }
    }
}

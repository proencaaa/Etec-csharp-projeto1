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
    public partial class idade : Form
    {
        double idad, meses, semanas, dias, horas;
        public idade()
        {
            InitializeComponent();
        }

        private void idade_Load(object sender, EventArgs e)
        {

        }

        private void areaTrianguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            areaT form3 = new areaT();
            form3.Show();
            this.Hide();
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            calculadora form2 = new calculadora();
            form2.Show();
            this.Hide();
        }

        private void paginaInicialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void idadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            idade form4 = new idade();
            form4.Show();
            this.Hide();
        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void produtoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            produto form5 = new produto();
            form5.Show();
            this.Hide();
        }

        private void idadeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            combustivel form6 = new combustivel();
            form6.Show();
            this.Hide();
        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            double idad = Convert.ToDouble(txt_idade.Text);
            double meses = idad * 12;
            double semanas = idad * (12 * 7);
            double dias = idad * 365;
            double horas = idad * 8766;
            lbl_resultado.Text = txt_nome.Text + " " + "sua idade em meses, semanas, dias e horas é de: " + " " + meses.ToString() + ", " + semanas.ToString() + ", " + dias.ToString() + ", " + horas.ToString() + ".";

        }
    }
}

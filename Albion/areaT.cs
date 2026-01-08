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
    public partial class areaT : Form
    {
        double bas, altura, area;
        public areaT()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void areaT_Load(object sender, EventArgs e)
        {

        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void paginaInicialToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void calculadoraToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void paginaInicialToolStripMenuItem_Click_1(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            lbl_Area.Text = null;
            txt_Altu.Clear();
            txt_Base.Clear();
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            double altura = Convert.ToDouble(txt_Altu.Text);
            double bas = Convert.ToDouble(txt_Base.Text);
            double area = bas * altura;
            lbl_Area.Text ="A area deste triangulo é de: " + " " + area.ToString();
        }
    }
}

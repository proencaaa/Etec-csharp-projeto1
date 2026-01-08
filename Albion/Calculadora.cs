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
    public partial class calculadora : Form
    {
        double num1, num2, soma, sub, div, multi, poten, raiz, resto, resultado, resultado2;

        private void btn_Pot_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txt_Num1.Text);
            double num2 = Convert.ToDouble(txt_Num2.Text);
            double resultado = Math.Sqrt(num1);
            double resultado2 = Math.Sqrt(num2);
            lbl_Res.Text = resultado.ToString();
            lbl_Resultado2.Text = resultado2.ToString();
        }

        private void btn_Resto_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txt_Num1.Text);
            double num2 = Convert.ToDouble(txt_Num2.Text);
            double resultado = num1 % num2;
            lbl_Res.Text = resultado.ToString();
        }

        private void btn_Raiz_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txt_Num1.Text);
            double num2 = Convert.ToDouble(txt_Num2.Text);
            double resultado = Math.Sqrt(num1);
            double resultado2 = Math.Sqrt(num2);
            lbl_Res.Text = "a raiz do 1ºNum é: " + " " + resultado.ToString();
            lbl_Resultado2.Text = "a raiz do 2ºNum é: " + " " + resultado2.ToString();
        }

        private void aToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form2 = new Form1();
            form2.Show();
            this.Hide();
        }

        private void paginaInicialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void calculadoraToolStripMenuItem_Click_1(object sender, EventArgs e)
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

        private void lbl_Resultado2_Click(object sender, EventArgs e)
        {

        }

        private void btn_Div_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txt_Num1.Text);
            double num2 = Convert.ToDouble(txt_Num2.Text);
            double resultado = num1 / num2;
            lbl_Res.Text = resultado.ToString();
        }

        private void txt_Num2_TextChanged(object sender, EventArgs e)
        {
           
            
        }

        private void txt_Num1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_Mul_Click(object sender, EventArgs e)
        {
           double num1 = Convert.ToDouble(txt_Num1.Text);
            double num2 = Convert.ToDouble(txt_Num2.Text);
            double  resultado = num1 * num2;
            lbl_Res.Text = resultado.ToString();
        }

        private void btn_Sub_Click(object sender, EventArgs e)
        {

            double num1 = Convert.ToDouble(txt_Num1.Text);
            double num2 = Convert.ToDouble(txt_Num2.Text);
            double resultado = num1 - num2;
            lbl_Res.Text = resultado.ToString();
        }

        public calculadora()
        {
            InitializeComponent();
        }

        private void btn_Sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            lbl_Res.Text = null;
            txt_Num1.Text = null; 
            txt_Num2.Text = null;
        }

        private void btn_soma_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(txt_Num1.Text);
            double num2 = Convert.ToDouble(txt_Num2.Text);
            double resultado = num1 + num2;
            lbl_Res.Text = resultado.ToString();
        }
    }
}

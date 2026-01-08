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
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            lblTexto.Text = txtNome.Text + " " + txtSobrenome.Text + "\nBem-Vindo";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblTexto.Text = null;
            txtNome.Clear();
            txtSobrenome.Clear();
            txtNome.Focus();
        }

        private void lblTexto_Click(object sender, EventArgs e)
        {
            
        }

        private void btnmsg_Click(object sender, EventArgs e)
        {
            MessageBox.Show(txtNome.Text + "Já pode Ao Mossar?");
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void irParaOForm2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            calculadora form2 = new calculadora();
           form2.Show();
            this.Hide();
        }

        private void irParaOForms1ToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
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

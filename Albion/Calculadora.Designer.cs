namespace Albion
{
    partial class calculadora
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_Num1 = new System.Windows.Forms.Label();
            this.lbl_Num2 = new System.Windows.Forms.Label();
            this.txt_Num1 = new System.Windows.Forms.TextBox();
            this.txt_Num2 = new System.Windows.Forms.TextBox();
            this.lbl_Res = new System.Windows.Forms.Label();
            this.btn_soma = new System.Windows.Forms.Button();
            this.btn_Sub = new System.Windows.Forms.Button();
            this.btn_Mul = new System.Windows.Forms.Button();
            this.btn_Div = new System.Windows.Forms.Button();
            this.btn_Pot = new System.Windows.Forms.Button();
            this.btn_Resto = new System.Windows.Forms.Button();
            this.btn_Raiz = new System.Windows.Forms.Button();
            this.btn_Sair = new System.Windows.Forms.Button();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.paginaInicialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calculadoraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.areaTrianguloToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.idadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.produtoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.combustivelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lbl_Resultado2 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Num1
            // 
            this.lbl_Num1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Num1.Location = new System.Drawing.Point(34, 25);
            this.lbl_Num1.Name = "lbl_Num1";
            this.lbl_Num1.Size = new System.Drawing.Size(124, 48);
            this.lbl_Num1.TabIndex = 0;
            this.lbl_Num1.Text = "Digite o 1º numero";
            // 
            // lbl_Num2
            // 
            this.lbl_Num2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Num2.Location = new System.Drawing.Point(34, 85);
            this.lbl_Num2.Name = "lbl_Num2";
            this.lbl_Num2.Size = new System.Drawing.Size(124, 48);
            this.lbl_Num2.TabIndex = 1;
            this.lbl_Num2.Text = "Digite o 2º numero";
            // 
            // txt_Num1
            // 
            this.txt_Num1.Location = new System.Drawing.Point(180, 31);
            this.txt_Num1.Name = "txt_Num1";
            this.txt_Num1.Size = new System.Drawing.Size(214, 20);
            this.txt_Num1.TabIndex = 2;
            this.txt_Num1.TextChanged += new System.EventHandler(this.txt_Num1_TextChanged);
            // 
            // txt_Num2
            // 
            this.txt_Num2.Location = new System.Drawing.Point(180, 91);
            this.txt_Num2.Name = "txt_Num2";
            this.txt_Num2.Size = new System.Drawing.Size(214, 20);
            this.txt_Num2.TabIndex = 3;
            this.txt_Num2.TextChanged += new System.EventHandler(this.txt_Num2_TextChanged);
            // 
            // lbl_Res
            // 
            this.lbl_Res.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Res.Location = new System.Drawing.Point(35, 198);
            this.lbl_Res.Name = "lbl_Res";
            this.lbl_Res.Size = new System.Drawing.Size(355, 96);
            this.lbl_Res.TabIndex = 5;
            // 
            // btn_soma
            // 
            this.btn_soma.Location = new System.Drawing.Point(945, 58);
            this.btn_soma.Name = "btn_soma";
            this.btn_soma.Size = new System.Drawing.Size(102, 85);
            this.btn_soma.TabIndex = 6;
            this.btn_soma.Text = "Soma";
            this.btn_soma.UseVisualStyleBackColor = true;
            this.btn_soma.Click += new System.EventHandler(this.btn_soma_Click);
            // 
            // btn_Sub
            // 
            this.btn_Sub.Location = new System.Drawing.Point(1071, 58);
            this.btn_Sub.Name = "btn_Sub";
            this.btn_Sub.Size = new System.Drawing.Size(102, 85);
            this.btn_Sub.TabIndex = 7;
            this.btn_Sub.Text = "Subtração";
            this.btn_Sub.UseVisualStyleBackColor = true;
            this.btn_Sub.Click += new System.EventHandler(this.btn_Sub_Click);
            // 
            // btn_Mul
            // 
            this.btn_Mul.Location = new System.Drawing.Point(945, 170);
            this.btn_Mul.Name = "btn_Mul";
            this.btn_Mul.Size = new System.Drawing.Size(102, 85);
            this.btn_Mul.TabIndex = 8;
            this.btn_Mul.Text = "Multiplicação";
            this.btn_Mul.UseVisualStyleBackColor = true;
            this.btn_Mul.Click += new System.EventHandler(this.btn_Mul_Click);
            // 
            // btn_Div
            // 
            this.btn_Div.Location = new System.Drawing.Point(1071, 170);
            this.btn_Div.Name = "btn_Div";
            this.btn_Div.Size = new System.Drawing.Size(102, 85);
            this.btn_Div.TabIndex = 9;
            this.btn_Div.Text = "Divisão";
            this.btn_Div.UseVisualStyleBackColor = true;
            this.btn_Div.Click += new System.EventHandler(this.btn_Div_Click);
            // 
            // btn_Pot
            // 
            this.btn_Pot.Location = new System.Drawing.Point(945, 285);
            this.btn_Pot.Name = "btn_Pot";
            this.btn_Pot.Size = new System.Drawing.Size(102, 85);
            this.btn_Pot.TabIndex = 10;
            this.btn_Pot.Text = "Potência";
            this.btn_Pot.UseVisualStyleBackColor = true;
            this.btn_Pot.Click += new System.EventHandler(this.btn_Pot_Click);
            // 
            // btn_Resto
            // 
            this.btn_Resto.Location = new System.Drawing.Point(1071, 285);
            this.btn_Resto.Name = "btn_Resto";
            this.btn_Resto.Size = new System.Drawing.Size(102, 85);
            this.btn_Resto.TabIndex = 11;
            this.btn_Resto.Text = "Resto Div";
            this.btn_Resto.UseVisualStyleBackColor = true;
            this.btn_Resto.Click += new System.EventHandler(this.btn_Resto_Click);
            // 
            // btn_Raiz
            // 
            this.btn_Raiz.Location = new System.Drawing.Point(1012, 376);
            this.btn_Raiz.Name = "btn_Raiz";
            this.btn_Raiz.Size = new System.Drawing.Size(102, 85);
            this.btn_Raiz.TabIndex = 12;
            this.btn_Raiz.Text = "Raiz";
            this.btn_Raiz.UseVisualStyleBackColor = true;
            this.btn_Raiz.Click += new System.EventHandler(this.btn_Raiz_Click);
            // 
            // btn_Sair
            // 
            this.btn_Sair.Location = new System.Drawing.Point(1351, 519);
            this.btn_Sair.Name = "btn_Sair";
            this.btn_Sair.Size = new System.Drawing.Size(102, 85);
            this.btn_Sair.TabIndex = 13;
            this.btn_Sair.Text = "Sair";
            this.btn_Sair.UseVisualStyleBackColor = true;
            this.btn_Sair.Click += new System.EventHandler(this.btn_Sair_Click);
            // 
            // btn_Reset
            // 
            this.btn_Reset.Location = new System.Drawing.Point(1118, 464);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(55, 51);
            this.btn_Reset.TabIndex = 14;
            this.btn_Reset.Text = "reiniciar";
            this.btn_Reset.UseVisualStyleBackColor = true;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1480, 24);
            this.menuStrip1.TabIndex = 15;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.paginaInicialToolStripMenuItem,
            this.calculadoraToolStripMenuItem,
            this.areaTrianguloToolStripMenuItem,
            this.idadeToolStripMenuItem,
            this.produtoToolStripMenuItem,
            this.combustivelToolStripMenuItem});
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.menuToolStripMenuItem.Text = "Menu";
            // 
            // paginaInicialToolStripMenuItem
            // 
            this.paginaInicialToolStripMenuItem.Name = "paginaInicialToolStripMenuItem";
            this.paginaInicialToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.paginaInicialToolStripMenuItem.Text = "Pagina inicial";
            this.paginaInicialToolStripMenuItem.Click += new System.EventHandler(this.paginaInicialToolStripMenuItem_Click);
            // 
            // calculadoraToolStripMenuItem
            // 
            this.calculadoraToolStripMenuItem.Name = "calculadoraToolStripMenuItem";
            this.calculadoraToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.calculadoraToolStripMenuItem.Text = "Calculadora";
            this.calculadoraToolStripMenuItem.Click += new System.EventHandler(this.calculadoraToolStripMenuItem_Click_1);
            // 
            // areaTrianguloToolStripMenuItem
            // 
            this.areaTrianguloToolStripMenuItem.Name = "areaTrianguloToolStripMenuItem";
            this.areaTrianguloToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.areaTrianguloToolStripMenuItem.Text = "Area triangulo";
            this.areaTrianguloToolStripMenuItem.Click += new System.EventHandler(this.areaTrianguloToolStripMenuItem_Click);
            // 
            // idadeToolStripMenuItem
            // 
            this.idadeToolStripMenuItem.Name = "idadeToolStripMenuItem";
            this.idadeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.idadeToolStripMenuItem.Text = "idade";
            this.idadeToolStripMenuItem.Click += new System.EventHandler(this.idadeToolStripMenuItem_Click);
            // 
            // produtoToolStripMenuItem
            // 
            this.produtoToolStripMenuItem.Name = "produtoToolStripMenuItem";
            this.produtoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.produtoToolStripMenuItem.Text = "produto";
            this.produtoToolStripMenuItem.Click += new System.EventHandler(this.produtoToolStripMenuItem_Click);
            // 
            // combustivelToolStripMenuItem
            // 
            this.combustivelToolStripMenuItem.Name = "combustivelToolStripMenuItem";
            this.combustivelToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.combustivelToolStripMenuItem.Text = "combustivel";
            this.combustivelToolStripMenuItem.Click += new System.EventHandler(this.combustivelToolStripMenuItem_Click);
            // 
            // lbl_Resultado2
            // 
            this.lbl_Resultado2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Resultado2.Location = new System.Drawing.Point(35, 313);
            this.lbl_Resultado2.Name = "lbl_Resultado2";
            this.lbl_Resultado2.Size = new System.Drawing.Size(352, 96);
            this.lbl_Resultado2.TabIndex = 16;
            this.lbl_Resultado2.Click += new System.EventHandler(this.lbl_Resultado2_Click);
            // 
            // calculadora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(1480, 641);
            this.Controls.Add(this.lbl_Resultado2);
            this.Controls.Add(this.btn_Reset);
            this.Controls.Add(this.btn_Sair);
            this.Controls.Add(this.btn_Raiz);
            this.Controls.Add(this.btn_Resto);
            this.Controls.Add(this.btn_Pot);
            this.Controls.Add(this.btn_Div);
            this.Controls.Add(this.btn_Mul);
            this.Controls.Add(this.btn_Sub);
            this.Controls.Add(this.btn_soma);
            this.Controls.Add(this.lbl_Res);
            this.Controls.Add(this.txt_Num2);
            this.Controls.Add(this.txt_Num1);
            this.Controls.Add(this.lbl_Num2);
            this.Controls.Add(this.lbl_Num1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "calculadora";
            this.Text = "calculadora";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Num1;
        private System.Windows.Forms.Label lbl_Num2;
        private System.Windows.Forms.TextBox txt_Num1;
        private System.Windows.Forms.TextBox txt_Num2;
        private System.Windows.Forms.Label lbl_Res;
        private System.Windows.Forms.Button btn_soma;
        private System.Windows.Forms.Button btn_Sub;
        private System.Windows.Forms.Button btn_Mul;
        private System.Windows.Forms.Button btn_Div;
        private System.Windows.Forms.Button btn_Pot;
        private System.Windows.Forms.Button btn_Resto;
        private System.Windows.Forms.Button btn_Raiz;
        private System.Windows.Forms.Button btn_Sair;
        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paginaInicialToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calculadoraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem areaTrianguloToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem idadeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produtoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem combustivelToolStripMenuItem;
        private System.Windows.Forms.Label lbl_Resultado2;
    }
}
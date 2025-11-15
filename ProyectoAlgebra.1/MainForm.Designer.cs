namespace VectorApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtAx = new System.Windows.Forms.TextBox();
            this.txtAy = new System.Windows.Forms.TextBox();
            this.txtBx = new System.Windows.Forms.TextBox();
            this.txtBy = new System.Windows.Forms.TextBox();
            this.btnSuma = new System.Windows.Forms.Button();
            this.btnResta = new System.Windows.Forms.Button();
            this.btnMultiplicarVectores = new System.Windows.Forms.Button();
            this.panelPlano = new System.Windows.Forms.Panel();
            this.lblResultado = new System.Windows.Forms.Label();
            this.txtMatriz3 = new System.Windows.Forms.TextBox();
            this.txtEscalar3 = new System.Windows.Forms.TextBox();
            this.btnMatriz3 = new System.Windows.Forms.Button();
            this.txtMatriz2 = new System.Windows.Forms.TextBox();
            this.txtEscalar2 = new System.Windows.Forms.TextBox();
            this.btnMatriz2 = new System.Windows.Forms.Button();
            this.txtSalida = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtAx
            // 
            this.txtAx.Location = new System.Drawing.Point(20, 20);
            this.txtAx.Name = "txtAx";
            this.txtAx.Size = new System.Drawing.Size(40, 20);
            this.txtAx.TabIndex = 0;
            this.txtAx.Text = "0";
            // 
            // txtAy
            // 
            this.txtAy.Location = new System.Drawing.Point(70, 20);
            this.txtAy.Name = "txtAy";
            this.txtAy.Size = new System.Drawing.Size(40, 20);
            this.txtAy.TabIndex = 1;
            this.txtAy.Text = "0";
            // 
            // txtBx
            // 
            this.txtBx.Location = new System.Drawing.Point(20, 60);
            this.txtBx.Name = "txtBx";
            this.txtBx.Size = new System.Drawing.Size(40, 20);
            this.txtBx.TabIndex = 2;
            this.txtBx.Text = "0";
            // 
            // txtBy
            // 
            this.txtBy.Location = new System.Drawing.Point(70, 60);
            this.txtBy.Name = "txtBy";
            this.txtBy.Size = new System.Drawing.Size(40, 20);
            this.txtBy.TabIndex = 3;
            this.txtBy.Text = "0";
            // 
            // btnSuma
            // 
            this.btnSuma.Location = new System.Drawing.Point(20, 100);
            this.btnSuma.Name = "btnSuma";
            this.btnSuma.Size = new System.Drawing.Size(90, 23);
            this.btnSuma.TabIndex = 4;
            this.btnSuma.Text = "Sumar";
            this.btnSuma.UseVisualStyleBackColor = true;
            this.btnSuma.Click += new System.EventHandler(this.btnSuma_Click);
            // 
            // btnResta
            // 
            this.btnResta.Location = new System.Drawing.Point(20, 130);
            this.btnResta.Name = "btnResta";
            this.btnResta.Size = new System.Drawing.Size(90, 23);
            this.btnResta.TabIndex = 5;
            this.btnResta.Text = "Restar";
            this.btnResta.UseVisualStyleBackColor = true;
            this.btnResta.Click += new System.EventHandler(this.btnResta_Click);
            // 
            // btnMultiplicarVectores
            // 
            this.btnMultiplicarVectores.Location = new System.Drawing.Point(20, 160);
            this.btnMultiplicarVectores.Name = "btnMultiplicarVectores";
            this.btnMultiplicarVectores.Size = new System.Drawing.Size(90, 23);
            this.btnMultiplicarVectores.TabIndex = 6;
            this.btnMultiplicarVectores.Text = "Multiplicar";
            this.btnMultiplicarVectores.UseVisualStyleBackColor = true;
            this.btnMultiplicarVectores.Click += new System.EventHandler(this.btnMultiplicarVectores_Click);
            // 
            // panelPlano
            // 
            this.panelPlano.BackColor = System.Drawing.Color.White;
            this.panelPlano.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPlano.Location = new System.Drawing.Point(200, 20);
            this.panelPlano.Name = "panelPlano";
            this.panelPlano.Size = new System.Drawing.Size(550, 450);
            this.panelPlano.TabIndex = 7;
            this.panelPlano.Paint += new System.Windows.Forms.PaintEventHandler(this.panelPlano_Paint);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(20, 200);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(58, 13);
            this.lblResultado.TabIndex = 8;
            this.lblResultado.Text = "Resultado:";
            // 
            // txtMatriz3
            // 
            this.txtMatriz3.Location = new System.Drawing.Point(20, 240);
            this.txtMatriz3.Multiline = true;
            this.txtMatriz3.Name = "txtMatriz3";
            this.txtMatriz3.Size = new System.Drawing.Size(130, 40);
            this.txtMatriz3.TabIndex = 9;
            this.txtMatriz3.Text = "1 2 3 4 5 6 7 8 9";
            // 
            // txtEscalar3
            // 
            this.txtEscalar3.Location = new System.Drawing.Point(20, 290);
            this.txtEscalar3.Name = "txtEscalar3";
            this.txtEscalar3.Size = new System.Drawing.Size(40, 20);
            this.txtEscalar3.TabIndex = 10;
            this.txtEscalar3.Text = "2";
            // 
            // btnMatriz3
            // 
            this.btnMatriz3.Location = new System.Drawing.Point(70, 288);
            this.btnMatriz3.Name = "btnMatriz3";
            this.btnMatriz3.Size = new System.Drawing.Size(80, 23);
            this.btnMatriz3.TabIndex = 11;
            this.btnMatriz3.Text = "3x3 * k";
            this.btnMatriz3.UseVisualStyleBackColor = true;
            this.btnMatriz3.Click += new System.EventHandler(this.btnMatriz3_Click);
            // 
            // txtMatriz2
            // 
            this.txtMatriz2.Location = new System.Drawing.Point(20, 330);
            this.txtMatriz2.Multiline = true;
            this.txtMatriz2.Name = "txtMatriz2";
            this.txtMatriz2.Size = new System.Drawing.Size(130, 30);
            this.txtMatriz2.TabIndex = 12;
            this.txtMatriz2.Text = "1 2 3 4";
            // 
            // txtEscalar2
            // 
            this.txtEscalar2.Location = new System.Drawing.Point(20, 370);
            this.txtEscalar2.Name = "txtEscalar2";
            this.txtEscalar2.Size = new System.Drawing.Size(40, 20);
            this.txtEscalar2.TabIndex = 13;
            this.txtEscalar2.Text = "3";
            // 
            // btnMatriz2
            // 
            this.btnMatriz2.Location = new System.Drawing.Point(70, 368);
            this.btnMatriz2.Name = "btnMatriz2";
            this.btnMatriz2.Size = new System.Drawing.Size(80, 23);
            this.btnMatriz2.TabIndex = 14;
            this.btnMatriz2.Text = "2x2 * k";
            this.btnMatriz2.UseVisualStyleBackColor = true;
            this.btnMatriz2.Click += new System.EventHandler(this.btnMatriz2_Click);
            // 
            // txtSalida
            // 
            this.txtSalida.Location = new System.Drawing.Point(20, 410);
            this.txtSalida.Multiline = true;
            this.txtSalida.Name = "txtSalida";
            this.txtSalida.ReadOnly = true;
            this.txtSalida.Size = new System.Drawing.Size(160, 60);
            this.txtSalida.TabIndex = 15;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(784, 511);
            this.Controls.Add(this.txtSalida);
            this.Controls.Add(this.btnMatriz2);
            this.Controls.Add(this.txtEscalar2);
            this.Controls.Add(this.txtMatriz2);
            this.Controls.Add(this.btnMatriz3);
            this.Controls.Add(this.txtEscalar3);
            this.Controls.Add(this.txtMatriz3);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.panelPlano);
            this.Controls.Add(this.btnMultiplicarVectores);
            this.Controls.Add(this.btnResta);
            this.Controls.Add(this.btnSuma);
            this.Controls.Add(this.txtBy);
            this.Controls.Add(this.txtBx);
            this.Controls.Add(this.txtAy);
            this.Controls.Add(this.txtAx);
            this.Name = "MainForm";
            this.Text = "Vector App UMG";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAx;
        private System.Windows.Forms.TextBox txtAy;
        private System.Windows.Forms.TextBox txtBx;
        private System.Windows.Forms.TextBox txtBy;
        private System.Windows.Forms.Button btnSuma;
        private System.Windows.Forms.Button btnResta;
        private System.Windows.Forms.Button btnMultiplicarVectores;
        private System.Windows.Forms.Panel panelPlano;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.TextBox txtMatriz3;
        private System.Windows.Forms.TextBox txtEscalar3;
        private System.Windows.Forms.Button btnMatriz3;
        private System.Windows.Forms.TextBox txtMatriz2;
        private System.Windows.Forms.TextBox txtEscalar2;
        private System.Windows.Forms.Button btnMatriz2;
        private System.Windows.Forms.TextBox txtSalida;
    }
}

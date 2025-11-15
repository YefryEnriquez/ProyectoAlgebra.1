using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VectorApp
{
    public partial class MainForm : Form
    {
        int resultX = 0;
        int resultY = 0;
        bool hasVector = false;

        public MainForm()
        {
            InitializeComponent();
        }

      
        private void btnSuma_Click(object sender, EventArgs e)
        {
            if (!LeerVectores(out int ax, out int ay, out int bx, out int by))
                return;

            resultX = ax + bx;
            resultY = ay + by;

            MostrarResultado($"Suma = ({resultX}, {resultY})");
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            if (!LeerVectores(out int ax, out int ay, out int bx, out int by))
                return;

            resultX = ax - bx;
            resultY = ay - by;

            MostrarResultado($"Resta = ({resultX}, {resultY})");
        }

        private void btnMultiplicarVectores_Click(object sender, EventArgs e)
        {
            if (!LeerVectores(out int ax, out int ay, out int bx, out int by))
                return;

            resultX = ax * bx;
            resultY = ay * by;

            MostrarResultado($"Multiplicación = ({resultX}, {resultY})");
        }

        private bool LeerVectores(out int ax, out int ay, out int bx, out int by)
        {
            ax = ay = bx = by = 0;

            if (!int.TryParse(txtAx.Text, out ax) ||
                !int.TryParse(txtAy.Text, out ay) ||
                !int.TryParse(txtBx.Text, out bx) ||
                !int.TryParse(txtBy.Text, out by))
            {
                MessageBox.Show("Ingrese solo números enteros en los vectores.");
                return false;
            }

            return true;
        }

        private void MostrarResultado(string mensaje)
        {
            lblResultado.Text = mensaje;
            hasVector = true;
            panelPlano.Invalidate();
        }



        private void btnMatriz3_Click(object sender, EventArgs e)
        {
            int[] valores = LeerValores(txtMatriz3.Text, 9);
            if (valores == null) return;

            if (!int.TryParse(txtEscalar3.Text, out int escalar))
            {
                MessageBox.Show("Escalar inválido.");
                return;
            }

            int[,] matriz = new int[3, 3];
            int k = 0;

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    matriz[i, j] = valores[k++] * escalar;

            txtSalida.Text = "Resultado 3x3 × escalar:\r\n";
            for (int i = 0; i < 3; i++)
                txtSalida.Text += $"{matriz[i, 0],5} {matriz[i, 1],5} {matriz[i, 2],5}\r\n";
        }

        private void btnMatriz2_Click(object sender, EventArgs e)
        {
            int[] valores = LeerValores(txtMatriz2.Text, 4);
            if (valores == null) return;

            if (!int.TryParse(txtEscalar2.Text, out int escalar))
            {
                MessageBox.Show("Escalar inválido.");
                return;
            }

            int[,] matriz = new int[2, 2];
            int k = 0;

            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++)
                    matriz[i, j] = valores[k++] * escalar;

            txtSalida.Text = "Resultado 2x2 × escalar:\r\n";
            for (int i = 0; i < 2; i++)
                txtSalida.Text += $"{matriz[i, 0],5} {matriz[i, 1],5}\r\n";
        }

        private int[] LeerValores(string texto, int cantidad)
        {
            var datos = texto.Split(new[] { ' ', ',', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries);

            if (datos.Length != cantidad)
            {
                MessageBox.Show($"Debe ingresar exactamente {cantidad} valores.");
                return null;
            }

            return datos.Select(int.Parse).ToArray();
        }

        // ===================================================================
        // ========================  GRAFICA  ================================
        // ===================================================================
        private void panelPlano_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            int w = panelPlano.Width;
            int h = panelPlano.Height;

            int cx = w / 2;
            int cy = h / 2;

            // Ejes
            g.DrawLine(Pens.Gray, 0, cy, w, cy);
            g.DrawLine(Pens.Gray, cx, 0, cx, h);

            // Punto origen
            g.FillEllipse(Brushes.Black, cx - 3, cy - 3, 6, 6);

            if (!hasVector) return;

            float escala = 25f;
            float px = cx + resultX * escala;
            float py = cy - resultY * escala;

            Pen lapiz = new Pen(Color.Red, 2);
            g.DrawLine(lapiz, cx, cy, px, py);

            g.FillEllipse(Brushes.Red, px - 4, py - 4, 8, 8);
        }
    }
}


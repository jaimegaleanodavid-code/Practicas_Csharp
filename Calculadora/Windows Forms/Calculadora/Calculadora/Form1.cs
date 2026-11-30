using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            
            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }

            
            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btnpunto_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btnmas_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btnmenos_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btnmultiplicacion_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btndivicion_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;


            if (lblResultado.Text == "Resultado" || lblResultado.Text == "0")
            {
                lblResultado.Text = "";
            }


            string textoBoton = btn.Text == "X" ? "*" : btn.Text;

            lblResultado.Text += textoBoton;
        }

        private void btnborrartodo_Click(object sender, EventArgs e)
        {
            lblResultado.Text = "0";
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            if (lblResultado.Text.Length > 0 && lblResultado.Text != "Resultado")
            {
                lblResultado.Text = lblResultado.Text.Substring(0, lblResultado.Text.Length - 1);
            }

            if (lblResultado.Text.Length == 0)
            {
                lblResultado.Text = "0";
            }
        }
    }

}

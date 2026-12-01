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

        // ---
        private void btnCaracter_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            string valor = boton.Text.Trim();

            if (lblResultado.Text == "Error" || lblResultado.Text == "Resultado")
            {
                lblResultado.Text = "0";
            }

            string[] operadores = { "+", "-", "X", "/" };

            
            if (operadores.Contains(valor))
            {
                string ultimoCaracter = lblResultado.Text.Last().ToString();
                if (operadores.Contains(ultimoCaracter))
                {
                    lblResultado.Text = lblResultado.Text.Substring(0, lblResultado.Text.Length - 1) + valor;
                    return;
                }
                lblResultado.Text += valor;
                return;
            }

            
            if (valor == ".")
            {
                string[] partes = lblResultado.Text.Split(new char[] { '+', '-', 'X', '/' });
                if (partes.Last().Contains(".")) return;

                if (operadores.Contains(lblResultado.Text.Last().ToString()))
                {
                    lblResultado.Text += "0.";
                    return;
                }

                lblResultado.Text += valor;
                return;
            }

            
            if (lblResultado.Text == "0")
            {
                lblResultado.Text = valor;
            }
            else
            {
                lblResultado.Text += valor;
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            lblResultado.Text = "0";
        }

        private void btnRetroceso_Click(object sender, EventArgs e)
        {
            if (lblResultado.Text == "Error" || lblResultado.Text == "Resultado")
            {
                lblResultado.Text = "0";
                return;
            }

            if (lblResultado.Text.Length > 0)
            {
                lblResultado.Text = lblResultado.Text.Substring(0, lblResultado.Text.Length - 1);
            }

            if (lblResultado.Text.Length == 0)
            {
                lblResultado.Text = "0";
            }
        }

        private void btnigual_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(lblResultado.Text)) return;

                string expresion = lblResultado.Text.Replace("X", "*").Replace("\r", "").Replace("\n", "").Trim();
                var resultado = new DataTable().Compute(expresion, null);

                if (double.IsInfinity(Convert.ToDouble(resultado)))
                {
                    lblResultado.Text = "Error";
                }
                else
                {
                    lblResultado.Text = resultado.ToString().Replace(",", ".");
                }
            }
            catch (Exception)
            {
                lblResultado.Text = "Error";
            }
        }

        
        private void btn0_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn1_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn2_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn3_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn4_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn5_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn6_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn7_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn8_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btn9_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btnpunto_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btnmas_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btnmenos_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btnmultiplicacion_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btndivicion_Click(object sender, EventArgs e) => btnCaracter_Click(sender, e);
        private void btnborrartodo_Click(object sender, EventArgs e) => btnDel_Click(sender, e);
        private void btnborrar_Click(object sender, EventArgs e) => btnRetroceso_Click(sender, e);

        private void btnigual_Click_1(object sender, EventArgs e)
        {
            btnigual_Click(sender, e);
        }
    }
}

/*
 * Este código implementa la lógica de una calculadora básica en C# usando Windows Forms. Toma lo que el usuario presiona en los botones (0–9, punto decimal, operadores +, -, X, /, borrar e igual), lo muestra en una etiqueta de texto (lblResultado) y calcula el resultado de la expresión matemática.
 * 
 * Cómo funciona cada parte
1. Entrada de caracteres (btnCaracter_Click)
Es el método central que recibe el clic de números, punto y operadores, leyendo ((Button)sender).Text.Trim() para saber qué botón se pulsó. Si la pantalla muestra "Error" o "Resultado", primero la reinicia a "0".

Operadores (+, -, X, /): Revisa el último carácter en pantalla. Si ya es otro operador, lo reemplaza (por ejemplo, cambia 5+ por 5- en lugar de dejar 5+-). Si no, lo agrega al final.

Punto decimal (.): Divide la expresión actual por los operadores para analizar solo el último número escrito. Si ese número ya tiene un punto, ignora la pulsación. Si el último carácter es un operador, escribe "0." (por ejemplo, 4+ se vuelve 4+0.).

Números (0–9): Si la pantalla solo tiene "0", lo reemplaza por el número presionado; si ya hay contenido, lo concatena.

2. Borrado (btnDel_Click y btnRetroceso_Click)
btnDel_Click: Limpia toda la pantalla y la deja en "0".

btnRetroceso_Click: Funciona como tecla de retroceso (backspace). Si hay "Error" o "Resultado", vuelve a "0"; si no, elimina el último carácter y, si queda vacío, vuelve a mostrar "0".

3. Evaluación matemática (btnigual_Click)
Cambia "X" por "*" y limpia saltos de línea para formar una expresión compatible.

Usa new DataTable().Compute(expresion, null) para evaluar la operación matemática (respetando precedencia de operadores).

Si el resultado es infinito (como dividir entre cero) o ocurre una excepción (por ejemplo, terminar en un operador como 5+ y pulsar =), muestra "Error". Si es válido, normaliza separadores decimales reemplazando comas por puntos.

4. Puentes de eventos
Los métodos btn0_Click hasta btnigual_Click_1 redirigen los eventos ya conectados desde el diseñador de Windows Forms hacia los métodos principales sin duplicar código.
 */
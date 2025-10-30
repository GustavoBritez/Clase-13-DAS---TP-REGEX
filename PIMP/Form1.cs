using Microsoft.VisualBasic;
using System.Text.RegularExpressions;
using Punto2;

namespace PIMP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex numeroTelefono = new Regex(@"^[0-9]{4}-[0-9]{4}$");

            if (numeroTelefono.IsMatch(text))
            {
                MessageBox.Show("Numero telefono correcto");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex mail = new Regex(@"^[a-zA-Z]+@[a-zA-Z]+\.[a-zA-Z]+\.[a-zA-Z]+$");

            if (mail.IsMatch(text))
            {
                MessageBox.Show("Mail Correcto correcto");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex solonumeros = new Regex(@"^(\d+)$");

            if (solonumeros.IsMatch(text))
            {
                MessageBox.Show("solo numeros correcto");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex solonumeros = new Regex(@"^[a-zA-Z]+$");

            if (solonumeros.IsMatch(text))
            {
                MessageBox.Show("solo numeros correcto");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex solonumerosyletras = new Regex(@"^[a-zA-Z]+[0-9]+$");

            if (solonumerosyletras.IsMatch(text))
            {
                MessageBox.Show("solo numeros correcto");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex solonumerosyletras = new Regex(@"^[a-zA-Z]+[0-9]+(\D)+$");

            if (solonumerosyletras.IsMatch(text))
            {
                MessageBox.Show("solo numeros correcto");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex solovocales = new Regex(@"^[a-zA-Z]{1}$");

            if (solovocales.IsMatch(text))
            {
                MessageBox.Show("solo una letra correcto");
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex soloespeciales = new Regex(@"^(\D)+$");

            if (soloespeciales.IsMatch(text))
            {
                MessageBox.Show("solo caracteres especiales");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex noespeciales = new Regex(@"^[a-zA-Z0-9\s]+$");

            if (noespeciales.IsMatch(text))
            {
                MessageBox.Show("Todo menos caracteres especiales");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            Regex noespeciales = new Regex(@"^[A-Z]{2}[0-9]{4}$");

            if (noespeciales.IsMatch(text))
            {
                MessageBox.Show("Que sea un codigo postal");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            MessageBox.Show("no pude hacerlo");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            MessageBox.Show("no pude hacerlo");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form2 form = new Form2();   
            form.ShowDialog();
        }


        /*
         * Ejercicio 1

Utilizando una caja de texto validar

1-  Que sea un número de teléfono de la forma ####-####

2-  Que sea un correo electrónico Nombre@Dominio.Actividad.pais

3-  Que sea solo números

4-  Que sean solo letras

5-  Que sean letras y número

6-  Qué sean letras, números y caracteres especiales

7-  Que sea solo vocales

8-  Que sean solo caracteres especiales

9-  Todo menos caracteres especiales

10- Que sea un código postal

11- Que sea un teléfono de larga distancia

12- Que sea una URL

 */
    }
}

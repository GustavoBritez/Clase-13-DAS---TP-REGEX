using System.Text.RegularExpressions;

namespace Punto2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            string patronUnificado =

                @"(?<Nombre>\d{10})|" +


                @"(?<Telefono>[0-9]{15})|" +


                @"(?<Codigo>P-[0-9]{4})|" +


                @"(?<UsuarioEmail>[a-zA-Z]+)@(?<Actividad>[a-zA-Z]+)\.(?<Equipo>[a-zA-Z]+)\.gmail\.com$";


            string regexFinal = $"^{patronUnificado}$";

            Regex exprecion = new Regex(regexFinal);
            Match match = exprecion.Match(richTextBox1.Text);

            if (match.Success)
            {
             
                string gruposValidados = "Grupos que coincidieron: ";

           
                foreach (string groupName in exprecion.GetGroupNames())
                {
                 
                    if (groupName == "0") continue;

                    if (match.Groups[groupName].Success)
                    {
                        gruposValidados += groupName + ", ";
                    }
                }


                MessageBox.Show(gruposValidados.TrimEnd(',', ' '), "Coincidencia de Grupos");
            }
            else
            {
                MessageBox.Show("La entrada no coincide con ninguno de los patrones definidos.", "Sin Coincidencia");
            }
        }
    }
}

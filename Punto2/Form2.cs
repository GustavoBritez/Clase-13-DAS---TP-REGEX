using System.Text.RegularExpressions;
using System.Text; 

namespace Punto2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            string patronUnificado =
                @"(?<Nombre>\d{10})|" +
                @"(?<Telefono>[0-9]{15})|" +
                @"(?<Codigo>P-[0-9]{4})|" +
                @"(?<UsuarioEmail>[a-zA-Z]+)@(?<Actividad>[a-zA-Z]+)\.(?<Equipo>[a-zA-Z]+)\.gmail\.com\b";

            Regex expresion = new Regex(patronUnificado);
            string textoCompleto = richTextBox1.Text;


            var resultadosValidados = new System.Collections.Generic.List<string>();


            string[] tokens = textoCompleto.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);


            foreach (string token in tokens)
            {
                Match match = expresion.Match(token);

                if (match.Success)
                {

                    StringBuilder gruposEncontrados = new StringBuilder();


                    foreach (string groupName in expresion.GetGroupNames())
                    {

                        if (groupName == "0") continue;

                        Group grupo = match.Groups[groupName];


                        if (grupo.Success && grupo.Length > 0)
                        {

                            if (groupName == "UsuarioEmail" && match.Groups["Actividad"].Success)
                            {
                                gruposEncontrados.Append($"[Tipo: Email] ");
                                gruposEncontrados.Append($"Token: {token}, ");
                                gruposEncontrados.Append($"Usuario: {grupo.Value}, ");
                                gruposEncontrados.Append($"Actividad: {match.Groups["Actividad"].Value}, ");
                                gruposEncontrados.Append($"Equipo: {match.Groups["Equipo"].Value}");
                                break; 
                            }
                            // 2. Caso general: Nombre, Telefono, Codigo
                            else
                            {
                                gruposEncontrados.Append($"[Tipo: {groupName}] ");
                                gruposEncontrados.Append($"Valor: {grupo.Value}");
                                break; 
                            }
                        }
                    }


                    if (gruposEncontrados.Length > 0)
                    {
                        resultadosValidados.Add(gruposEncontrados.ToString());
                    }
                }
            }
            if (resultadosValidados.Count > 0)
            {
                string mensajeFinal = "Grupos validados encontrados:\n\n" +
                                      string.Join("\n---\n", resultadosValidados);
                MessageBox.Show(mensajeFinal, $"Total de {resultadosValidados.Count} coincidencias encontradas");
            }
            else
            {
                MessageBox.Show("No se encontró ningún patrón válido en el texto.", "Sin Coincidencia");
            }
        }
    }
}
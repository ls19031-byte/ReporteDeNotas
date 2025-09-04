using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ReporteDeNotas
{
    public partial class frmNotas : Form
    {
        /// <summary>
        /// Este formulario genera el resultado de las notas de los estudiantes
        /// </summary>
        /// <param "Check List"> Es la lista de secciones de la A-D, son marcables
        /// <param "Materias"> Es la lista de materias las cuales son seleccionales
        /// <param "Grado"> Es la lista de grados seleccionables de 1° a 9°
        /// <returns> Retorna en una lista las notas ingresadas </returns>
        public frmNotas()
        {
            InitializeComponent();
        }

        private void frmNotas_Load(object sender, EventArgs e)
        {
            // Se cargan los datos en el 'checklist' y se generan las listas
            chkSeccion.Items.Add("A");
            chkSeccion.Items.Add("B");
            chkSeccion.Items.Add("C");
            chkSeccion.Items.Add("D");
            // Se generan las listas de materias
            lstMateria.Items.Add("Matemática");
            lstMateria.Items.Add("Lenguaje");
            lstMateria.Items.Add("Sociales");
            lstMateria.Items.Add("Ciencias");
            lstMateria.Items.Add("Física");
            // Se generan las listas de los grados de 1° a 9°
            lstGrado.Items.Add("1°");
            lstGrado.Items.Add("2°");
            lstGrado.Items.Add("3°");
            lstGrado.Items.Add("4°");
            lstGrado.Items.Add("5°");
            lstGrado.Items.Add("6°");
            lstGrado.Items.Add("7°");
            lstGrado.Items.Add("8°");
            lstGrado.Items.Add("9°");

            lblResultados.Text = "Sección Materia         Nombre      Grado Nota Estado\n";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar que todos los campos estén seleccionados (que no hayan campos vacios)
            if (chkSeccion.CheckedItems.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una sección.");
                return;
            }

            if (lstMateria.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una materia.");
                return;
            }

            if (lstGrado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un grado.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || !Regex.IsMatch(txtNombre.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Debe ingresar un nombre válido (solo letras).");
                return;
            }

            if (!decimal.TryParse(txtNota.Text, out decimal nota) || nota < 1 || nota > 10)
            {
                MessageBox.Show("Debe ingresar una nota válida entre 1 y 10.");
                return;
            }
            
              decimal notaFinal;
           //Sumar las tres notas ingresadas y dividir para obtener su promedio
             notaFinal = (nota + nota2 + nota3)/3;

            // En esta seccion se obtienen los valores
            string seccion = chkSeccion.CheckedItems[0].ToString(); 
            string materia = lstMateria.SelectedItem.ToString();
            string grado = lstGrado.SelectedItem.ToString();
            string nombre = txtNombre.Text.Trim();
             
            string estado = notaFinal >= 6 ? "Aprobado" : "Reprobado";

            // Se agrega el registro en la etiqueta
            lblResultados.Text += $"{seccion}           \t{materia}      \t{nombre}             \t{grado}            \t{ nota }          \t{  estado}\n";

            // Limpiar campos
            txtNombre.Clear();
            txtNota.Clear();
            textBox1.Clear();
            textBox2.Clear();
            lstMateria.ClearSelected();
            lstGrado.ClearSelected();
            for (int i = 0; i < chkSeccion.Items.Count; i++)
            {
                chkSeccion.SetItemChecked(i, false);
            }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}


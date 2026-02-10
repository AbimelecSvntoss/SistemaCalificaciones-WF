using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Windows.Forms;

using System;
using System.Windows.Forms;
using SistemaCalificaciones.Data;

namespace SistemaCalificaciones
{
    public partial class FormAlumno : Form
    {
        public FormAlumno()
        {
            InitializeComponent();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            lstAlumnos.Items.Clear();

            foreach (var alumno in BaseDatos.ListaAlumnos)
            {
                lstAlumnos.Items.Add(
                    $"Nombre: {alumno.Nombre} | " +
                    $"C1: {alumno.Calificacion1} | " +
                    $"C2: {alumno.Calificacion2} | " +
                    $"C3: {alumno.Calificacion3} | " +
                    $"Promedio: {alumno.Promedio:0.00}"
                );
            }
        }
    }
}


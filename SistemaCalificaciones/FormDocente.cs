using SistemaCalificaciones.Data;
using SistemaCalificaciones.Models;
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

namespace SistemaCalificaciones
{
    public partial class FormDocente : Form
    {
        public FormDocente()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Alumno alumno = new Alumno()
                {
                    Nombre = txtNombre.Text,
                    Calificacion1 = double.Parse(txtCal1.Text),
                    Calificacion2 = double.Parse(txtCal2.Text),
                    Calificacion3 = double.Parse(txtCal3.Text)
                };

                BaseDatos.ListaAlumnos.Add(alumno);

                lblPromedio.Text = "Promedio: " + alumno.Promedio.ToString("0.00");

                MessageBox.Show("Calificaciones guardadas correctamente");

                LimpiarCampos();
            }
            catch
            {
                MessageBox.Show("Ingrese datos válidos");
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCal1.Clear();
            txtCal2.Clear();
            txtCal3.Clear();
        }
    }
}


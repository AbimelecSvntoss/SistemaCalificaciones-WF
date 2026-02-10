using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCalificaciones
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnDocente_Click(object sender, EventArgs e)
        {
            FormDocente docente = new FormDocente();
            docente.Show();
        }

        private void btnAlumno_Click(object sender, EventArgs e)
        {
            FormAlumno alumno = new FormAlumno();
            alumno.Show();
        }
    }
}

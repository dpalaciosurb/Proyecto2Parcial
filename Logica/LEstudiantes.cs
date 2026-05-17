using Logica.Library;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica
{
    public class LEstudiantes : Librarys
    {
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private List<ComboBox> listComboBox;


        public LEstudiantes(List<TextBox> listTextBox, List<Label> listLabel, List<ComboBox> listComboBox)
        {
            this.listTextBox = listTextBox;
            this.listLabel = listLabel;
            this.listComboBox = listComboBox;
        }

        public void LimpiarFormulario()
        {
            foreach (TextBox txt in listTextBox)
            {
                txt.Clear();
            }

            foreach (ComboBox cmb in listComboBox)
            {
                cmb.SelectedIndex = -1;
            }

            if (listTextBox.Count > 0)
            {
                listTextBox[0].Focus();
            }
        }

       /* public void MostrarEstudiantes(DataGridView dgv)
        {
            string query = @"
        SELECT 
            e.Id AS [ID Estudiante],
            e.Nombre AS [Nombre],
            e.Apellido AS [Apellido],
            e.Email AS [Correo Electrónico],
            m.[Nombre Materia] AS [Materia],
            m.Creditos AS [Créditos],
            s.NombreSalon AS [Salón],
            s.Capacidad AS [Capacidad Máxima],
            t.Descripcion AS [Turno]
        FROM Inscripciones i
        INNER JOIN Estudiantes e ON i.Id = e.Id
        INNER JOIN Materias m ON i.IdMateria = m.IdMateria
        INNER JOIN Salones s ON i.IdSalon = s.IdSalon
        INNER JOIN Turnos t ON i.IdTurno = t.IdTurno";

        }
       */
        public void Registrar()
        {

            //validacion para comprobar el formato de los datos ingresados
            
            if (textboxevent.comprobarFormatoCadena(listTextBox[0].Text))
            {

            }
            else
            {
                listLabel[0].Text = "Nombre no valido!";
                listLabel[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
            }

            if (textboxevent.comprobarFormatoCadena(listTextBox[1].Text))
            {

            }
            else
            {
                listLabel[1].Text = "Apellido no valido!";
                listLabel[1].ForeColor = Color.Red;
                listTextBox[1].Focus();
            }

            MessageBox.Show("Estudiante validado correctamente. Listo para registrar en la Base de Datos.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }
}

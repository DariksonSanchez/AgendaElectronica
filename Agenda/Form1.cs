using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Agenda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            using (SqlConnection con = Conexion.ObtenerCadena())
            {
                con.Open();

            }
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDireccion.Clear();
            cboGenero.SelectedIndex = -1;
            cboEstadoCivil.SelectedIndex = -1;
            txtMovil.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            dtpFechaNacimiento.SetDate(DateTime.Today);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
         
            using (SqlConnection con = Conexion.ObtenerCadena())
            {
                con.Open();

                string query = @"INSERT INTO Contactos 
                         (Nombre, Apellido, Fecha_Nacimiento, Direccion, Genero, Estado_Civil, Movil, Telefono, Correo_Electronico)
                         VALUES (@nombre, @apellido, @fecha, @direccion, @genero, @estadoCivil, @movil, @telefono, @correo)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@apellido", txtApellido.Text);
                cmd.Parameters.AddWithValue("@fecha", dtpFechaNacimiento.SelectionStart);
                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);
                cmd.Parameters.AddWithValue("@genero", cboGenero.Text);
                cmd.Parameters.AddWithValue("@estadoCivil", cboEstadoCivil.Text);
                cmd.Parameters.AddWithValue("@movil", txtMovil.Text);
                cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show(" Contacto guardado correctamente");

                LimpiarCampos();

            }
        }

        private void bnBuscar_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerCadena())
            {
                con.Open();

                string query = "SELECT * FROM Contactos WHERE Nombre=@nombre OR Telefono=@telefono";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtApellido.Text = reader["Apellido"].ToString();
                    dtpFechaNacimiento.SetDate(Convert.ToDateTime(reader["Fecha_Nacimiento"]));
                    txtDireccion.Text = reader["Direccion"].ToString();
                    cboGenero.Text = reader["Genero"].ToString();
                    cboEstadoCivil.Text = reader["Estado_Civil"].ToString();
                    txtMovil.Text = reader["Movil"].ToString();
                    txtTelefono.Text = reader["Telefono"].ToString();
                    txtCorreo.Text = reader["Correo_Electronico"].ToString();

                    MessageBox.Show(" Contacto encontrado");
                }
                else
                {
                    MessageBox.Show(" No se encontró el contacto");
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

            using (SqlConnection con = Conexion.ObtenerCadena())
            {
                con.Open();

                string query = @"UPDATE Contactos
                         SET Nombre=@nombre, Apellido=@apellido, Fecha_Nacimiento=@fecha,
                             Direccion=@direccion, Genero=@genero, Estado_Civil=@estadoCivil,
                             Movil=@movil, Telefono=@telefono
                         WHERE Correo_Electronico=@correo";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@apellido", txtApellido.Text);
                cmd.Parameters.AddWithValue("@fecha", dtpFechaNacimiento.SelectionStart);
                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);
                cmd.Parameters.AddWithValue("@genero", cboGenero.Text);
                cmd.Parameters.AddWithValue("@estadoCivil", cboEstadoCivil.Text);
                cmd.Parameters.AddWithValue("@movil", txtMovil.Text);
                cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);

                int filas = cmd.ExecuteNonQuery();

                if (filas > 0)
                {
                    MessageBox.Show(" Contacto modificado correctamente");
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(" No se encontró el contacto para modificar");
                }
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerCadena())
            {
                con.Open();
                string query = "DELETE FROM Contactos WHERE Correo_Electronico=@correo";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0)
                {
                    MessageBox.Show("Contacto eliminado correctamente");
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show(" No se encontró el contacto para eliminar");
                }
            }
        }
    }
}



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace Sistema_CRUD
{
    public partial class FrmProductos : Form
    {
        private string RutaDB = "Data Source=DESKTOP-GJMF4EH\\SQLEXPRESS;Initial Catalog=db_Alumnos;Integrated Security=True;TrustServerCertificate=True";
        public FrmProductos()
        {
            InitializeComponent();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (SqlConnection ConexionBD = new SqlConnection(RutaDB))
            {
                try
                {
                    ConexionBD.Open();
                    string query = "INSERT INTO Alumnos(Legajo, Nombre, Apellido, Curso, Email, Telefono)VALUES(@Legajo, @Nombre, @Apellido, @Curso, @Email, @Telefono)";
                    using (SqlCommand comando = new SqlCommand(query, ConexionBD))
                    {
                      
                        comando.Parameters.AddWithValue("@Legajo", txtLegajo.Text);
                        comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                        comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                        comando.Parameters.AddWithValue("@Curso", txtCurso.Text);
                        comando.Parameters.AddWithValue("@Email", txtEmail.Text);
                        comando.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                        comando.ExecuteNonQuery();
                        MessageBox.Show("datos registrados ");
                        limpiarParametros();
                        Actualizar();
                    }
                    ConexionBD.Close();
                }

                catch (Exception Error)
                {
                    MessageBox.Show("el error esta en: " + Error.ToString());

                }


            }
        }

        private void limpiarParametros()
        {
            txtidAlumno.Text = "";
            txtLegajo.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCurso.Text = "";
            txtEmail.Text = "";
            txtTelefono.Text = "";
        }

        private void Actualizar()
        {
            using (SqlConnection ConexionBD = new SqlConnection(RutaDB))
            {
                try
                {

                    string query = "SELECT * FROM Alumnos";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, ConexionBD))
                    {

                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                catch (Exception Error)
                {
                    MessageBox.Show("El error esta en: " + Error.ToString());


                }



            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'db_AlumnosDataSet1.Alumnos' Puede moverla o quitarla según sea necesario.
            this.alumnosTableAdapter1.Fill(this.db_AlumnosDataSet1.Alumnos);
            // TODO: esta línea de código carga datos en la tabla 'db_AlumnosDataSet.Alumnos' Puede moverla o quitarla según sea necesario.
            this.alumnosTableAdapter.Fill(this.db_AlumnosDataSet.Alumnos);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtidAlumno.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtLegajo.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtNombre.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtApellido.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtCurso.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtTelefono.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            using (SqlConnection ConexionBD = new SqlConnection(RutaDB))
            {
                try
                {
                    ConexionBD.Open();
                    string query = "UPDATE Alumnos SET Legajo=@Legajo, Nombre=@Nombre, Curso=@Curso, Email=@Email where IdAlumno=@idAlumno";
                    using (SqlCommand comando = new SqlCommand(query, ConexionBD))
                    {
                        comando.Parameters.AddWithValue("@idAlumno", txtidAlumno.Text);
                        comando.Parameters.AddWithValue("@Legajo", txtLegajo.Text);
                        comando.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                        comando.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                        comando.Parameters.AddWithValue("@Curso", txtCurso.Text);
                        comando.Parameters.AddWithValue("@Email", txtEmail.Text);
                        comando.Parameters.AddWithValue("@Telefono", txtTelefono.Text);

                        int filas = comando.ExecuteNonQuery();
                        if (filas > 0)
                        {
                            MessageBox.Show("datos modificados");
                            limpiarParametros();
                            Actualizar();
                        }
                        else
                        {
                            MessageBox.Show("error al modificar datos ");
                        }


                    }
                    ConexionBD.Close();
                }

                catch (Exception Error)
                {
                    MessageBox.Show("el error esta en: " + Error.ToString());

                }


            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            using (SqlConnection ConexionBD = new SqlConnection(RutaDB))
            {
                try
                {
                    ConexionBD.Open();
                    string query = "DELETE FROM Alumnos WHERE IdAlumno=@idAlumno";
                    using (SqlCommand comando = new SqlCommand(query, ConexionBD))
                    {
                        comando.Parameters.AddWithValue("@idAlumno", txtidAlumno.Text);
                        int filas = comando.ExecuteNonQuery();
                        if (filas > 0)
                        {
                            MessageBox.Show("datos eliminados");
                            limpiarParametros();
                            Actualizar();
                        }
                        else
                        {
                            MessageBox.Show("error al eliminar datos ");
                        }


                    }
                    ConexionBD.Close();
                }

                catch (Exception Error)
                {
                    MessageBox.Show("el error esta en: " + Error.ToString());

                }


            }
        }
    }
}

using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using inventarioMYSQL.Clases;

namespace inventarioMYSQL
{
    public partial class Form1 : Form
    {
        private MySqlConnection conexion = ConexionBD.ObtenerConexion();

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                conexion.Open();
                string consulta = @"SELECT 
                    id_producto AS 'ID',
                    codigo_barras AS 'Código de Barras',
                    nombre AS 'Nombre',
                    descripcion AS 'Descripción',
                    categoria AS 'Categoría',
                    precio AS 'Precio',
                    existencia AS 'Existencia',
                    descontinuado AS 'Descontinuado'
                FROM productos;";

                MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dgvProductos.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim();
            if (codigo == "")
            {
                MessageBox.Show("Ingresa un código de barras.");
                return;
            }

            try
            {
                conexion.Open();
                string consulta = @"SELECT 
                    id_producto AS 'ID',
                    codigo_barras AS 'Código de Barras',
                    nombre AS 'Nombre',
                    descripcion AS 'Descripción',
                    categoria AS 'Categoría',
                    precio AS 'Precio',
                    existencia AS 'Existencia',
                    descontinuado AS 'Descontinuado'
                FROM productos WHERE codigo_barras = @codigo;";

                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@codigo", codigo);

                MySqlDataAdapter adaptador = new MySqlDataAdapter(comando);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                if (tabla.Rows.Count > 0)
                {
                    dgvProductos.DataSource = tabla;
                    txtCodigo.Clear();
                    txtCodigo.Focus();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado.");
                    txtCodigo.Clear();
                    txtCodigo.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }

        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un producto de la tabla.");
                return;
            }

            string id = dgvProductos.SelectedRows[0].Cells["ID"].Value.ToString();

            try
            {
                conexion.Open();
                MySqlTransaction trans = conexion.BeginTransaction();

                string consulta = "UPDATE productos SET descontinuado = TRUE WHERE id_producto = @id";
                MySqlCommand comando = new MySqlCommand(consulta, conexion, trans);
                comando.Parameters.AddWithValue("@id", id);
                comando.ExecuteNonQuery();

                trans.Commit();
                MessageBox.Show("Producto descontinuado correctamente.");
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al descontinuar: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        
        txtCodigo.Clear();
            txtCodigo.Focus();
        
    } }}
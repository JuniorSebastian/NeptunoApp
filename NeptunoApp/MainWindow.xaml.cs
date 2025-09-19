using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace NeptunoApp
{
    public partial class MainWindow : Window
    {
        private string connectionString = @"Data Source=LAB1502-001\SQLEXPRESS;Initial Catalog=Neptuno;User ID=Tecsup;Password=tecsup;TrustServerCertificate=True";

        public MainWindow()
        {
            InitializeComponent();
        }

        // Clase para Producto (ajusta los nombres si tu SP devuelve otros)
        public class Producto
        {
            public int IdProducto { get; set; }
            public string NombreProducto { get; set; }
            public decimal PrecioUnidad { get; set; }
            // Agrega más propiedades si tu SP devuelve más columnas
        }

        // Clase para Proveedor con los nombres exactos de las columnas
        public class Proveedor
        {
            public int IDProveedor { get; set; }
            public string NombreCompañía { get; set; }
            public string NombreContacto { get; set; }
            public string Ciudad { get; set; }
        }

        // Cargar listado de productos usando DataReader y lista
        private void btnCargarProductos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var productos = new List<Producto>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_ListadoProductos", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                productos.Add(new Producto
                                {
                                    IdProducto = reader.GetInt32(reader.GetOrdinal("IdProducto")),
                                    NombreProducto = reader.GetString(reader.GetOrdinal("NombreProducto")),
                                    PrecioUnidad = reader.GetDecimal(reader.GetOrdinal("PrecioUnidad"))
                                    // Agrega más asignaciones si tu SP devuelve más columnas
                                });
                            }
                        }
                    }
                }

                dgProductos.ItemsSource = productos;
                MessageBox.Show($"Se cargaron {productos.Count} productos correctamente.",
                              "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}",
                              "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Buscar proveedores usando DataReader y lista, con los nombres exactos de las columnas
        private void btnBuscarProveedores_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var proveedores = new List<Proveedor>();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_BuscarProveedores", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;

                        string nombreContacto = string.IsNullOrWhiteSpace(txtNombreContacto.Text) ? null : txtNombreContacto.Text.Trim();
                        string ciudad = string.IsNullOrWhiteSpace(txtCiudad.Text) ? null : txtCiudad.Text.Trim();

                        command.Parameters.AddWithValue("@NombreContacto", (object)nombreContacto ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Ciudad", (object)ciudad ?? DBNull.Value);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                proveedores.Add(new Proveedor
                                {
                                    IDProveedor = reader.GetInt32(reader.GetOrdinal("ID Proveedor")),
                                    NombreCompañía = reader.GetString(reader.GetOrdinal("Nombre Compañía")),
                                    NombreContacto = reader.GetString(reader.GetOrdinal("Nombre Contacto")),
                                    Ciudad = reader.GetString(reader.GetOrdinal("Ciudad"))
                                });
                            }
                        }
                    }
                }

                dgProveedores.ItemsSource = proveedores;
                MessageBox.Show($"Se encontraron {proveedores.Count} proveedores.",
                              "Búsqueda completada", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar proveedores: {ex.Message}",
                              "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Limpiar búsqueda de proveedores
        private void btnLimpiarProveedores_Click(object sender, RoutedEventArgs e)
        {
            txtNombreContacto.Clear();
            txtCiudad.Clear();
            dgProveedores.ItemsSource = null;
        }
    }
}
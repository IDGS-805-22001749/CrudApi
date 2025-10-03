// Data/ProductoRepository.cs
using System.Data;
using Microsoft.Data.SqlClient; // Necesario para ADO.NET
using DarioApi.Models;

namespace DarioApi.Data
{
    public class ProductoRepository
    {
        private readonly string _connectionString;

        // Constructor que obtiene la cadena de conexión
        public ProductoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        // Helper para mapear el DataReader al objeto Producto
        private Producto MapToProducto(SqlDataReader reader)
        {
            return new Producto
            {
                // Asegúrate de usar los nombres de columna del SP
                ProductoId = reader.GetInt32("ProductoId"),
                Nombre = reader.GetString("Nombre"),
                Precio = reader.GetDecimal("Precio")
            };
        }

        // ----------------------- CREAR (Create) -----------------------
        public int CrearProducto(Producto producto)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_CrearProducto", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                // Asignar parámetros al SP
                command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                command.Parameters.AddWithValue("@Precio", producto.Precio);
                
                connection.Open();

                // ExecuteScalar() se usa cuando se espera un valor único (el nuevo ID)
                var newId = command.ExecuteScalar();
                return Convert.ToInt32(newId);
            }
        }

        // ----------------------- LEER TODO (Read All) -----------------------
        public List<Producto> ObtenerTodos()
        {
            var productos = new List<Producto>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_ObtenerProductos", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                // ExecuteReader() para obtener múltiples filas
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        productos.Add(MapToProducto(reader));
                    }
                }
            }
            return productos;
        }

        // ----------------------- LEER UNO (Read Single) -----------------------
        public Producto ObtenerProductoPorId(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_ObtenerProductoPorId", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductoId", id);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapToProducto(reader);
                    }
                    return null; 
                }
            }
        }

        // ----------------------- ACTUALIZAR (Update) -----------------------
        public void ActualizarProducto(Producto producto)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_ActualizarProducto", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductoId", producto.ProductoId);
                command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                command.Parameters.AddWithValue("@Precio", producto.Precio);
                
                connection.Open();
                command.ExecuteNonQuery(); // ExecuteNonQuery para comandos sin retorno (UPDATE)
            }
        }

        // ----------------------- ELIMINAR (Delete) -----------------------
        public bool EliminarProducto(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_EliminarProducto", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductoId", id);
                connection.Open();
                
                // Devuelve el número de filas afectadas (0 o 1)
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
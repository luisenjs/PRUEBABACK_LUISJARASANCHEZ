using Microsoft.Data.SqlClient;
using PruebaBackSP.Models;
using System.Data;

namespace PRUEBABACK_LUISJARASANCHEZ.Repositories.Cliente
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly IConfiguration _configuration;

        public List<Models.Cliente> ObtenerTodos()
        {
            List<Models.Cliente> lista = new();
            string conexion = _configuration.GetConnectionString("SqlServer");
            using SqlConnection cn = new SqlConnection(conexion);
            SqlCommand cmd = new SqlCommand("GestionarCliente", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Operacion", SqlDbType.NChar).Value = 'R';
            cn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Models.Cliente
                {
                    IdentificacionCliente = reader["IdentificacionCliente"].ToString(),
                    NombreCliente = reader["NombreCliente"].ToString(),
                    ApellidoCliente = reader["NombreCliente"].ToString(),
                    DireccionCliente = reader["DireccionCliente"].ToString(),
                    TelefonoCliente = reader["TelefonoCliente"].ToString(),
                    CorreCliente = reader["CorreoCliente"].ToString()
                });
            }
            return lista;
        }

        public Models.Cliente? CrearCliente(Models.Cliente cliente)
        {
            Models.Cliente clienteRespuesta = new Models.Cliente();
            string conexion = _configuration.GetConnectionString("SqlServer");
            using SqlConnection cn = new SqlConnection(conexion);
            SqlCommand cmd = new SqlCommand("GestionarCliente", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Operacion", SqlDbType.NChar).Value = 'C';
            cmd.Parameters.Add("@IdentificacionCliente", SqlDbType.NChar).Value = cliente.IdentificacionCliente;
            cmd.Parameters.Add("@NombreCliente", SqlDbType.NChar).Value = cliente.NombreCliente;
            cmd.Parameters.Add("@ApellidoCliente", SqlDbType.NChar).Value = cliente.ApellidoCliente;
            cmd.Parameters.Add("@DireccionCliente", SqlDbType.NChar).Value = cliente.DireccionCliente;
            cmd.Parameters.Add("@TelefonoCliente", SqlDbType.NChar).Value = cliente.TelefonoCliente;
            cmd.Parameters.Add("@CorreCliente", SqlDbType.NChar).Value = cliente.CorreCliente;
            cn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if(reader.Read())
            {
                cliente.IdentificacionCliente = reader["IdentificacionCliente"].ToString();
                cliente.NombreCliente = reader["NombreCliente"].ToString();
                cliente.ApellidoCliente = reader["NombreCliente"].ToString();
                cliente.DireccionCliente = reader["DireccionCliente"].ToString();
                cliente.TelefonoCliente = reader["TelefonoCliente"].ToString();
                cliente.CorreCliente = reader["CorreoCliente"].ToString();
            }
            return cliente;
        }

        public Models.Cliente? ActualizarCliente(Models.Cliente cliente)
        {
            Models.Cliente clienteRespuesta = new Models.Cliente();
            string conexion = _configuration.GetConnectionString("SqlServer");
            using SqlConnection cn = new SqlConnection(conexion);
            SqlCommand cmd = new SqlCommand("GestionarCliente", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Operacion", SqlDbType.NChar).Value = 'U';
            cmd.Parameters.Add("@IdentificacionCliente", SqlDbType.NChar).Value = cliente.IdentificacionCliente;
            cmd.Parameters.Add("@NombreCliente", SqlDbType.NChar).Value = cliente.NombreCliente;
            cmd.Parameters.Add("@ApellidoCliente", SqlDbType.NChar).Value = cliente.ApellidoCliente;
            cmd.Parameters.Add("@DireccionCliente", SqlDbType.NChar).Value = cliente.DireccionCliente;
            cmd.Parameters.Add("@TelefonoCliente", SqlDbType.NChar).Value = cliente.TelefonoCliente;
            cmd.Parameters.Add("@CorreCliente", SqlDbType.NChar).Value = cliente.CorreCliente;
            cn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                cliente.IdentificacionCliente = reader["IdentificacionCliente"].ToString();
                cliente.NombreCliente = reader["NombreCliente"].ToString();
                cliente.ApellidoCliente = reader["NombreCliente"].ToString();
                cliente.DireccionCliente = reader["DireccionCliente"].ToString();
                cliente.TelefonoCliente = reader["TelefonoCliente"].ToString();
                cliente.CorreCliente = reader["CorreoCliente"].ToString();
            }
            return cliente;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DRegistroPedidos
    {
        public DataTable EstadoTurnoPuntoVenta(int codigo)
        {
            //vamos a declarar un objeto que nos permita obtener
            //la cadena de conexion
            SqlConnection sqlConnection = new SqlConnection();
            //necesito un objeto de tipo SqlDataReader para traer
            //el resultado de la tabla de SQL
            SqlDataReader Resultado;
            //necesito un objeto DataTable que contenga la data en memoria
            //de la consulta
            DataTable Tabla = new DataTable();

            try
            {
                //tratamos de obtener la cadena de conexion
                sqlConnection = Conexion.GetInstancia().CrearConexion();
                //configurar el comando SQL
                SqlCommand Comando = new SqlCommand("estado_turno_pv", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@codigo", codigo);
                //abrimos la conexion
                sqlConnection.Open();
                //ejecuto el comando correspondiente
                Resultado = Comando.ExecuteReader();
                //debemos llenar un datatable
                Tabla.Load(Resultado);
                //retornamos la Tabla
                return Tabla;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                //siempre debemos cerrar la conexion a la BD
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }//fin del metodo Listar

        public DataTable MostrarMesas(int codigo)
        {
            //vamos a declarar un objeto que nos permita obtener
            //la cadena de conexion
            SqlConnection sqlConnection = new SqlConnection();
            //necesito un objeto de tipo SqlDataReader para traer
            //el resultado de la tabla de SQL
            SqlDataReader Resultado;
            //necesito un objeto DataTable que contenga la data en memoria
            //de la consulta
            DataTable Tabla = new DataTable();

            try
            {
                //tratamos de obtener la cadena de conexion
                sqlConnection = Conexion.GetInstancia().CrearConexion();
                //configurar el comando SQL
                SqlCommand Comando = new SqlCommand("mostrar_mesas", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@codigo_pv", codigo);
                //abrimos la conexion
                sqlConnection.Open();
                //ejecuto el comando correspondiente
                Resultado = Comando.ExecuteReader();
                //debemos llenar un datatable
                Tabla.Load(Resultado);
                //retornamos la Tabla
                return Tabla;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                //siempre debemos cerrar la conexion a la BD
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
        }//fin del metodo Listar

        public byte[] ImagenEstadoMesa(int id)
        {

            SqlConnection sqlConnection = new SqlConnection();
            SqlDataReader Resultado;
            DataTable Tabla = new DataTable();
            byte[] Imagen = new byte[0];
            try
            {
                //tratamos de obtener la cadena de conexion
                sqlConnection = Conexion.GetInstancia().CrearConexion();
                //configurar el comando SQL
                SqlCommand Comando = new SqlCommand("imagen_estado_mesas", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@estado", SqlDbType.Int).Value = id;
                //abrimos la conexion
                sqlConnection.Open();
                //ejecuto el comando correspondiente
                Resultado = Comando.ExecuteReader();
                //debemos llenar un datatable
                Tabla.Load(Resultado);
                //retornamos la Tabla
                Imagen = Tabla.Rows[0][0] as byte[];
                return Imagen;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                //siempre debemos cerrar la conexion a la BD
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }

        }
    }
}

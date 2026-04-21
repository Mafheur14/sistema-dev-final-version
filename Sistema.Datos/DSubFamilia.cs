using Sistema.Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class DSubFamilia
    {
        //Listar los puntos de venta
        public DataTable Listar(string valor)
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
                SqlCommand Comando = new SqlCommand("subfamilia_listar", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@valor", valor);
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

        //Insertar o Actualizar un Punto de Venta
        public string Guardar(int opcion, SubFamilia subfamilia)
        {
            //vamos a declarar un objeto que nos permita obtener
            //la cadena de conexion
            SqlConnection sqlConnection = new SqlConnection();
            //creamos una variable de tipo string que contenga el
            //valor a retornas
            string Respuesta = "";

            try
            {
                //tratamos de obtener la cadena de conexion
                sqlConnection = Conexion.GetInstancia().CrearConexion();
                //configurar el comando SQL
                SqlCommand Comando = new SqlCommand("subfamilia_guardar", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@opcion", opcion);
                Comando.Parameters.AddWithValue("@codigo", subfamilia.CodigoSF);
                Comando.Parameters.AddWithValue("@codigo_familia", subfamilia.CodigoFA);
                Comando.Parameters.AddWithValue("@descripcion", subfamilia.DescripcionSF);
                //abrimos la conexion
                sqlConnection.Open();
                //ejecuto el comando correspondiente
                Respuesta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo guardar el registro";

            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                //siempre debemos cerrar la conexion a la BD
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
            //retornamos la respuesta
            return Respuesta;
        } //fin del metodo guardar

        //Eliminar (Desactivar) un Punto de Venta
        public string Eliminar(int id)
        {
            //vamos a declarar un objeto que nos permita obtener
            //la cadena de conexion
            SqlConnection sqlConnection = new SqlConnection();
            //creamos una variable de tipo string que contenga el
            //valor a retornas
            string Respuesta = "";

            try
            {
                //tratamos de obtener la cadena de conexion
                sqlConnection = Conexion.GetInstancia().CrearConexion();
                //configurar el comando SQL
                SqlCommand Comando = new SqlCommand("subfamilia_eliminar", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@codigo", id);
                //abrimos la conexion
                sqlConnection.Open();
                //ejecuto el comando correspondiente
                Respuesta = Comando.ExecuteNonQuery() == 1 ? "OK" : "No se pudo eliminar el registro";

            }
            catch (Exception ex)
            {

                Respuesta = ex.Message;
            }
            finally
            {
                //siempre debemos cerrar la conexion a la BD
                if (sqlConnection.State == ConnectionState.Open)
                {
                    sqlConnection.Close();
                }
            }
            //retornamos la respuesta
            return Respuesta;
        } //fin del metodo eliminar

        //determinar si un punto de ventas existe
    }
}

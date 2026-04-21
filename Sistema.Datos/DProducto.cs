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
    public class DProducto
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
                SqlCommand Comando = new SqlCommand("producto_listar", sqlConnection);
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
        public string Guardar(int opcion, Producto producto, DataTable tabla)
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
                SqlCommand Comando = new SqlCommand("producto_guardar", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@opcion", opcion);
                Comando.Parameters.AddWithValue("@codigo", producto.CodigoProd);
                Comando.Parameters.AddWithValue("@descripcion", producto.DescripcionProd);
                Comando.Parameters.AddWithValue("@codigo_ma", producto.CodigoMarca);
                Comando.Parameters.AddWithValue("@codigo_um", producto.CodigoUnidadMedida);
                Comando.Parameters.AddWithValue("@codigo_sf", producto.CodigoSubFamilia);
                Comando.Parameters.AddWithValue("@codigo_ad", producto.CodigoAreaDespacho);
                Comando.Parameters.AddWithValue("@precio", producto.PrecioUniatario);
                Comando.Parameters.AddWithValue("@observacion", producto.Observacion);
                Comando.Parameters.AddWithValue("@imagen", producto.Imagen);
                Comando.Parameters.Add("@tipoProductoOK", SqlDbType.Structured).Value = tabla;


                sqlConnection.Open();
                //ejecuto el comando correspondiente
                Respuesta = Comando.ExecuteNonQuery() >= 1 ? "OK" : "No se pudo guardar el registro";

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
                SqlCommand Comando = new SqlCommand("producto_eliminar", sqlConnection);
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


        //Obtener la imagen de un prodcuto
        public byte[] MostrarImagen(int id)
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
                SqlCommand Comando = new SqlCommand("producto_imagen_listar", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@codigo", SqlDbType.Int).Value = id;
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
        //Obtener la imagen por defecto 

        public byte[] MostrarImagenDefecto()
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
                SqlCommand Comando = new SqlCommand("producto_imagen_defecto_listar", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo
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
            public DataTable ListarPuntosVenta(int opcion, int codigo)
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
                SqlCommand Comando = new SqlCommand("punto_venta_listar", sqlConnection);
                //debemos indicarle que esto es un procedimiento almacenado
                Comando.CommandType = CommandType.StoredProcedure;
                //como el procedimiento recibe parametros, debemos enviarlo(s)
                Comando.Parameters.AddWithValue("@opcion", SqlDbType.Int).Value = opcion;
                Comando.Parameters.AddWithValue("@codigo_pr", SqlDbType.Int).Value = codigo;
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

    }//fin del metodo Listar
    }


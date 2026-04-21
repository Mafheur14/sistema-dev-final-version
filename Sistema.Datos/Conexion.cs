using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.Datos
{
    public class Conexion
    {
        //atributos que se necesitan para configurar
        //la cadena de conexion

        private string Base; //nombre de la base de datos a la cual nos vamos a conectar
        private string Servidor; //nombre del servidor al cual nos vamos a conectar
        private string Usuario; //usuario para establecer el login
        private string Clave; //clave para el login del usuario
        private bool Seguridad; //si este valor es true, nos conectaremos con trusted Security, de lo contrario, con Standard Security
        private static Conexion Conn = null; //objeto que nos va a permitir crear la cadena de conexion

        //crearemos un constructor para inicializar los atributos
        private Conexion()
        {
            this.Base = "bd_puntoventas";
            this.Servidor = "CRI\\SQLEXPRESS02";
            this.Usuario = "CRI\\SQLEXPRESS02";
            this.Clave = "";
            this.Seguridad = true;
        }

        //Metodo que nos permita crear la cadena de conexion
        public SqlConnection CrearConexion()
        {
            //creamos la variable donde almacenaremos la cadena de conexion
            SqlConnection Cadena = new SqlConnection();
            try
            {
                Cadena.ConnectionString = "Server =" + this.Servidor + "; Database =" + this.Base + ";";
                if (this.Seguridad)
                {
                    Cadena.ConnectionString = Cadena.ConnectionString + "Integrated Security = SSPI";
                }
                else
                {
                    Cadena.ConnectionString = Cadena.ConnectionString + "User Id =" + this.Usuario + "; Password =" + this.Clave;
                }
            }
            catch (Exception ex)
            {
                //si hubo un error
                Cadena = null;
                throw ex; //dime el error en una ventana
            }
            return Cadena; //retornamos el string de conexion o null
        }

        //metodo para instanciar la clase
        public static Conexion GetInstancia()
        {
            if (Conn == null) //si no hay una conexion creada a la base de datos
            {
                //entonces crea una
                Conn = new Conexion();
            }
            return Conn;
        }
    }
}

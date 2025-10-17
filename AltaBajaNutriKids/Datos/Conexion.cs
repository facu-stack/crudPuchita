using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;//AGREGAR para usar el data table(representa una tabla de datos en memoria)
using MySql.Data.MySqlClient; //agregar para conecciones mysql


namespace Datos
{
   class Conexion
    {
        #region//constantes
        private const string SERVIDOR = "127.0.0.1";// localhost
        private const string PUERTO = "3306";// Puerto predeterminado para conectar
        private const string USUARIO = "root";// usuario de conexion
        private const string CLAVE = "12345";// password de conexion
        private const string BASE = "ntrkids";//Nombre de la base de datos

        #endregion
        #region //propiedades
        private string _cadenaDeconexion;
        private string _consulta;
        private string _nombreBase;
        private string _nombreServidor;
        private string _nombrePuerto;
        private string _nombreUsuario;
        private string _nombreClave;

        public string cadenaDeconexion
        {
            get
            {
                return _cadenaDeconexion;
            }
            set
            {
                _cadenaDeconexion = value;
            }
        }
        public string consulta
        {
            get
            {
                return _consulta;
            }
            set
            {
                _consulta = value;
            }
        }
        public string nombreBase
        {
            get
            {
                return _nombreBase;
            }
            set
            {
                _nombreBase = value;
            }
        }
        public string nombreServidor
        {
            get
            {
                return _nombreServidor;
            }
            set
            {
                _nombreServidor = value;
            }
        }
        public string nombrePuerto
        {
            get
            {
                return _nombrePuerto;
            }
            set
            {
                _nombrePuerto = value;
            }
        }
        public string nombreUsuario
        {
            get
            {
                return _nombreUsuario;
            }
            set
            {
                _nombreUsuario = value;
            }
        }
        public string nombreClave
        {
            get
            {
                return _nombreClave;
            }
            set
            {
                _nombreClave = value;
            }
        }
        #endregion

        #region//constructor
        public Conexion()
        {
            //Cargo las constantes de conexion
            this.nombreServidor = SERVIDOR;
            this.nombreBase = BASE;
            this.nombrePuerto = PUERTO;
            this.nombreUsuario = USUARIO;
            this.nombreClave = CLAVE;
            this.nombreBase = BASE;
            //CARGA cadena de conecion 
            this.cadenaDeconexion = "datasource=" + this.nombreServidor + ";" + "port=" + this.nombrePuerto + ";" + "username=" + this.nombreUsuario + ";" + "password=" + this.nombreClave + ";" + "database=" + this.nombreBase;
            //CARGA la cadena de coneccion en SQL conection
            this.conexionMysql = new MySqlConnection(this.cadenaDeconexion);
            //ABRE la coneccion con el servidor mssql base de datos
            this.conexionMysql.Open();
        }
        #endregion

        #region//Variables locales
        private MySqlDataReader dr; // proporciona leer la base de datos hacia adelante
        private MySqlConnection conexionMysql; //Representa una conexión abierta a una base de datos de SQL Server        
        #endregion
        #region // Metodos
        public DataTable ejecutarconsulta()
        {
            // CREA a traves de este objeto la consulta
            DataTable tabla = new DataTable("Clientes");
            //CARGA una instancia de "instruccion o comando "para una coneccion para Mysql table
            MySqlCommand comando = new MySqlCommand(this.consulta, this.conexionMysql);
            //CONECTA con el servidor de base de datos una instancion de "instrucion o comando"
            comando.Connection = this.conexionMysql;
            //EJECUTA la instruccion o comando y carga el rfesultado en un sql datareader (dr)
            dr = comando.ExecuteReader();
            //carga el SQLdatareader en una data table
            tabla.Load(dr);
            //retorna una data table
            return tabla;
        }
        #endregion


    }
    }


}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.SQLite;
using System.Data;

namespace FlightLib
{
    public class GestionUsuarios
    {
        string fichero;
        SQLiteConnection cnx;        

        // Constructor. Recibe la ruta del fichero de la base de datos
        public GestionUsuarios(string fichero)
        {
            this.fichero = fichero;
        }

        // Abre la base de datos sin crearla si no existe. Devuelve 0 si se ha abierto y -1 si no existe o no se puede abrir
        private int Abrir()
        {
            try
            {
                cnx = new SQLiteConnection("Data Source=" + fichero + ";FailIfMissing=True");
                cnx.Open();
                return 0;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private void Cerrar()
        {
            cnx.Close();
        }

        // Comprueba que la base de datos existe y tiene la tabla usuarios
        // Devuelve 0 si está bien, -1 si no existe o no se puede abrir y -2 si no tiene la tabla o está dañada
        public int Comprobar()
        {
            if (Abrir() == -1)
            {
                return -1;
            }
            try
            {
                DataTable dt = new DataTable();
                SQLiteDataAdapter adp = new SQLiteDataAdapter("SELECT * FROM usuarios", cnx);
                adp.Fill(dt);
                Cerrar();
                return 0;
            }
            catch (Exception)
            {
                Cerrar();
                return -2;
            }
        }

        // Comprueba si el usuario y la contraseña son correctos
        public int Login(string usuario, string password)
        {
            if (Abrir() == -1)
            {
                return -1;
            }
            try
            {
                DataTable dt = new DataTable();
                string sql = "SELECT * FROM usuarios WHERE nombre = '" + usuario + "' AND password = '" + password + "'";
                SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
                adp.Fill(dt);
                Cerrar();
                if (dt.Rows.Count == 1)
                {
                    return 1;
                }
                return 0;
            }
            catch (Exception)
            {
                Cerrar();
                return -2;
            }
        }

        // Registra un usuario nuevo
        // Devuelve 0 si se ha registrado, 1 si ya existe, -1 si no se puede abrir la base de datos y -2 si hay un error
        public int Registrar(string usuario, string password)
        {
            if (Abrir() == -1)
            {
                return -1;
            }
            try
            {
                DataTable dt = new DataTable();
                string sql = "SELECT * FROM usuarios WHERE nombre = '" + usuario + "'";
                SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
                adp.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    Cerrar();
                    return 1;
                }

                sql = "INSERT INTO usuarios (nombre, password) VALUES ('" + usuario + "', '" + password + "')";
                SQLiteCommand cmd = new SQLiteCommand(sql, cnx);
                cmd.ExecuteNonQuery();
                Cerrar();
                return 0;
            }
            catch (Exception)
            {
                Cerrar();
                return -2;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace FlightLib
{
    // Gestiona las tablas companias y estadisticas de la base de datos usuarios.db
    public class GestionCompanias
    {
        SQLiteConnection cnx;   // conexión con la base de datos
        string fichero;         // ruta del fichero de la base de datos

        // Constructor. Recibe la ruta del fichero de la base de datos
        public GestionCompanias(string fichero)
        {
            this.fichero = fichero;
        }

        // Abre la conexión con la base de datos
        private void Abrir()
        {
            cnx = new SQLiteConnection("Data Source=" + fichero + ";Version=3;");
            cnx.Open();
        }

        // Cierra la conexión con la base de datos si se había creado
        private void Cerrar()
        {
            if (cnx != null)
            {
                cnx.Close();
            }
        }

        // Hace una consulta SELECT con la conexión abierta. Recibe el texto SQL y devuelve la tabla con el resultado
        private DataTable Consultar(string sql)
        {
            SQLiteCommand consulta = new SQLiteCommand(sql, cnx);
            SQLiteDataAdapter adaptador = new SQLiteDataAdapter(consulta);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            return tabla;
        }

        // Ejecuta un INSERT o un DELETE con la conexión abierta. Recibe el texto SQL y devuelve cuántas filas ha cambiado
        private int Ejecutar(string sql)
        {
            SQLiteCommand comando = new SQLiteCommand(sql, cnx);
            return comando.ExecuteNonQuery();
        }

        // ---------------- Tabla companias ----------------

        // Lee todas las compañías. No recibe nada y devuelve una tabla con nombre, telefono y email, o null si hay un error
        public DataTable ListaCompanias()
        {
            DataTable tabla = null;
            try
            {
                Abrir();
                tabla = Consultar("SELECT nombre, telefono, email FROM companias");
            }
            catch (Exception)
            {
                tabla = null;
            }
            Cerrar();
            return tabla;
        }

        // Añade una compañía nueva. Recibe el nombre, el teléfono y el email
        // Devuelve 0 si se ha añadido, 1 si ya existe una con ese nombre y -1 si hay un error con la base de datos
        public int AnadirCompania(string nombre, string telefono, string email)
        {
            int resultado;
            try
            {
                Abrir();
                DataTable tabla = Consultar("SELECT * FROM companias WHERE nombre = '" + nombre + "'");
                if (tabla.Rows.Count > 0)
                {
                    resultado = 1;
                }
                else
                {
                    Ejecutar("INSERT INTO companias (nombre, telefono, email) VALUES ('" + nombre + "', '" + telefono + "', '" + email + "')");
                    resultado = 0;
                }
            }
            catch (Exception)
            {
                resultado = -1;
            }
            Cerrar();
            return resultado;
        }

        // Borra la compañía que tiene ese nombre. Recibe el nombre
        // Devuelve 0 si se ha borrado, 1 si no existe y -1 si hay un error con la base de datos
        public int BorrarCompania(string nombre)
        {
            int resultado;
            try
            {
                Abrir();
                int filas = Ejecutar("DELETE FROM companias WHERE nombre = '" + nombre + "'");
                if (filas == 0)
                {
                    resultado = 1;
                }
                else
                {
                    resultado = 0;
                }
            }
            catch (Exception)
            {
                resultado = -1;
            }
            Cerrar();
            return resultado;
        }

        // Busca un dato de una compañía. Recibe el nombre de la compañía y la columna que se quiere (telefono o email)
        // Devuelve el dato, o "Sin datos" si la compañía no está o hay un error
        private string BuscarDato(string nombre, string columna)
        {
            string dato = "Sin datos";
            try
            {
                Abrir();
                DataTable tabla = Consultar("SELECT " + columna + " FROM companias WHERE nombre = '" + nombre + "'");
                if (tabla.Rows.Count > 0)
                {
                    dato = tabla.Rows[0][0].ToString();
                }
            }
            catch (Exception)
            {
                dato = "Sin datos";
            }
            Cerrar();
            return dato;
        }

        // Busca el teléfono de una compañía. Recibe el nombre y devuelve el teléfono, o "Sin datos" si no está
        public string BuscarTelefono(string nombre)
        {
            return BuscarDato(nombre, "telefono");
        }

        // Busca el email de una compañía. Recibe el nombre y devuelve el email, o "Sin datos" si no está
        public string BuscarEmail(string nombre)
        {
            return BuscarDato(nombre, "email");
        }

        // ---------------- Tabla estadisticas ----------------

        // Guarda una fila de estadísticas de un vuelo. Recibe la compañía, sus conflictos, si ha cambiado de velocidad (0 o 1) y los kg de CO2 de más
        // Devuelve true si se ha guardado y false si hay un error
        public bool GuardarEstadistica(string compania, int conflictos, int cambio, double co2)
        {
            // El CO2 se guarda en kg sin decimales: con decimales el ordenador escribiría una coma y el SQL saldría mal
            int co2Redondeado = Convert.ToInt32(co2);
            bool resultado = true;
            try
            {
                Abrir();
                Ejecutar("INSERT INTO estadisticas (compania, conflictos, cambios, co2) VALUES ('" + compania + "', "
                    + conflictos + ", " + cambio + ", " + co2Redondeado + ")");
            }
            catch (Exception)
            {
                resultado = false;
            }
            Cerrar();
            return resultado;
        }

        // Suma todas las estadísticas guardadas de una compañía. Recibe el nombre de la compañía
        // Devuelve sus totales, o null si hay un error con la base de datos
        public TotalCompania TotalesCompania(string compania)
        {
            TotalCompania total = null;
            try
            {
                Abrir();
                DataTable tabla = Consultar("SELECT SUM(conflictos), SUM(cambios), SUM(co2) FROM estadisticas WHERE compania = '" + compania + "'");

                // Si la compañía no tiene ninguna fila, SUM no devuelve nada y los totales son 0
                if (tabla.Rows[0][0].ToString() == "")
                {
                    total = new TotalCompania(compania, 0, 0, 0);
                }
                else
                {
                    int conflictos = Convert.ToInt32(tabla.Rows[0][0]);
                    int cambios = Convert.ToInt32(tabla.Rows[0][1]);
                    int co2 = Convert.ToInt32(tabla.Rows[0][2]);
                    total = new TotalCompania(compania, conflictos, cambios, co2);
                }
            }
            catch (Exception)
            {
                total = null;
            }
            Cerrar();
            return total;
        }

        // Busca las compañías que tienen alguna estadística guardada, sin repetir ninguna
        // Devuelve la lista de nombres, o null si hay un error con la base de datos
        private List<string> CompaniasConEstadisticas()
        {
            List<string> nombres = new List<string>();
            try
            {
                Abrir();
                DataTable tabla = Consultar("SELECT compania FROM estadisticas");
                for (int i = 0; i < tabla.Rows.Count; i++)
                {
                    string nombre = tabla.Rows[i][0].ToString();
                    if (nombres.Contains(nombre) == false)
                    {
                        nombres.Add(nombre);
                    }
                }
            }
            catch (Exception)
            {
                nombres = null;
            }
            Cerrar();
            return nombres;
        }

        // Calcula los totales de todas las compañías y los ordena de mayor a menor. Recibe qué se ordena (0 conflictos, 1 cambios y 2 CO2)
        // Devuelve la lista ordenada, o null si hay un error con la base de datos
        public List<TotalCompania> TodosLosTotales(int criterio)
        {
            List<string> nombres = CompaniasConEstadisticas();
            if (nombres == null)
            {
                return null;
            }

            List<TotalCompania> totales = new List<TotalCompania>();
            for (int i = 0; i < nombres.Count; i++)
            {
                TotalCompania total = TotalesCompania(nombres[i]);
                if (total == null)
                {
                    return null;
                }
                totales.Add(total);
            }

            OrdenarTotales(totales, criterio);
            return totales;
        }

        // Ordena los totales de mayor a menor con selección directa. Recibe la lista y qué se ordena (0 conflictos, 1 cambios y 2 CO2)
        private void OrdenarTotales(List<TotalCompania> totales, int criterio)
        {
            for (int i = 0; i < totales.Count - 1; i++)
            {
                // Buscamos el mayor desde la posición i hasta el final
                int posMayor = i;
                for (int j = i + 1; j < totales.Count; j++)
                {
                    if (totales[j].GetValor(criterio) > totales[posMayor].GetValor(criterio))
                    {
                        posMayor = j;
                    }
                }

                // Y lo cambiamos con el de la posición i
                TotalCompania aux = totales[i];
                totales[i] = totales[posMayor];
                totales[posMayor] = aux;
            }
        }

        // Borra todas las estadísticas guardadas. Devuelve true si se han borrado y false si hay un error
        public bool BorrarEstadisticas()
        {
            bool resultado = true;
            try
            {
                Abrir();
                Ejecutar("DELETE FROM estadisticas");
            }
            catch (Exception)
            {
                resultado = false;
            }
            Cerrar();
            return resultado;
        }
    }
}
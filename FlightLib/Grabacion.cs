using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    // Caja negra de la simulación: guarda una "foto" con la posición de todos los vuelos en cada ciclo
    public class Grabacion
    {
        List<List<Position>> fotos = new List<List<Position>>(); // una foto por ciclo, con la posición de cada vuelo
        List<string> ids = new List<string>();                   // identificador de cada vuelo (mismo orden que en las fotos)
        List<bool> conflictos = new List<bool>();                // true si en esa foto había conflicto

        // Borra la grabación anterior y apunta los identificadores de los vuelos de la lista
        // Recibe la lista de vuelos. Después hay que añadir la foto del principio con AnadirFoto
        public void Empezar(FlightPlanList lista)
        {
            fotos.Clear();
            conflictos.Clear();
            ids.Clear();
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                ids.Add(lista.GetFlightPlan(i).GetId());
            }
        }

        // Añade una foto con la posición actual de todos los vuelos
        // Recibe la lista de vuelos y si en este momento había conflicto
        public void AnadirFoto(FlightPlanList lista, bool hayConflicto)
        {
            List<Position> foto = new List<Position>();
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                foto.Add(lista.GetFlightPlan(i).GetCurrentPosition());
            }
            fotos.Add(foto);
            conflictos.Add(hayConflicto);
        }

        // Quita la última foto (para cuando se hace Deshacer). Si no hay ninguna, no hace nada
        public void QuitarUltimaFoto()
        {
            if (fotos.Count > 0)
            {
                fotos.RemoveAt(fotos.Count - 1);
                conflictos.RemoveAt(conflictos.Count - 1);
            }
        }

        // Devuelve cuántas fotos hay
        public int GetNumFotos()
        {
            return fotos.Count;
        }

        // Devuelve cuántos vuelos tiene la grabación
        public int GetNumVuelos()
        {
            return ids.Count;
        }

        // Devuelve el identificador del vuelo v, o una cadena vacía si no existe
        public string GetId(int v)
        {
            if (v < 0 || v >= ids.Count)
            {
                return "";
            }
            return ids[v];
        }

        // Devuelve la posición del vuelo v en la foto indicada, o null si la foto o el vuelo no existen
        public Position GetPosicion(int foto, int v)
        {
            if (foto < 0 || foto >= fotos.Count)
            {
                return null;
            }
            if (v < 0 || v >= fotos[foto].Count)
            {
                return null;
            }
            return fotos[foto][v];
        }

        // Dice si en la foto indicada había conflicto. Si la foto no existe, devuelve false
        public bool HabiaConflicto(int foto)
        {
            if (foto < 0 || foto >= conflictos.Count)
            {
                return false;
            }
            return conflictos[foto];
        }

        // Guarda la grabación en un fichero: la primera línea con los identificadores
        // y después una línea por foto con x1 y1 x2 y2 ... conflicto (0 o 1)
        // Recibe el nombre del fichero y devuelve true si se ha podido guardar
        public bool GuardarFichero(string nombre)
        {
            StreamWriter W = null;
            bool resultado = true;
            try
            {
                W = new StreamWriter(nombre);

                // Primera línea: los identificadores separados por espacios
                string primera = "";
                for (int v = 0; v < ids.Count; v++)
                {
                    if (v > 0)
                    {
                        primera = primera + " ";
                    }
                    primera = primera + ids[v];
                }
                W.WriteLine(primera);

                // Una línea por foto
                for (int f = 0; f < fotos.Count; f++)
                {
                    string linea = "";
                    for (int v = 0; v < fotos[f].Count; v++)
                    {
                        linea = linea + fotos[f][v].GetX() + " " + fotos[f][v].GetY() + " ";
                    }
                    if (conflictos[f] == true)
                    {
                        linea = linea + "1";
                    }
                    else
                    {
                        linea = linea + "0";
                    }
                    W.WriteLine(linea);
                }
            }
            catch (Exception)
            {
                resultado = false;
            }

            if (W != null)
            {
                W.Close();
            }
            return resultado;
        }

        // Carga una grabación de un fichero con el formato de GuardarFichero
        // Recibe el nombre del fichero. Devuelve 0 si va bien, -1 si no se puede abrir
        // y -2 si el fichero está mal escrito o no tiene ninguna foto
        public int CargarFichero(string nombre)
        {
            StreamReader F = null;
            int resultado = 0;
            List<string> nuevosIds = new List<string>();
            List<List<Position>> nuevasFotos = new List<List<Position>>();
            List<bool> nuevosConflictos = new List<bool>();

            // Primero abrimos el fichero: si falla, no existe o no se puede abrir
            try
            {
                F = new StreamReader(nombre);
            }
            catch (Exception)
            {
                return -1;
            }

            // Ahora leemos: cualquier fallo al leer o al convertir un número es un fichero mal escrito
            try
            {
                // Primera línea: los identificadores
                string primera = F.ReadLine();
                if (primera == null || primera.Trim() == "")
                {
                    resultado = -2;
                }
                else
                {
                    string[] trozosIds = primera.Trim().Split(' ');
                    for (int v = 0; v < trozosIds.Length; v++)
                    {
                        nuevosIds.Add(trozosIds[v]);
                    }
                }

                // Resto de líneas: una foto en cada una (2 números por vuelo y el conflicto)
                string linea = F.ReadLine();
                while (linea != null && resultado == 0)
                {
                    linea = linea.Trim();
                    if (linea != "") // las líneas vacías se saltan
                    {
                        string[] trozos = linea.Split(' ');
                        if (trozos.Length != nuevosIds.Count * 2 + 1)
                        {
                            resultado = -2;
                        }
                        else
                        {
                            List<Position> foto = new List<Position>();
                            for (int v = 0; v < nuevosIds.Count; v++)
                            {
                                double x = Convert.ToDouble(trozos[2 * v]);
                                double y = Convert.ToDouble(trozos[2 * v + 1]);
                                foto.Add(new Position(x, y));
                            }
                            nuevasFotos.Add(foto);

                            // El último dato es el conflicto: tiene que ser 0 o 1
                            string ultimo = trozos[trozos.Length - 1];
                            if (ultimo == "1")
                            {
                                nuevosConflictos.Add(true);
                            }
                            else if (ultimo == "0")
                            {
                                nuevosConflictos.Add(false);
                            }
                            else
                            {
                                resultado = -2;
                            }
                        }
                    }
                    linea = F.ReadLine();
                }
            }
            catch (Exception)
            {
                resultado = -2;
            }

            F.Close();

            // Una grabación sin ninguna foto no se puede reproducir
            if (resultado == 0 && nuevasFotos.Count == 0)
            {
                resultado = -2;
            }

            // Solo cambiamos lo que había si todo el fichero estaba bien
            if (resultado == 0)
            {
                ids = nuevosIds;
                fotos = nuevasFotos;
                conflictos = nuevosConflictos;
            }
            return resultado;
        }
    }
}
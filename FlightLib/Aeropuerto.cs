using System;
using System.Collections.Generic;
using System.IO;

namespace FlightLib
{
    // Aeropuerto con su pista y sus rutas de llegada (STAR). Se lee de un fichero como este:
    //   AEROPUERTO Valencia
    //   PISTA 440 420 560 420          (cabecera x y, final x y: los aviones aterrizan en la cabecera)
    //   PUNTO ROMPI 120 120            (punto de la STAR con su nombre y su posición)
    //   STAR ROMPI1 ROMPI LOGRO        (nombre de la STAR y los puntos por los que pasa, hasta la pista)
    public class Aeropuerto
    {
        string nombre = "";
        Position cabecera;                                   // inicio de la pista: donde aterrizan
        Position finalPista;
        List<string> nombresPuntos = new List<string>();
        List<Position> posicionesPuntos = new List<Position>();
        List<string> nombresStars = new List<string>();
        List<List<int>> puntosStars = new List<List<int>>();  // para cada STAR, las posiciones de sus puntos en las listas de arriba
        double radioLlegada = 30;     // un vuelo va a este aeropuerto si su destino está a menos de esto de la cabecera
        double separacion = 3;        // minutos mínimos entre dos aterrizajes

        // Lee el aeropuerto del fichero. Devuelve 0 si va bien, -1 si no se puede abrir y -2 si hay datos mal escritos
        public int CargarFichero(string nombreFichero)
        {
            // 1. Leemos todas las líneas y cerramos el fichero enseguida
            List<string> lineas = new List<string>();
            try
            {
                StreamReader r = new StreamReader(nombreFichero);
                string linea = r.ReadLine();
                while (linea != null)
                {
                    lineas.Add(linea.Trim());
                    linea = r.ReadLine();
                }
                r.Close();
            }
            catch (Exception)
            {
                return -1;
            }

            // 2. Cada línea empieza por una palabra que dice qué es
            try
            {
                for (int i = 0; i < lineas.Count; i++)
                {
                    string[] trozos = lineas[i].Split(' ');
                    if (trozos[0] == "AEROPUERTO" && trozos.Length == 2)
                    {
                        nombre = trozos[1];
                    }
                    else if (trozos[0] == "PISTA" && trozos.Length == 5)
                    {
                        cabecera = new Position(Convert.ToDouble(trozos[1]), Convert.ToDouble(trozos[2]));
                        finalPista = new Position(Convert.ToDouble(trozos[3]), Convert.ToDouble(trozos[4]));
                    }
                    else if (trozos[0] == "PUNTO" && trozos.Length == 4)
                    {
                        nombresPuntos.Add(trozos[1]);
                        posicionesPuntos.Add(new Position(Convert.ToDouble(trozos[2]), Convert.ToDouble(trozos[3])));
                    }
                    else if (trozos[0] == "STAR" && trozos.Length >= 3)
                    {
                        List<int> puntos = new List<int>();
                        for (int k = 2; k < trozos.Length; k++)
                        {
                            int p = BuscarPunto(trozos[k]);
                            if (p == -1)
                            {
                                return -2;   // la STAR usa un punto que no está definido antes
                            }
                            puntos.Add(p);
                        }
                        nombresStars.Add(trozos[1]);
                        puntosStars.Add(puntos);
                    }
                    else if (lineas[i] != "")
                    {
                        return -2;
                    }
                }
            }
            catch (Exception)   // letras donde van números, etc.
            {
                return -2;
            }

            if (cabecera == null)
            {
                return -2;   // sin pista no hay aeropuerto
            }
            return 0;
        }

        // Busca un punto por su nombre. Devuelve su posición en la lista o -1 si no está
        public int BuscarPunto(string nombrePunto)
        {
            for (int i = 0; i < nombresPuntos.Count; i++)
            {
                if (nombresPuntos[i] == nombrePunto)
                {
                    return i;
                }
            }
            return -1;
        }

        public string GetNombre()
        {
            return nombre;
        }

        public Position GetCabecera()
        {
            return cabecera;
        }

        public Position GetFinalPista()
        {
            return finalPista;
        }

        public int GetNumPuntos()
        {
            return nombresPuntos.Count;
        }

        public string GetNombrePunto(int i)
        {
            return nombresPuntos[i];
        }

        public Position GetPosicionPunto(int i)
        {
            return posicionesPuntos[i];
        }

        public int GetNumStars()
        {
            return nombresStars.Count;
        }

        public string GetNombreStar(int s)
        {
            return nombresStars[s];
        }

        // Devuelve los puntos (su posición en la lista de puntos) de la STAR s, en orden
        public List<int> GetPuntosStar(int s)
        {
            return puntosStars[s];
        }

        public double GetSeparacion()
        {
            return separacion;
        }

        // Dice si el vuelo va a aterrizar en este aeropuerto: no ha llegado y su destino está en la cabecera de la pista
        public bool EsLlegada(FlightPlan plan)
        {
            return plan.HasArrived() == false && plan.GetFinalPosition().Distancia(cabecera) < radioLlegada;
        }

        // Devuelve las posiciones en la lista de los vuelos que van a este aeropuerto,
        // ordenados por el tiempo que les falta para llegar (selección directa)
        public int[] OrdenDeLlegada(FlightPlanList lista)
        {
            // 1. Nos quedamos con los vuelos que vienen aquí
            List<int> llegadas = new List<int>();
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                if (EsLlegada(lista.GetFlightPlan(i)))
                {
                    llegadas.Add(i);
                }
            }
            int[] orden = llegadas.ToArray();

            // 2. Selección directa: en cada vuelta buscamos el que llega antes de los que quedan y lo ponemos delante
            for (int i = 0; i < orden.Length - 1; i++)
            {
                int posMinimo = i;
                for (int j = i + 1; j < orden.Length; j++)
                {
                    double tj = lista.GetFlightPlan(orden[j]).TiempoHastaLlegada();
                    double tMin = lista.GetFlightPlan(orden[posMinimo]).TiempoHastaLlegada();
                    if (tj < tMin)
                    {
                        posMinimo = j;
                    }
                }
                int aux = orden[i];
                orden[i] = orden[posMinimo];
                orden[posMinimo] = aux;
            }
            return orden;
        }

        // Recibe la lista y el orden de llegada. Devuelve, para cada vuelo del orden, dentro de cuántos minutos
        // debería aterrizar para que entre uno y el siguiente haya al menos la separación.
        // Si un vuelo llega demasiado pronto, se le retrasa justo hasta que haya hueco
        public double[] TiemposConSeparacion(FlightPlanList lista, int[] orden)
        {
            double[] tiempos = new double[orden.Length];
            for (int k = 0; k < orden.Length; k++)
            {
                tiempos[k] = lista.GetFlightPlan(orden[k]).TiempoHastaLlegada();
                if (k > 0 && tiempos[k] < tiempos[k - 1] + separacion)
                {
                    tiempos[k] = tiempos[k - 1] + separacion;
                }
            }
            return tiempos;
        }
    }
}

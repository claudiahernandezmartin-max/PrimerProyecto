using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    // Mapa de calor del espacio aéreo: divide el panel en celdas cuadradas y cuenta cuántas veces
    // dos aviones han pasado demasiado cerca en cada celda
    public class MapaRiesgo
    {
        int tamCelda = 20;                       // lado de cada celda en unidades del panel
        int filas;
        int columnas;
        List<int> valores = new List<int>();     // una casilla por celda: la celda (fila, columna) está en fila * columnas + columna

        // Constructor. Recibe el ancho y el alto del espacio aéreo y crea todas las celdas a 0
        public MapaRiesgo(double ancho, double alto)
        {
            columnas = (int)(ancho / tamCelda) + 1;
            filas = (int)(alto / tamCelda) + 1;
            for (int k = 0; k < filas * columnas; k++)
            {
                valores.Add(0);
            }
        }

        // Para cada pareja de vuelos a menos de 2 veces la distancia de seguridad, suma 1 a la celda del punto medio entre los dos
        // Recibe la lista de vuelos y la distancia de seguridad
        public void Sumar(FlightPlanList lista, double D)
        {
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                for (int j = i + 1; j < lista.GetNumber(); j++)
                {
                    Position a = lista.GetFlightPlan(i).GetCurrentPosition();
                    Position b = lista.GetFlightPlan(j).GetCurrentPosition();
                    if (lista.GetFlightPlan(i).MismoNivel(lista.GetFlightPlan(j)) && a.Distancia(b) < 2 * D)
                    {
                        double xMedio = (a.GetX() + b.GetX()) / 2;
                        double yMedio = (a.GetY() + b.GetY()) / 2;
                        if (xMedio >= 0 && yMedio >= 0)
                        {
                            int columna = (int)(xMedio / tamCelda);
                            int fila = (int)(yMedio / tamCelda);
                            if (fila < filas && columna < columnas)
                            {
                                valores[fila * columnas + columna]++;
                            }
                        }
                    }
                }
            }
        }

        // Pone todas las celdas a 0
        public void Vaciar()
        {
            for (int k = 0; k < valores.Count; k++)
            {
                valores[k] = 0;
            }
        }

        // Devuelve el valor de la celda (fila, columna), o 0 si la celda no existe
        public int GetValor(int fila, int columna)
        {
            if (fila < 0 || fila >= filas || columna < 0 || columna >= columnas)
            {
                return 0;
            }
            return valores[fila * columnas + columna];
        }

        // Devuelve el valor más alto de todas las celdas (0 si no ha habido peligro)
        public int GetMaximo()
        {
            int maximo = 0;
            for (int k = 0; k < valores.Count; k++)
            {
                if (valores[k] > maximo)
                {
                    maximo = valores[k];
                }
            }
            return maximo;
        }

        // getter del atributo filas
        public int GetFilas()
        {
            return filas;
        }

        // getter del atributo columnas
        public int GetColumnas()
        {
            return columnas;
        }

        // getter del atributo tamCelda
        public int GetTamCelda()
        {
            return tamCelda;
        }
    }
}
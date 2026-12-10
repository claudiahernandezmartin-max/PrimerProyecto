using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    // Totales de las estadísticas de una compañía: conflictos, cambios de velocidad y kg de CO2 de más
    public class TotalCompania
    {
        string nombre;
        int conflictos;
        int cambios;
        int co2;

        // Constructor. Recibe el nombre de la compañía y sus tres totales
        public TotalCompania(string nombre, int conflictos, int cambios, int co2)
        {
            this.nombre = nombre;
            this.conflictos = conflictos;
            this.cambios = cambios;
            this.co2 = co2;
        }

        // getter de atributo nombre
        public string GetNombre()
        {
            return nombre;
        }

        // getter de atributo conflictos
        public int GetConflictos()
        {
            return conflictos;
        }

        // getter de atributo cambios
        public int GetCambios()
        {
            return cambios;
        }

        // getter de atributo co2
        public int GetCo2()
        {
            return co2;
        }

        // Devuelve uno de los tres totales. Recibe cuál se quiere: 0 conflictos, 1 cambios y 2 CO2
        public int GetValor(int criterio)
        {
            if (criterio == 0)
            {
                return conflictos;
            }
            else if (criterio == 1)
            {
                return cambios;
            }
            else
            {
                return co2;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    // Zona de tormenta: un círculo que se mueve con el viento. Dentro, los aviones van a mitad de velocidad
    public class Tormenta
    {
        Position centro;          // centro actual
        Position centroInicial;   // centro donde se puso, para el Restart
        double radio;
        double vientoX;           // unidades por minuto en x
        double vientoY;           // unidades por minuto en y

        // Constructor. Recibe el centro (x, y), el radio y el viento en x y en y (unidades por minuto)
        public Tormenta(double x, double y, double radio, double vientoX, double vientoY)
        {
            this.centro = new Position(x, y);
            this.centroInicial = new Position(x, y);
            this.radio = radio;
            this.vientoX = vientoX;
            this.vientoY = vientoY;
        }

        // Dice si la posición p está dentro de la tormenta
        // Devuelve true si la distancia al centro es menor que el radio
        public bool Contiene(Position p)
        {
            bool resultado = false;
            if (centro.Distancia(p) < radio)
            {
                resultado = true;
            }
            return resultado;
        }

        // Mueve el centro lo que avanza el viento durante el tiempo que recibe (en minutos)
        public void Mover(double tiempo)
        {
            centro = new Position(centro.GetX() + vientoX * tiempo, centro.GetY() + vientoY * tiempo);
        }

        // Vuelve el centro hacia atrás lo que avanzó el viento durante el tiempo que recibe (para Deshacer)
        public void VolverAtras(double tiempo)
        {
            centro = new Position(centro.GetX() - vientoX * tiempo, centro.GetY() - vientoY * tiempo);
        }

        // Vuelve a poner la tormenta en el sitio donde se creó
        public void Restart()
        {
            centro = centroInicial;
        }

        // getter del atributo centro
        public Position GetCentro()
        {
            return centro;
        }

        // getter del atributo radio
        public double GetRadio()
        {
            return radio;
        }

        // getter del viento en x
        public double GetVientoX()
        {
            return vientoX;
        }

        // getter del viento en y
        public double GetVientoY()
        {
            return vientoY;
        }
    }
}
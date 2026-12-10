using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FlightLib
{
    // Plan de vuelo de un avión: identificador, posiciones y velocidad
    public class FlightPlan
    {
        string id; // identificador
        Position currentPosition;
        Position finalPosition;
        Position initialPosition;
        double velocidad;
        double velocidadInicial; // para el Reset
        double velocidadMaxima = 600; // ningún avión puede ir más rápido que esto
        string compania = "Desconocida";

        // Modelo de consumo (kg de combustible por unidad de distancia): constanteMotor / v + constanteAire * v * v
        double constanteMotor = 675;     // cuanto más lento va, más tiempo está el motor encendido
        double constanteAire = 0.0001;   // cuanto más rápido va, más resistencia del aire
        double factorCO2 = 3.16;         // kg de CO2 que salen al quemar 1 kg de queroseno

        // Resultado del último cálculo de CalcularMinimo
        double minimoDistancia;
        double minimoTiempo;

        // Constructor. Recibe el identificador, la posición inicial (cpx, cpy), la posición final (fpx, fpy) y la velocidad. La velocidad tiene que ser mayor que 0
        public FlightPlan(string id, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.initialPosition = new Position(cpx, cpy);
            this.velocidad = velocidad;
            this.velocidadInicial = velocidad;
        }

        // Dice si una velocidad está permitida: mayor que 0 y no más que la máxima
        public bool VelocidadValida(double v)
        {
            return v > 0 && v <= velocidadMaxima;
        }

        // getter de la velocidad máxima permitida
        public double GetVelocidadMaxima()
        {
            return velocidadMaxima;
        }

        // getter de atributo velocidad
        public double GetVelocidad()
        {
            return velocidad;
        }

        // setter de atributo velocidad
        // Solo cambia la velocidad si es válida. Devuelve true si la ha cambiado y false si no
        public bool SetVelocidad(double velocidad)
        {
            if (VelocidadValida(velocidad) == false)
            {
                return false;
            }
            this.velocidad = velocidad;
            return true;
        }

        // Devuelve la velocidad con la que se creó el vuelo
        public double GetVelocidadInicial()
        {
            return velocidadInicial;
        }

        // Vuelve a poner la velocidad con la que se creó el vuelo
        public void RestaurarVelocidadInicial()
        {
            velocidad = velocidadInicial;
        }

        // getter de atributo id
        public string GetId()
        {
            return id;
        }

        // setter de atributo id
        public void SetId(string id)
        {
            this.id = id;
        }

        // Getter de atributo CurrentPosition
        public Position GetCurrentPosition()
        {
            return currentPosition;
        }
       
        // setter de atributo CurrentPosition
        public void SetCurrentPosition(Position currentPosition)
        {
            this.currentPosition = currentPosition;
        }

        // Getter de atributo FinalPosition
        public Position GetFinalPosition()
        {
            return finalPosition;
        }

        // Setter de atributo FinalPosition
        public void SetFinalPosition(Position finalPosition)
        {
            this.finalPosition = finalPosition;
        }

        // Getter de atributo InitialPosition
        public Position GetInitialPosition()
        {
            return initialPosition;
        }

        // Setter de atributo InitialPosition
        public void SetInitialPosition(Position initialPosition)
        {
            this.initialPosition = initialPosition;
        }

        public void Move(double tiempo)
        // Mueve el vuelo a la posición correspondiente a viajar durante el tiempo que se recibe como parámetro
        {
            //Calculamos la distancia recorrida en el tiempo dado
            double distancia = tiempo * this.velocidad / 60;

            //Calculamos las razones trigonométricas
            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));
            if (hipotenusa == 0) 
            { 
                currentPosition = finalPosition; return; 
            }
            double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
            double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

            //Caculamos la nueva posición del vuelo
            double x = currentPosition.GetX() + distancia * coseno;
            double y = currentPosition.GetY() + distancia * seno;

            //Cambiar el método por si se pasa del destino
            Position nextPosition = new Position(x, y);
            if (currentPosition.Distancia(nextPosition)<hipotenusa)
            {
                currentPosition = nextPosition;
            }
            else
            {
                currentPosition = finalPosition;
            }
        }
        //Metodo llega a su destino, devuelve true si ha llegado y false si no
        public bool HasArrived()
        {
            bool resultado = false;
            if (currentPosition.GetX() == finalPosition.GetX() && currentPosition.GetY() == finalPosition.GetY())
            {
                resultado = true;
            }
            return resultado;
        }

        // Vuelve a poner el vuelo en su posición inicial
        public void Restart()
        {
            currentPosition = initialPosition;
        }

        // getter de atributo compania
        public string GetCompania()
        {
            return compania;
        }

        // setter de atributo compania
        public void SetCompania(string compania)
        {
            this.compania = compania;
        }
        // Dice si ahora mismo este vuelo y el vuelo b están a menos de la distancia de seguridad
        public bool Conflicto(FlightPlan b, double distanciaSeguridad)
        {  
            bool conflicto = false;
            if (this.currentPosition.Distancia(b.currentPosition) < distanciaSeguridad)
                conflicto = true;
             
            return conflicto;
        }

        // Devuelve el tiempo (en minutos) que le falta para llegar al destino
        public double TiempoHastaLlegada()
        { 
            return currentPosition.Distancia(finalPosition) / (velocidad / 60); 
        }

        // Devuelve la componente X de la velocidad (por minuto). Es 0 si ya ha llegado
        public double GetVelocidadX()
        {
            double hipotenusa = currentPosition.Distancia(finalPosition);
            double vx = 0;
            if (hipotenusa != 0)
            {
                double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
                vx = (velocidad / 60) * coseno;
            }
            return vx;
        }

        // Componente Y de la velocidad (igual que el seno de Move). 0 si ya ha llegado
        public double GetVelocidadY()
        {
            double hipotenusa = currentPosition.Distancia(finalPosition);
            double vy = 0;
            if (hipotenusa != 0)
            {
                double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;
                vy = (velocidad / 60) * seno;
            }
            return vy;
        }

        // Devuelve la posición del vuelo dentro de t minutos (si ya ha llegado, el destino)
        public Position PosicionEnTiempo(double t)
        {
            Position resultado = finalPosition;
            if (t < TiempoHastaLlegada())
            {
                double x = currentPosition.GetX() + GetVelocidadX() * t;
                double y = currentPosition.GetY() + GetVelocidadY() * t;
                resultado = new Position(x, y);
            }
            return resultado;
        }

        // Instante entre inicio y fin en el que este avión y b están más cerca y se calcula con la derivada de la distancia al cuadrado igualada a 0
        private double MinimoEnTramo(FlightPlan b, double inicio, double fin)
        {
            // Dónde están los dos al empezar el tramo
            Position pa = PosicionEnTiempo(inicio);
            Position pb = b.PosicionEnTiempo(inicio);

            // Velocidad de cada uno en el tramo (si ya ha llegado, está parado)
            double vax = 0;
            double vay = 0;
            double vbx = 0;
            double vby = 0;
            if (inicio < TiempoHastaLlegada())
            {
                vax = GetVelocidadX();
                vay = GetVelocidadY();
            }
            if (inicio < b.TiempoHastaLlegada())
            {
                vbx = b.GetVelocidadX();
                vby = b.GetVelocidadY();
            }

            // Posición y velocidad de b respecto a este avión
            double px = pb.GetX() - pa.GetX();
            double py = pb.GetY() - pa.GetY();
            double vx = vbx - vax;
            double vy = vby - vay;

            // d²(s) = (px + vx·s)² + (py + vy·s)²
            // Derivada: 2·(px + vx·s)·vx + 2·(py + vy·s)·vy = 0  ->  s = -(px·vx + py·vy) / (vx² + vy²)
            double s = 0;
            double v2 = vx * vx + vy * vy;
            if (v2 > 0)
            {
                s = -(px * vx + py * vy) / v2;
            }

            // El mínimo tiene que caer dentro del tramo
            if (s < 0)
            {
                s = 0;
            }
            if (s > fin - inicio)
            {
                s = fin - inicio;
            }
            return inicio + s;
        }

        // Calcula cuándo y a qué distancia pasarán más cerca este avión y b
        private void CalcularMinimo(FlightPlan b)
        {
            double primeraLlegada = Math.Min(TiempoHastaLlegada(), b.TiempoHastaLlegada());
            double ultimaLlegada = Math.Max(TiempoHastaLlegada(), b.TiempoHastaLlegada());

            // Tramo 1: desde ahora hasta que llega el primero
            minimoTiempo = MinimoEnTramo(b, 0, primeraLlegada);
            minimoDistancia = PosicionEnTiempo(minimoTiempo).Distancia(b.PosicionEnTiempo(minimoTiempo));

            // Tramo 2: desde que llega el primero hasta que llega el segundo
            double t2 = MinimoEnTramo(b, primeraLlegada, ultimaLlegada);
            double d2 = PosicionEnTiempo(t2).Distancia(b.PosicionEnTiempo(t2));
            if (d2 < minimoDistancia)
            {
                minimoDistancia = d2;
                minimoTiempo = t2;
            }
        }

        // Instante (en minutos) en el que los dos aviones están más cerca
        public double TiempoMinimo(FlightPlan b)
        {
            CalcularMinimo(b);
            return minimoTiempo;
        }

        // Distancia mínima a la que se acercarán los dos aviones
        public double DistanciaMinima(FlightPlan b)
        {
            CalcularMinimo(b);
            return minimoDistancia;
        }

        // Dice si que si sigue como van, los dos aviones entrarán en conflicto
        public bool HabraConflicto(FlightPlan b, double distanciaSeguridad)
        {
            return DistanciaMinima(b) < distanciaSeguridad;
        }

        // Calcula con la derivada las velocidades de este avión con las que pasaría justo a la distancia de seguridad del avión b (una frenando y otra acelerando).
        public List<double> VelocidadesSinConflicto(FlightPlan b, double D)
        {
            List<double> resultado = new List<double>();

            double hipotenusa = currentPosition.Distancia(finalPosition);
            if (hipotenusa == 0)
            {
                return resultado; // ya ha llegado: cambiar su velocidad no sirve
            }

            // u = dirección de este avión (vector de módulo 1)
            double ux = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
            double uy = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

            // P = posición relativa (este - b) y vB = velocidad del otro avión
            double px = currentPosition.GetX() - b.currentPosition.GetX();
            double py = currentPosition.GetY() - b.currentPosition.GetY();
            double vbx = b.GetVelocidadX();
            double vby = b.GetVelocidadY();

            // Con k = nueva velocidad / 60, la velocidad relativa es V = k·u - vB.
            // Con la derivada sale t* = -(P·V)/|V|² y la distancia mínima d_min² = (P×V)² / |V|².
            // Si pedimos d_min = D queda una ecuación de segundo grado en k: a·k² + bb·k + c = 0
            double c1 = px * uy - py * ux;      // P×u
            double c0 = px * vby - py * vbx;    // P×vB
            double uv = ux * vbx + uy * vby;    // u·vB
            double vb2 = vbx * vbx + vby * vby; // |vB|²

            double a = c1 * c1 - D * D;
            double bb = 2 * (D * D * uv - c1 * c0);
            double c = c0 * c0 - D * D * vb2;

            // Soluciones de la ecuación de segundo grado
            List<double> soluciones = new List<double>();
            if (a != 0)
            {
                double discriminante = bb * bb - 4 * a * c;
                if (discriminante >= 0)
                {
                    soluciones.Add((-bb + Math.Sqrt(discriminante)) / (2 * a));
                    soluciones.Add((-bb - Math.Sqrt(discriminante)) / (2 * a));
                }
            }
            else if (bb != 0)
            {
                soluciones.Add(-c / bb);
            }

            // Pasamos k a velocidad y probamos un 1% por debajo y por encima para no quedarnos justo en D
            for (int i = 0; i < soluciones.Count; i++)
            {
                double v = soluciones[i] * 60;
                if (VelocidadValida(v * 0.99))
                {
                    resultado.Add(v * 0.99);
                }
                if (VelocidadValida(v * 1.01))
                {
                    resultado.Add(v * 1.01);
                }
            }
            return resultado;
        }

        // Calcula los kg de combustible que gasta el vuelo por cada unidad de distancia. Recibe la velocidad y devuelve el consumo
        public double ConsumoPorDistancia(double v)
        {
            return constanteMotor / v + constanteAire * v * v;
        }

        // Calcula el combustible que gastará el vuelo desde donde está hasta su destino con su velocidad actual
        // No recibe nada y devuelve los kg de combustible (0 si ya ha llegado)
        public double CombustibleHastaDestino()
        {
            double distancia = currentPosition.Distancia(finalPosition);
            return distancia * ConsumoPorDistancia(velocidad);
        }

        // Calcula el CO2 que soltará el vuelo desde donde está hasta su destino. No recibe nada y devuelve los kg de CO2
        public double CO2HastaDestino()
        {
            return factorCO2 * CombustibleHastaDestino();
        }

        public void EscribeConsola()
        // escribe en consola los datos del plan de vuelo
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Velocidad: {0:F2}", velocidad);
            Console.WriteLine("Posición actual: ({0:F2},{1:F2})", currentPosition.GetX(), currentPosition.GetY());
            if (this.HasArrived()) 
            {
                Console.WriteLine("Ha llegado al destino ");
            }
            Console.WriteLine("******************************");
        }
    }
}

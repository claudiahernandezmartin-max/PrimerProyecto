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
        double xMaxima = 680;
        double yMaxima = 560;
        string compania = "Desconocida";
        int nivel = 300;            // nivel de vuelo en cientos de pies (300 = FL300 = 30.000 pies)
        int nivelInicial = 300;     // para volver al nivel de antes con «Originales»
        int nivelMinimo = 100;
        int nivelMaximo = 450;
        bool emergencia = false;    // true si el vuelo ha declarado emergencia (código 7700): tiene prioridad
        Position destinoOriginal = null;   // destino de antes de desviarse por emergencia (null = no se ha desviado)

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

        public bool CoordenadasValidas(double x, double y)
        {
            return x >= 0 && x <= xMaxima && y >= 0 && y <= yMaxima;
        }

        public bool PosicionesValidas()
        {
            return CoordenadasValidas(initialPosition.GetX(), initialPosition.GetY())
                && CoordenadasValidas(finalPosition.GetX(), finalPosition.GetY())
                && CoordenadasValidas(currentPosition.GetX(), currentPosition.GetY());
        }

        public double GetXMaxima()
        {
            return xMaxima;
        }

        public double GetYMaxima()
        {
            return yMaxima;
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

        // getter del atributo nivel
        public int GetNivel()
        {
            return nivel;
        }

        // setter del atributo nivel. Solo lo cambia si está entre el mínimo y el máximo
        // Devuelve true si lo ha cambiado y false si no
        public bool SetNivel(int nivel)
        {
            if (nivel < nivelMinimo || nivel > nivelMaximo)
            {
                return false;
            }
            this.nivel = nivel;
            return true;
        }

        // Vuelve a poner el nivel con el que se creó el vuelo
        public void RestaurarNivelInicial()
        {
            nivel = nivelInicial;
        }

        public int GetNivelMinimo()
        {
            return nivelMinimo;
        }

        public int GetNivelMaximo()
        {
            return nivelMaximo;
        }

        // getter del atributo emergencia
        public bool GetEmergencia()
        {
            return emergencia;
        }

        // setter del atributo emergencia (true = declarar, false = quitar)
        public void SetEmergencia(bool emergencia)
        {
            this.emergencia = emergencia;
        }
        // Dice si este vuelo y el vuelo b van a la misma altura: menos de 10 niveles (1.000 pies) de diferencia
        // Si no van a la misma altura, no puede haber conflicto entre ellos


        // Cambia el destino por la posición que recibe (la pista) y guarda el de antes.
        // Como Move va en línea recta hacia el destino, es el camino más directo posible
        public void DesviarA(Position pista)
        {
            destinoOriginal = finalPosition;
            finalPosition = pista;
        }

        // Vuelve a poner el destino de antes de desviarse. Si no se había desviado, no hace nada
        public void VolverDestinoOriginal()
        {
            if (destinoOriginal != null)
            {
                finalPosition = destinoOriginal;
                destinoOriginal = null;
            }
        }
        public bool MismoNivel(FlightPlan b)
        {
            return Math.Abs(nivel - b.nivel) < 10;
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
            if (MismoNivel(b) && this.currentPosition.Distancia(b.currentPosition) < distanciaSeguridad)
                conflicto = true;
             
            return conflicto;
        }

        // Devuelve el tiempo (en minutos) que le falta para llegar al destino
        public double TiempoHastaLlegada()
        { 
            return currentPosition.Distancia(finalPosition) / (velocidad / 60); 
        }

        // Devuelve la velocidad que tendría que llevar para llegar al destino dentro de los minutos que recibe
        public double VelocidadParaLlegarEn(double minutos)
        {
            return currentPosition.Distancia(finalPosition) / minutos * 60;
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

            // Velocidad de cada uno en el tramo (si ya ha llegado, está parado y vale 0)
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

            // Posición y velocidad de b vistas desde este avión
            double px = pb.GetX() - pa.GetX();
            double py = pb.GetY() - pa.GetY();
            double vx = vbx - vax;
            double vy = vby - vay;

            // La distancia al cuadrado después de s minutos es (px + vx * s) al cuadrado + (py + vy * s) al cuadrado.
            // Si derivamos e igualamos a 0, sale s = -(px * vx + py * vy) / (vx * vx + vy * vy)
            double s = 0;
            double velocidadRelativa = vx * vx + vy * vy;
            if (velocidadRelativa > 0)   // si es 0, van igual y la distancia no cambia: nos quedamos con s = 0
            {
                s = -(px * vx + py * vy) / velocidadRelativa;
            }

            // El instante tiene que estar dentro del tramo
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
            // Miramos cuál de los dos llega antes y cuál después
            double llegadaA = TiempoHastaLlegada();
            double llegadaB = b.TiempoHastaLlegada();
            double primeraLlegada = llegadaA;
            double ultimaLlegada = llegadaB;
            if (llegadaB < llegadaA)
            {
                primeraLlegada = llegadaB;
                ultimaLlegada = llegadaA;
            }

            // Tramo 1: desde ahora hasta que llega el primero (se mueven los dos)
            minimoTiempo = MinimoEnTramo(b, 0, primeraLlegada);
            minimoDistancia = PosicionEnTiempo(minimoTiempo).Distancia(b.PosicionEnTiempo(minimoTiempo));

            // Tramo 2: desde que llega el primero hasta que llega el segundo (uno ya está parado)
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

        // Dice si que si sigue como van, los dos aviones entrarán en conflicto (si van a distinto nivel, nunca)
        public bool HabraConflicto(FlightPlan b, double distanciaSeguridad)
        {
            return MismoNivel(b) && DistanciaMinima(b) < distanciaSeguridad;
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

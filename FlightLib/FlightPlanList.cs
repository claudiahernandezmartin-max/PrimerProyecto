using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlanList
    {
        List<FlightPlan> vuelos = new List<FlightPlan>(); // antes era un vector de 10

        Stack<List<Position>> historial = new Stack<List<Position>>();

        List<Tormenta> tormentas = new List<Tormenta>();   // tormentas que hay en el espacio aéreo
        int maxTormentas = 5;                              // no se pueden poner más
        double tiempoUltimoCiclo = 0;                      // tiempo del último Mover, para que Deshacer devuelva las tormentas

        // Datos del conflicto futuro encontrado (los rellena BuscarConflictoFuturo)
        int conflictoA = -1;
        int conflictoB = -1;
        double conflictoDistancia = 0;
        double conflictoTiempo = 0;

        // Datos de la pareja de vuelos más cercana (los rellena DistanciaMinimaActual)
        int parejaA = -1;
        int parejaB = -1;

        // Añade un vuelo al final de la lista
        public void AddFlightPlan(FlightPlan p)
        {
            vuelos.Add(p);
        }

        // Devuelve el vuelo de la posición i, o null si no existe
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= vuelos.Count)
            {
                return null;
            }

            return vuelos[i];
        }

        // Devuelve el número de vuelos de la lista
        public int GetNumber()
        {
            return vuelos.Count;
        }

        // Borra los vuelos guardados para poder meter los nuevos
        public void Vaciar()
        {
            vuelos.Clear();
            historial.Clear();
        }

        // Carga los vuelos del fichero. Cada línea tiene: id compania xi yi xf yf velocidad (y xa ya nivel si se guardó a mitad de simulación)
        // Recibe el nombre del fichero
        // Devuelve 0 si va bien, -1 si no existe o no se puede abrir, -2 si hay datos mal escritos y -3 si hay una velocidad no permitida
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
                    lineas.Add(linea.Trim());   // Trim quita los espacios del principio y del final
                    linea = r.ReadLine();
                }
                r.Close();
            }
            catch (Exception)
            {
                return -1;
            }

            // 2. Convertimos cada línea en un vuelo. Solo cambiamos la lista si todo el fichero está bien
            List<FlightPlan> nuevos = new List<FlightPlan>();
            try
            {
                for (int i = 0; i < lineas.Count; i++)
                {
                    string[] trozos = lineas[i].Split(' ');
                    // 7 datos si es un fichero normal, 9 si se guardó a mitad y 10 si además lleva el nivel
                    if (trozos.Length == 7 || trozos.Length == 9 || trozos.Length == 10)
                    {
                        double velocidad = Convert.ToDouble(trozos[6]);
                        FlightPlan plan = new FlightPlan(trozos[0], Convert.ToDouble(trozos[2]), Convert.ToDouble(trozos[3]),
                                                         Convert.ToDouble(trozos[4]), Convert.ToDouble(trozos[5]), velocidad);
                        if (plan.VelocidadValida(velocidad) == false)
                        {
                            return -3;
                        }
                        plan.SetCompania(trozos[1]);

                        // Si se guardó a mitad, el vuelo sigue desde donde estaba
                        if (trozos.Length == 9 || trozos.Length == 10)
                        {
                            plan.SetCurrentPosition(new Position(Convert.ToDouble(trozos[7]), Convert.ToDouble(trozos[8])));
                        }

                        // Si lleva el nivel, se lo ponemos (si no, se queda en el de por defecto)
                        if (trozos.Length == 10)
                        {
                            if (plan.SetNivel(Convert.ToInt32(trozos[9])) == false)
                            {
                                return -2;   // nivel fuera de los permitidos
                            }
                        }
                        if (plan.PosicionesValidas() == false)
                        {
                            return -4;
                        }
                        nuevos.Add(plan);
                    }
                    else if (lineas[i] != "")   // las líneas vacías se saltan; las demás están mal
                    {
                        return -2;
                    }
                }
            }
            catch (Exception)   // letras, números enormes, etc.
            {
                return -2;
            }

            vuelos = nuevos;
            historial.Clear();
            return 0;
        }

        // Guarda los vuelos en el fichero, uno por línea: id compania xi yi xf yf velocidad xa ya nivel
        // (xa ya = posición actual, para poder continuar la simulación otro día)
        // Recibe el nombre del fichero. Devuelve true si se ha podido guardar y false si no
        public bool GuardarFichero(string nombreFichero)
        {
            try
            {
                StreamWriter w = new StreamWriter(nombreFichero);
                for (int i = 0; i < vuelos.Count; i++)
                {
                    FlightPlan p = vuelos[i];
                    w.WriteLine(p.GetId() + " " + p.GetCompania() + " " + p.GetInitialPosition().GetX() + " " + p.GetInitialPosition().GetY()
                        + " " + p.GetFinalPosition().GetX() + " " + p.GetFinalPosition().GetY() + " " + p.GetVelocidad()
                        + " " + p.GetCurrentPosition().GetX() + " " + p.GetCurrentPosition().GetY() + " " + p.GetNivel());
                }
                w.Close();   // sin Close el fichero se queda vacío
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Mueve un ciclo todos los vuelos que no han llegado, pero antes de mover guarda las posiciones en el historial para poder deshacer
        public void Mover(double tiempo)
        {
            if (TodosHanLlegado() == true)
            {
                return; // no hay nada que mover ni que guardar
            }

            // Guardamos dónde está cada avión ahora
            List<Position> posiciones = new List<Position>();
            for (int i = 0; i < vuelos.Count; i++)
            {
                posiciones.Add(vuelos[i].GetCurrentPosition());
            }
            historial.Push(posiciones);

            // Movemos los que no han llegado. Dentro de una tormenta van a mitad de velocidad
            for (int i = 0; i < vuelos.Count; i++)
            {
                if (vuelos[i].HasArrived() == false)
                {
                    if (EnTormenta(i) == true)
                    {
                        vuelos[i].Move(tiempo / 2);
                    }
                    else
                    {
                        vuelos[i].Move(tiempo);
                    }
                }
            }

            // Después se mueven las tormentas con el viento
            for (int t = 0; t < tormentas.Count; t++)
            {
                tormentas[t].Mover(tiempo);
            }
            tiempoUltimoCiclo = tiempo;
        }

        // Deshace el último paso, vuelve a poner cada avión donde estaba antes de moverse
        public bool Deshacer()
        {
            if (historial.Count == 0)
            {
                return false;
            }

            List<Position> posiciones = historial.Pop();
            for (int i = 0; i < vuelos.Count; i++)
            {
                vuelos[i].SetCurrentPosition(posiciones[i]);
            }

            // Las tormentas vuelven también al sitio de antes
            for (int t = 0; t < tormentas.Count; t++)
            {
                tormentas[t].VolverAtras(tiempoUltimoCiclo);
            }
            return true;
        }

        // Dice si todos los vuelos han llegado a su destino
        // Devuelve true si han llegado todos
        public bool TodosHanLlegado()
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                if (vuelos[i].HasArrived() == false)
                {
                    return false;
                }
            }
            return true;
        }

        // Reloj de la simulación
        // Devuelve cuántos ciclos se han hecho desde el principio. Son los mismos pasos que se guardan para Deshacer
        public int GetCiclos()
        {
            return historial.Count;
        }

        // Devuelve la hora de la simulación en minutos desde las 00:00. La simulación empieza a las 08:00
        // Recibe la duración de un ciclo en minutos
        public double MinutosReloj(double tiempoCiclo)
        {
            return 8 * 60 + GetCiclos() * tiempoCiclo;
        }

        // Pasa unos minutos desde las 00:00 a texto con el formato hh:mm (por ejemplo, 494 minutos son "08:14")
        // Recibe los minutos y devuelve el texto
        public string HoraTexto(double minutos)
        {
            int total = Convert.ToInt32(minutos);   // redondeamos al minuto
            int horas = (total / 60) % 24;           // % 24: después de las 23:59 vuelve a las 00:00
            int resto = total % 60;

            string textoHoras = horas.ToString();
            if (horas < 10)
            {
                textoHoras = "0" + textoHoras;
            }
            string textoMinutos = resto.ToString();
            if (resto < 10)
            {
                textoMinutos = "0" + textoMinutos;
            }
            return textoHoras + ":" + textoMinutos;
        }

        // Vuelve a poner todos los vuelos en su posición inicial y borra el historial
        public void Restart()
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                vuelos[i].Restart();
            }
            for (int t = 0; t < tormentas.Count; t++)
            {
                tormentas[t].Restart();
            }
            historial.Clear();
        }

        // Añade una tormenta a la lista
        // Recibe la tormenta y devuelve false si ya hay el máximo de tormentas
        public bool AnadirTormenta(Tormenta t)
        {
            if (tormentas.Count >= maxTormentas)
            {
                return false;
            }
            tormentas.Add(t);
            return true;
        }

        // Quita todas las tormentas
        public void QuitarTormentas()
        {
            tormentas.Clear();
        }

        // Devuelve el número de tormentas que hay
        public int GetNumTormentas()
        {
            return tormentas.Count;
        }

        // Devuelve la tormenta de la posición i, o null si no existe
        public Tormenta GetTormenta(int i)
        {
            if (i < 0 || i >= tormentas.Count)
            {
                return null;
            }
            return tormentas[i];
        }

        // Dice si el vuelo de la posición i está dentro de alguna tormenta
        // Devuelve true si está dentro de alguna
        public bool EnTormenta(int i)
        {
            for (int t = 0; t < tormentas.Count; t++)
            {
                if (tormentas[t].Contiene(vuelos[i].GetCurrentPosition()) == true)
                {
                    return true;
                }
            }
            return false;
        }

        // Vuelve a poner a cada vuelo la velocidad con la que se creó
        public void RestaurarVelocidadesIniciales()
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                vuelos[i].RestaurarVelocidadInicial();
                vuelos[i].RestaurarNivelInicial();
            }
        }

        // Devuelve un vector con el nivel de cada vuelo
        public int[] GetNiveles()
        {
            int[] n = new int[vuelos.Count];
            for (int i = 0; i < vuelos.Count; i++)
            {
                n[i] = vuelos[i].GetNivel();
            }
            return n;
        }

        // Pone a cada vuelo el nivel que hay en el vector n
        public void SetNiveles(int[] n)
        {
            for (int i = 0; i < vuelos.Count && i < n.Length; i++)
            {
                vuelos[i].SetNivel(n[i]);
            }
        }

        // Devuelve un vector con la velocidad de cada vuelo
        public double[] GetVelocidades()
        {
            double[] v = new double[vuelos.Count];
            for (int i = 0; i < vuelos.Count; i++)
                v[i] = vuelos[i].GetVelocidad();
            return v;
        }

        // Pone a cada vuelo la velocidad que hay en el vector v
        public void SetVelocidades(double[] v)
        {
            for (int i = 0; i < vuelos.Count && i < v.Length; i++)
                vuelos[i].SetVelocidad(v[i]);
        }

        // Conflicto AHORA (para pintar en rojo)
        public bool EnConflicto(int i, double D)
        {
            for (int j = 0; j < vuelos.Count; j++)
            {
                if (j != i && vuelos[i].Conflicto(vuelos[j], D))
                    return true;
            }
            return false;

        }

        // Devuelve true si ahora mismo hay algún vuelo en conflicto
        public bool HayConflicto(double D)
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                if (EnConflicto(i, D) == true)
                {
                    return true;
                }
            }
            return false;
        }

        // Busca la primera pareja de vuelos que entrará en conflicto si siguen como van
        // Guarda la pareja, la distancia mínima y el instante, lo miramos con los Get de abajo
        // Devuelve true si ha encontrado alguna
        public bool BuscarConflictoFuturo(double D)
        {
            conflictoA = -1;
            conflictoB = -1;
            conflictoDistancia = 0;
            conflictoTiempo = 0;

            // Con tormentas la fórmula no sirve, porque frenan a los aviones: simulamos hacia delante
            if (tormentas.Count > 0)
            {
                return BuscarConflictoSimulando(D);
            }

            for (int i = 0; i < vuelos.Count; i++)
            {
                for (int j = i + 1; j < vuelos.Count; j++)
                {
                    double d = vuelos[i].DistanciaMinima(vuelos[j]);
                    if (vuelos[i].MismoNivel(vuelos[j]) && d < D)
                    {
                        conflictoA = i;
                        conflictoB = j;
                        conflictoDistancia = d;
                        conflictoTiempo = vuelos[i].TiempoMinimo(vuelos[j]);
                        return true;
                    }
                }
            }
            return false;
        }

        public int GetConflictoA()
        {
            return conflictoA;
        }

        public int GetConflictoB()
        {
            return conflictoB;
        }

        public double GetConflictoDistancia()
        {
            return conflictoDistancia;
        }

        public double GetConflictoTiempo()
        {
            return conflictoTiempo;
        }

        // Cuenta cuántas parejas de vuelos entrarán en conflicto y devuelve el número
        public int ContarConflictosFuturos(double D)
        {
            int n = 0;
            for (int i = 0; i < vuelos.Count; i++)
            {
                for (int j = i + 1; j < vuelos.Count; j++)
                {
                    if (vuelos[i].HabraConflicto(vuelos[j], D))
                    {
                        n++;
                    }
                }
            }
            return n;
        }

        // Cuenta con cuántos vuelos entrará en conflicto el vuelo f, mirando solo los vuelos de la posición 0 hasta "hasta" (sin incluirlo)
        private int ConflictosDe(int f, double D, int hasta)
        {
            int n = 0;
            for (int j = 0; j < hasta; j++)
            {
                if (j != f && vuelos[f].HabraConflicto(vuelos[j], D))
                {
                    n++;
                }
            }
            return n;
        }

        // Cuenta con cuántos vuelos entrará en conflicto el vuelo i, mirando todos los vuelos de la lista
        // Recibe la posición del vuelo y la distancia de seguridad y devuelve el número de conflictos
        public int ConflictosDeVuelo(int i, double D)
        {
            return ConflictosDe(i, D, vuelos.Count);
        }

        // Busca con la derivada una velocidad para el vuelo f que le quite conflictos
        private bool MejorarVuelo(int f, double D, int hasta)
        {
            // Un vuelo en emergencia tiene prioridad: no se le toca, se les cambia a los demás
            if (vuelos[f].GetEmergencia() == true)
            {
                return false;
            }
            double original = vuelos[f].GetVelocidad();
            int mejorConflictos = ConflictosDe(f, D, hasta);
            double mejorVelocidad = -1;   // -1 = todavía no hemos encontrado ninguna mejor

            double paso = 0.5;
            while (paso < vuelos[f].GetVelocidadMaxima() && mejorConflictos > 0)
            {
                // Probamos frenando (SetVelocidad devuelve false si la velocidad no está permitida)
                if (vuelos[f].SetVelocidad(original - paso) == true)
                {
                    int conflictosFrenando = ConflictosDe(f, D, hasta);
                    if (conflictosFrenando < mejorConflictos)
                    {
                        mejorConflictos = conflictosFrenando;
                        mejorVelocidad = original - paso;
                    }
                }

                // Probamos acelerando
                if (vuelos[f].SetVelocidad(original + paso) == true)
                {
                    int conflictosAcelerando = ConflictosDe(f, D, hasta);
                    if (conflictosAcelerando < mejorConflictos)
                    {
                        mejorConflictos = conflictosAcelerando;
                        mejorVelocidad = original + paso;
                    }
                }

                paso = paso + 0.5;
            }

            // Dejamos la mejor velocidad que hemos encontrado o, si no hay ninguna mejor, la que tenía
            if (mejorVelocidad > 0)
            {
                vuelos[f].SetVelocidad(mejorVelocidad);
                return true;
            }
            vuelos[f].SetVelocidad(original);
            return false;
        }

        // Busca el primer conflicto simulando hacia delante con Mover, que ya frena a los aviones dentro de las tormentas.
        // Avanza de minuto en minuto y al acabar lo deshace todo, así que los aviones y las tormentas se quedan como estaban.
        // Recibe la distancia de seguridad. Devuelve true si habrá conflicto y guarda la pareja, la distancia y el tiempo
        private bool BuscarConflictoSimulando(double D)
        {
            conflictoA = -1;
            conflictoB = -1;
            conflictoDistancia = 0;
            conflictoTiempo = 0;

            double cicloGuardado = tiempoUltimoCiclo;   // Deshacer lo usa para las tormentas: lo dejamos como estaba
            int pasos = 0;
            bool encontrado = false;
            while (encontrado == false && TodosHanLlegado() == false && pasos < 2000)
            {
                Mover(1);
                pasos++;
                for (int i = 0; i < vuelos.Count && encontrado == false; i++)
                {
                    for (int j = i + 1; j < vuelos.Count && encontrado == false; j++)
                    {
                        // Dos aviones ya parados en su destino no cuentan como conflicto
                        bool algunoVolando = vuelos[i].HasArrived() == false || vuelos[j].HasArrived() == false;
                        if (algunoVolando == true && vuelos[i].Conflicto(vuelos[j], D) == true)
                        {
                            conflictoA = i;
                            conflictoB = j;
                            conflictoDistancia = vuelos[i].GetCurrentPosition().Distancia(vuelos[j].GetCurrentPosition());
                            conflictoTiempo = pasos;   // minutos
                            encontrado = true;
                        }
                    }
                }
            }

            // Volvemos atrás todos los pasos simulados
            for (int k = 0; k < pasos; k++)
            {
                Deshacer();
            }
            tiempoUltimoCiclo = cicloGuardado;
            return encontrado;
        }

        // Con tormentas: mientras la simulación encuentre un conflicto, sube o baja 2.000 pies a uno de los dos aviones
        // Recibe la distancia de seguridad. Devuelve 1 si queda algún conflicto sin arreglar y 0 si no
        private int ResolverTormentasConNiveles(double D)
        {
            int intentos = 0;
            while (BuscarConflictoSimulando(D) == true && intentos < vuelos.Count * 2)
            {
                if (SubirOBajar(conflictoB) == false)
                {
                    if (SubirOBajar(conflictoA) == false)
                    {
                        return 1;   // los dos están en emergencia o en el nivel máximo y mínimo
                    }
                }
                intentos++;
            }

            if (BuscarConflictoSimulando(D) == true)
            {
                return 1;
            }
            return 0;
        }

        // Sube 2.000 pies el vuelo f o, si no se puede, lo baja. Si está en emergencia no se le toca
        // Recibe la posición del vuelo. Devuelve true si le ha cambiado el nivel
        private bool SubirOBajar(int f)
        {
            if (vuelos[f].GetEmergencia() == true)
            {
                return false;
            }
            int original = vuelos[f].GetNivel();
            if (vuelos[f].SetNivel(original + 20) == true)
            {
                return true;
            }
            if (vuelos[f].SetNivel(original - 20) == true)
            {
                return true;
            }
            return false;
        }

        // Propone velocidades nuevas para quitar todos los conflictos que se puedan.
        // Recibe la distancia de seguridad. Devuelve cuántos conflictos quedan sin resolver
        public int ResolverConflictos(double D)
        {
            // Primera vuelta: cada vuelo intenta no tener conflicto con los que van antes que él en la lista
            for (int k = 1; k < vuelos.Count; k++)
            {
                if (ConflictosDe(k, D, k) > 0)
                {
                    MejorarVuelo(k, D, k);
                }
            }

            // Después, mientras se consiga arreglar algo, repasamos las parejas que siguen en conflicto.
            // Siempre acaba: cada cambio deja menos conflictos que antes y no pueden bajar de 0
            bool hayCambios = true;
            while (hayCambios == true)
            {
                hayCambios = false;
                for (int i = 0; i < vuelos.Count; i++)
                {
                    for (int j = i + 1; j < vuelos.Count; j++)
                    {
                        if (vuelos[i].HabraConflicto(vuelos[j], D) == true)
                        {
                            // Primero probamos cambiando el segundo vuelo y, si no se puede, el primero
                            if (MejorarVuelo(j, D, vuelos.Count) == true)
                            {
                                hayCambios = true;
                            }
                            else if (MejorarVuelo(i, D, vuelos.Count) == true)
                            {
                                hayCambios = true;
                            }
                        }
                    }
                }
            }
            // Con tormentas, lo que no ve la fórmula se arregla subiendo o bajando aviones
            if (tormentas.Count > 0)
            {
                return ResolverTormentasConNiveles(D);
            }
            return ContarConflictosFuturos(D);
        }

        // Para los conflictos que no se arreglan con la velocidad: prueba a subir 20 niveles (2.000 pies)
        // uno de los dos vuelos y, si no sirve, a bajarlo 20. Primero el segundo vuelo y luego el primero.
        // Recibe la distancia de seguridad. Devuelve cuántos conflictos quedan sin resolver
        public int ResolverConNiveles(double D)
        {
            for (int i = 0; i < vuelos.Count; i++)
            {
                for (int j = i + 1; j < vuelos.Count; j++)
                {
                    if (vuelos[i].HabraConflicto(vuelos[j], D) == true)
                    {
                        if (CambiarNivel(j, D) == false)
                        {
                            CambiarNivel(i, D);
                        }
                    }
                }
            }
            return ContarConflictosFuturos(D);
        }

        // Prueba a subir y a bajar 20 niveles el vuelo f. Se queda con el cambio si el vuelo tiene menos conflictos que antes
        // Devuelve true si lo ha cambiado y false si lo ha dejado como estaba
        private bool CambiarNivel(int f, double D)
        {
            // Un vuelo en emergencia tiene prioridad: no se le toca, se les cambia a los demás
            if (vuelos[f].GetEmergencia() == true)
            {
                return false;
            }
            int original = vuelos[f].GetNivel();
            int conflictosAntes = ConflictosDeVuelo(f, D);

            // Probamos subiendo (SetNivel devuelve false si el nivel no está permitido)
            if (vuelos[f].SetNivel(original + 20) == true)
            {
                if (ConflictosDeVuelo(f, D) < conflictosAntes)
                {
                    return true;
                }
            }

            // Probamos bajando
            if (vuelos[f].SetNivel(original - 20) == true)
            {
                if (ConflictosDeVuelo(f, D) < conflictosAntes)
                {
                    return true;
                }
            }

            // No ha servido: lo dejamos como estaba
            vuelos[f].SetNivel(original);
            return false;
        }

        // Suma el combustible que gastarán todos los vuelos hasta su destino. No recibe nada y devuelve los kg
        public double CombustibleTotal()
        {
            double total = 0;
            for (int i = 0; i < vuelos.Count; i++)
            {
                total = total + vuelos[i].CombustibleHastaDestino();
            }
            return total;
        }

        // Suma el CO2 que soltarán todos los vuelos hasta su destino. No recibe nada y devuelve los kg
        public double CO2Total()
        {
            double total = 0;
            for (int i = 0; i < vuelos.Count; i++)
            {
                total = total + vuelos[i].CO2HastaDestino();
            }
            return total;
        }

        // Devuelve un vector con el combustible que gastará cada vuelo hasta su destino
        public double[] GetCombustibleDeCadaVuelo()
        {
            double[] c = new double[vuelos.Count];
            for (int i = 0; i < vuelos.Count; i++)
            {
                c[i] = vuelos[i].CombustibleHastaDestino();
            }
            return c;
        }

        // Devuelve un vector con el CO2 que soltará cada vuelo hasta su destino
        public double[] GetCO2DeCadaVuelo()
        {
            double[] c = new double[vuelos.Count];
            for (int i = 0; i < vuelos.Count; i++)
            {
                c[i] = vuelos[i].CO2HastaDestino();
            }
            return c;
        }
        // Escribe en un fichero los vuelos que han cambiado de velocidad: identificador, velocidad de antes y de después,
        // compañía, teléfono, email y kg de combustible de más
        // Recibe el nombre del fichero, las velocidades y el combustible de cada vuelo antes de los cambios y el gestor de compañías
        // Devuelve true si se ha podido escribir y false si no
        public bool GuardarCambiosVelocidad(string nombreFichero, double[] velocidadesAntes, double[] combustibleAntes, GestionCompanias gestor)
        {
            try
            {
                StreamWriter w = new StreamWriter(nombreFichero);
                w.WriteLine("Vuelo Antes Despues Compania Telefono Email CombustibleDeMas(kg)");
                for (int i = 0; i < vuelos.Count; i++)
                {
                    if (vuelos[i].GetVelocidad() != velocidadesAntes[i])
                    {
                        string compania = vuelos[i].GetCompania();
                        double deMas = vuelos[i].CombustibleHastaDestino() - combustibleAntes[i];
                        w.WriteLine(vuelos[i].GetId() + " " + velocidadesAntes[i].ToString("F2") + " " + vuelos[i].GetVelocidad().ToString("F2")
                            + " " + compania + " " + gestor.BuscarTelefono(compania) + " " + gestor.BuscarEmail(compania)
                            + " " + deMas.ToString("F0"));
                    }
                }
                w.Close();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Lee un fichero de texto entero. Recibe el nombre del fichero y devuelve su texto, o null si no se puede abrir
        public string LeerInforme(string nombreFichero)
        {
            string texto = "";
            try
            {
                StreamReader r = new StreamReader(nombreFichero);
                string linea = r.ReadLine();
                while (linea != null)
                {
                    texto = texto + linea + "\n";
                    linea = r.ReadLine();
                }
                r.Close();
            }
            catch (Exception)
            {
                return null;
            }
            return texto;
        }

        // Distancia actual entre la pareja de vuelos más cercana
        public double DistanciaMinimaActual()
        {
            parejaA = -1;
            parejaB = -1;
            double minima = -1;   // -1 = todavía no hemos mirado ninguna pareja

            for (int i = 0; i < vuelos.Count; i++)
            {
                for (int j = i + 1; j < vuelos.Count; j++)
                {
                    double d = vuelos[i].GetCurrentPosition().Distancia(vuelos[j].GetCurrentPosition());
                    if (minima == -1 || d < minima)
                    {
                        minima = d;
                        parejaA = i;
                        parejaB = j;
                    }
                }
            }
            return minima;
        }

        public int GetParejaA()
        {
            return parejaA;
        }

        public int GetParejaB()
        {
            return parejaB;
        }

        // Escribe en la consola los datos de todos los vuelos
        public void EscribeConsola()
        {
            int i = 0;
            while (i < vuelos.Count)
            {
                vuelos[i].EscribeConsola();
                i++;
            }
        }
    }
}
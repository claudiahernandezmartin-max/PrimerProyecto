using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class Simulation : Form
    {
        FlightPlanList lista;          // en vez de plan1 y plan2: sirve para 2 o más vuelos
        double distanciaSeguridad;
        double tiempoCiclo;

        List<PictureBox> aviones = new List<PictureBox>();   // un PictureBox por vuelo
        int tamanoAvion = 32;   // lado en píxeles de cada PictureBox
        bool conflictoAvisado = false;   // para avisar del conflicto solo antes del primer paso
        Estilo estilo = new Estilo();   // colores y dibujos de la simulación
        Grabacion grabacion = new Grabacion();   // caja negra: una foto por ciclo
        GestionCompanias gestorCompanias = new GestionCompanias("Todos los documentos\\usuarios.db");   // Persona 1: para guardar las estadísticas
        MapaRiesgo mapa;                //zonas donde los aviones han pasado demasiado cerca
        bool mostrarMapa = false;       //true si el mapa de riesgo se ve
        Color colorRiesgoBajo = Color.FromArgb(110, Color.Green);
        Color colorRiesgoMedio = Color.FromArgb(130, Color.Gold);
        Color colorRiesgoAlto = Color.FromArgb(130, Color.Red);

        bool esperandoTormenta = false;   // true después de pulsar «Añadir tormenta», hasta el clic en el panel
        double radioNuevo;                // datos de la tormenta que se va a poner
        double vientoXNuevo;
        double vientoYNuevo;
        bool modoRadar = false;   // true = se ve la pantalla de radar
        int anguloRadar = 0;      // ángulo de la línea que gira, en grados
        Aeropuerto aeropuerto = new Aeropuerto();   // pista y rutas de llegada (STAR)
        bool hayAeropuerto = false;                 // true si se ha podido leer aeropuerto.txt
        bool parpadeo = false;   // Cambia en cada tic para que los aviones en emergencia parpadeen
        bool esperandoEmergencia = false;   // True después de pulsar «Emergencia», hasta el clic en un avión
        public Simulation(FlightPlanList lista, double distanciaSeguridad, double tiempoCiclo)
        {
            InitializeComponent();
            AplicarEstilo();

            this.lista = lista;
            this.distanciaSeguridad = distanciaSeguridad;
            this.tiempoCiclo = tiempoCiclo;
            mapa = new MapaRiesgo(panelSimulacion.Width, panelSimulacion.Height);
            if (aeropuerto.CargarFichero("Todos los documentos\\aeropuerto.txt") == 0)
            {
                hayAeropuerto = true;
            }

            CrearAviones();
            ColocarAviones();
            CargarTablaVelocidades();
            EmpezarGrabacion();
            ActualizarEstado();
        }

        // Aspecto de la ventana: cabecera, botones con icono y tabla con los colores del programa
        private void AplicarEstilo()
        {
            estilo.PonerDialogo(this, "Simulación");
            panelSimulacion.BackColor = Color.White;

            estilo.PonerBotonConIcono(buttonIniciar, "play", true);
            estilo.PonerBotonConIcono(buttonDetener, "stop", false);
            estilo.PonerBotonConIcono(buttonMover, "mover", false);
            buttonDeshacer.Text = "Deshacer";
            estilo.PonerBotonConIcono(buttonDeshacer, "atras", false);
            estilo.PonerBotonConIcono(button1, "restart", false);
            estilo.PonerBotonConIcono(buttonGuardar, "guardar", false);
            estilo.PonerBotonConIcono(buttonCajaNegra, "guardar", false);
            estilo.PonerBotonConIcono(buttonVelocidadesOriginales, "restart", false);
            estilo.PonerBotonConIcono(buttonVerDatos, "datos", false);
            estilo.PonerBotonConIcono(Conflicte, "alerta", false);
            estilo.PonerBotonConIcono(buttonMapa, "alerta", false);
            estilo.PonerBotonConIcono(buttonAnadirTormenta, "alerta", false);    // Persona 4
            estilo.PonerBotonConIcono(buttonQuitarTormentas, "restart", false);  // Persona 4
            estilo.PonerBotonConIcono(buttonEmergencia, "alerta", false);       // Persona 4
            estilo.PonerEtiqueta(labelTormenta);
            labelTormenta.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            labelTormenta.ForeColor = Color.DimGray;
            estilo.PonerBotonSecundario(buttonRadar);
            // Los dos botones de abajo comparten fila: letra algo más pequeña para que el texto quepa entero
            estilo.PonerBotonSecundario(buttonSecuencia);
            estilo.PonerBotonSecundario(buttonInformeCambios);
            buttonSecuencia.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            buttonInformeCambios.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            estilo.PonerEtiqueta(label1);
            label1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            estilo.PonerEtiqueta(labelDistancia);
            estilo.PonerEtiqueta(labelEstado);
            estilo.PonerEtiqueta(labelHora);
            labelHora.Font = new Font("Segoe UI", 12, FontStyle.Bold);   // reloj de la simulación
            labelEstado.Font = new Font("Segoe UI", 10, FontStyle.Bold);   // el color lo pone ActualizarEstado
            estilo.PonerTabla(dataGridViewVelocidades);

            estilo.PonerCabecera(this, "Simulación", "Controla los vuelos y detecta conflictos", true);
            // Frase de ayuda debajo de los botones para encontrar las distancias entre aviones
            Label ayudaDistancias = new Label();
            ayudaDistancias.Text = "Distancias entre aviones: pulsa «Ver datos» y elige un vuelo";
            ayudaDistancias.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            ayudaDistancias.ForeColor = Color.FromArgb(100, 110, 125);
            ayudaDistancias.AutoSize = false;
            ayudaDistancias.Location = new Point(buttonVelocidadesOriginales.Left, buttonVerDatos.Bottom + 3);
            ayudaDistancias.Size = new Size(410, 18);
            this.Controls.Add(ayudaDistancias);

        }

        private void panelSimulacion_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // bordes suaves

            if (modoRadar == true)
            {
                DibujarRadar(g);
                return;   // en modo radar no se dibuja la vista normal
            }

            // Cuadrícula suave (cada 50 unidades) y borde del panel
            estilo.DibujarCuadricula(g, panelSimulacion.Width, panelSimulacion.Height, 50);
            g.DrawRectangle(Pens.LightSteelBlue, 0, 0,
                panelSimulacion.Width - 1,
                panelSimulacion.Height - 1);

            // El mapa va debajo de los aviones
            if (mostrarMapa == true)
            {
                DibujarMapaRiesgo(g);
            }

            // Aeropuerto con su pista y sus STAR
            if (hayAeropuerto == true)
            {
                DibujarAeropuerto(g);
            }

            // Tormentas, encima del mapa y debajo de los aviones
            DibujarTormentas(g);

            // Radio = D/2: si dos elipses se tocan, están a menos de la distancia de seguridad
            float radio = (float)(distanciaSeguridad / 2);

            int i = 0;
            while (i < lista.GetNumber())
            {
                FlightPlan plan = lista.GetFlightPlan(i);

                // Colores alternos de la clase Estilo
                Color color = estilo.GetColorAvion(i);

                // Trayectoria (línea a rayas). En emergencia: la ruta nueva, de donde está hasta la pista, en rojo
                Position inicio = plan.GetInitialPosition();
                Position final = plan.GetFinalPosition();
                Color colorRuta = color;
                if (plan.GetEmergencia() == true)
                {
                    inicio = plan.GetCurrentPosition();
                    colorRuta = Color.Red;
                }
                g.DrawLine(estilo.LapizTrayectoria(colorRuta),
                    (float)inicio.GetX(), (float)inicio.GetY(),
                    (float)final.GetX(), (float)final.GetY());
                // Posición actual
                float x = (float)plan.GetCurrentPosition().GetX();
                float y = (float)plan.GetCurrentPosition().GetY();

                // Elipse de seguridad: en ROJO si este vuelo está en conflicto ahora
                Color colorElipse = color;
                if (lista.EnConflicto(i, distanciaSeguridad))
                {
                    colorElipse = Color.Red;
                }
                // En emergencia la elipse se pone roja un tic sí y otro no
                if (plan.GetEmergencia() == true && parpadeo == true)
                {
                    colorElipse = Color.Red;
                }
                g.FillEllipse(estilo.PincelSuave(colorElipse), x - radio, y - radio, radio * 2, radio * 2);
                g.DrawEllipse(estilo.LapizElipse(colorElipse), x - radio, y - radio, radio * 2, radio * 2);

                // Identificador y nivel de vuelo al lado del avión
                g.DrawString(plan.GetId() + "\nFL" + plan.GetNivel(), estilo.GetFuenteNormal(), new SolidBrush(color), x + 12, y + 8);
                if (plan.GetEmergencia() == true)
                {
                    g.DrawString("MAYDAY 7700", estilo.GetFuenteNormal(), Brushes.Red, x + 12, y - 12);
                }
                i++;
            }
        }

        // Antes del primer paso avisa si habrá conflicto y pregunta si se proponen cambios de velocidad (solo una vez)
        private void AvisarConflictoAlEmpezar()
        {
            if (conflictoAvisado == true)
            {
                return;
            }
            conflictoAvisado = true;

            if (lista.BuscarConflictoFuturo(distanciaSeguridad))
            {
                int a = lista.GetConflictoA();
                int b = lista.GetConflictoB();
                DialogResult respuesta = MessageBox.Show(
                    "Los vuelos " + lista.GetFlightPlan(a).GetId() + " y " + lista.GetFlightPlan(b).GetId()
                    + " entrarán en conflicto: se acercarán a " + lista.GetConflictoDistancia().ToString("F2")
                    + " (la distancia de seguridad es " + distanciaSeguridad.ToString("F2") + ") dentro de "
                    + (lista.GetConflictoTiempo() / tiempoCiclo).ToString("F1") + " ciclos.\n\n¿Quieres que te proponga cambios de velocidad?",
                    "Conflicto detectado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    ProponerCambiosVelocidad();
                }
            }
        }

        // Botón Mover: avanza un ciclo todos los vuelos que no han llegado
        private void button1_Click(object sender, EventArgs e)
        {
            AvisarConflictoAlEmpezar();
            int ciclosAntes = lista.GetCiclos();   // Persona 4: para saber si Mover ha movido algo
            lista.Mover(tiempoCiclo);
            GrabarFoto();
            if (lista.GetCiclos() > ciclosAntes)
            {
                mapa.Sumar(lista, distanciaSeguridad);   // Persona 4
            }
            ColocarAviones();
            panelSimulacion.Invalidate();   // al repintar, las elipses en conflicto salen en rojo
            ActualizarEstado();

            if (lista.TodosHanLlegado() == true)
            {
                MessageBox.Show("Todos los vuelos han llegado a su destino.");
            }
        }

        // Escribe en el label si hay conflicto ahora, si lo habrá o si no
        private void ActualizarEstado()
        {
            // Reloj: hora de la simulación según los ciclos que se han hecho
            labelHora.Text = "Hora: " + lista.HoraTexto(lista.MinutosReloj(tiempoCiclo));

            // Distancia entre la pareja de vuelos más cercana ahora mismo
            double dActual = lista.DistanciaMinimaActual();
            int p = lista.GetParejaA();
            int q = lista.GetParejaB();
            if (p >= 0)
            {
                labelDistancia.Text = "Pareja más cercana: " + lista.GetFlightPlan(p).GetId() + " y " + lista.GetFlightPlan(q).GetId()
                    + " (distancia " + dActual.ToString("F2") + ")";
            }
            if (lista.HayConflicto(distanciaSeguridad))
            {
                labelEstado.Text = "CONFLICTO Hay vuelos a menos de la distancia de seguridad";
                labelEstado.ForeColor = Color.Red;
            }
            else if (lista.BuscarConflictoFuturo(distanciaSeguridad))
            {
                int a = lista.GetConflictoA();
                int b = lista.GetConflictoB();
                labelEstado.Text = "Aviso: " + lista.GetFlightPlan(a).GetId() + " y " + lista.GetFlightPlan(b).GetId()
                    + " entrarán en conflicto (dist. mínima " + lista.GetConflictoDistancia().ToString("F2")
                    + " dentro de " + (lista.GetConflictoTiempo() / tiempoCiclo).ToString("F1") + " ciclos)";
                labelEstado.ForeColor = Color.DarkOrange;
            }
            else
            {
                labelEstado.Text = "No habrá conflicto";
                labelEstado.ForeColor = Color.Green;
            }
            ActualizarAvisoTormentas(); 
        }
        // Crea un PictureBox por cada vuelo con la silueta del avión girada hacia su destino
        private void CrearAviones()
        {
            int i = 0;
            while (i < lista.GetNumber())
            {
                FlightPlan plan = lista.GetFlightPlan(i);
                Color color = estilo.GetColorAvion(i);

                Position inicio = plan.GetInitialPosition();
                Position final = plan.GetFinalPosition();
                float angulo = (float)(Math.Atan2(final.GetY() - inicio.GetY(), final.GetX() - inicio.GetX()) * 180 / Math.PI);

                // La silueta se dibuja una sola vez en una imagen
                Bitmap dibujo = new Bitmap(tamanoAvion, tamanoAvion);
                Graphics g = Graphics.FromImage(dibujo);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                estilo.DibujarAvion(g, tamanoAvion / 2f, tamanoAvion / 2f, 0.12f, angulo, color);
                g.Dispose();

                PictureBox avion = new PictureBox();
                avion.Size = new Size(tamanoAvion, tamanoAvion);
                avion.BackColor = Color.Transparent;
                avion.Image = dibujo;
                avion.MouseClick += new MouseEventHandler(avion_MouseClick);

                panelSimulacion.Controls.Add(avion);
                aviones.Add(avion);
                i++;
            }
        }

        // Pone cada PictureBox sobre la posición actual de su vuelo
        private void ColocarAviones()
        {
            int i = 0;
            while (i < aviones.Count)
            {
                Position p = lista.GetFlightPlan(i).GetCurrentPosition();
                aviones[i].Location = new Point((int)p.GetX() - tamanoAvion / 2, (int)p.GetY() - tamanoAvion / 2);
                i++;
            }
        }

        // Al hacer clic en un avión, muestra los datos de su vuelo
        private void avion_MouseClick(object sender, MouseEventArgs e)
        {
            PictureBox avion = (PictureBox)sender;
            FlightPlan plan = lista.GetFlightPlan(aviones.IndexOf(avion));

            // Si se ha pulsado «Emergencia», el clic declara o quita la emergencia en vez de enseñar los datos
            if (esperandoEmergencia == true)
            {
                esperandoEmergencia = false;
                CambiarEmergencia(aviones.IndexOf(avion));
                ActualizarEstado();
                return;
            }
            string texto = "Identificador: " + plan.GetId() + "\nCompañía: " + plan.GetCompania() +
                "\nVelocidad: " + plan.GetVelocidad().ToString("F2") +
                "\nNivel de vuelo: FL" + plan.GetNivel() +
                "\nPosición actual: (" + plan.GetCurrentPosition().GetX().ToString("F2") + ", " +
                                         plan.GetCurrentPosition().GetY().ToString("F2") + ")" +
                "\nDestino: (" + plan.GetFinalPosition().GetX().ToString("F2") + ", " +
                                 plan.GetFinalPosition().GetY().ToString("F2") + ")";
            texto = texto + "\nCombustible hasta destino: " + plan.CombustibleHastaDestino().ToString("F0") + " kg (" +
            plan.CO2HastaDestino().ToString("F0") + " kg de CO₂)";   // Persona 1
            texto = texto + "\nTeléfono de la compañía: " + gestorCompanias.BuscarTelefono(plan.GetCompania()) +
            "\nEmail de la compañía: " + gestorCompanias.BuscarEmail(plan.GetCompania());   // Persona 4
            if (plan.HasArrived())
            {
                texto = texto + "\nHa llegado al destino";
            }
            else
            {
                // Hora de llegada = hora de ahora + lo que le falta para llegar
                double llegada = lista.MinutosReloj(tiempoCiclo) + plan.TiempoHastaLlegada();
                texto = texto + "\nHora de llegada: " + lista.HoraTexto(llegada);
            }

            MessageBox.Show(texto, "Vuelo " + plan.GetId());
        }

        private void buttonIniciar_Click(object sender, EventArgs e)
        {
            AvisarConflictoAlEmpezar();

            timerSimulacion.Start();
            buttonIniciar.Enabled = false;
            buttonDetener.Enabled = true;
            buttonMover.Enabled = false;
        }

        // Calcula con la derivada nuevas velocidades, las enseña y pregunta si se aplican
        // Calcula con la derivada nuevas velocidades, las enseña con su coste en combustible y pregunta si se aplican
        private void ProponerCambiosVelocidad()
        {
            double[] antes = lista.GetVelocidades();
            int[] conflictosAntes = ConflictosDeCadaVuelo();        // Persona 1: para las estadísticas
            double[] co2Antes = lista.GetCO2DeCadaVuelo();          // Persona 1: para las estadísticas
            double combustibleAntes = lista.CombustibleTotal();     // Persona 1: para la línea de combustible
            double co2TotalAntes = lista.CO2Total();                // Persona 1: para la línea de combustible
            
            double[] combustibleVueloAntes = lista.GetCombustibleDeCadaVuelo();   // Persona 4: para cambios_velocidad.txt

            int[] nivelesAntes = lista.GetNiveles();

            int sinResolver = lista.ResolverConflictos(distanciaSeguridad);
            if (sinResolver > 0)
            {
                // Lo que no se arregla con la velocidad, se intenta subiendo o bajando aviones 2.000 pies
                sinResolver = lista.ResolverConNiveles(distanciaSeguridad);
            }
            double[] despues = lista.GetVelocidades();
            int[] nivelesDespues = lista.GetNiveles();

            // Escribimos solo los vuelos que cambian de velocidad o de nivel
            string texto = "";
            for (int i = 0; i < despues.Length; i++)
            {
                if (despues[i] != antes[i])
                {
                    texto = texto + lista.GetFlightPlan(i).GetId() + ": velocidad " + antes[i].ToString("F2") + " -> " + despues[i].ToString("F2") + "\n";
                }
                if (nivelesDespues[i] != nivelesAntes[i])
                {
                    string accion = "subir";
                    if (nivelesDespues[i] < nivelesAntes[i])
                    {
                        accion = "bajar";
                    }
                    texto = texto + lista.GetFlightPlan(i).GetId() + ": " + accion + " 2.000 pies, FL" + nivelesAntes[i] + " -> FL" + nivelesDespues[i] + "\n";
                }
            }

            if (texto == "")
            {
                MessageBox.Show("No se ha podido resolver ningún conflicto cambiando las velocidades ni los niveles.");
                return;
            }

            texto = "Cambios propuestos:\n\n" + texto;
            texto = texto + "\n" + TextoCombustible(combustibleAntes, co2TotalAntes) + "\n";   // Persona 1
            if (sinResolver > 0)
            {
                texto = texto + "\nQuedan " + sinResolver + " conflictos sin solución (los aviones ya están demasiado cerca " +
                    "o haría falta una velocidad no permitida).\n";
            }
            texto = texto + "\n¿Aplicar estos cambios?";

            if (MessageBox.Show(texto, "Propuesta", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                GuardarEstadisticas(conflictosAntes, antes, co2Antes);   // Persona 1
                if (lista.GuardarCambiosVelocidad("Todos los documentos\\cambios_velocidad.txt", antes, combustibleVueloAntes, gestorCompanias) == false)   // Persona 4
                {
                    MessageBox.Show("Los cambios se han aplicado, pero no se ha podido escribir cambios_velocidad.txt.");
                }
                CargarTablaVelocidades();
                panelSimulacion.Invalidate();
                ActualizarEstado();
            }
            else
            {
                lista.SetVelocidades(antes);   // Ha dicho que no: volvemos a las velocidades de antes
                lista.SetNiveles(nivelesAntes);   // y a los niveles de antes
            }
        }


        // Cuenta con cuántos vuelos entrará en conflicto cada vuelo. Devuelve un vector con un número por vuelo
        private int[] ConflictosDeCadaVuelo()
        {
            int[] conflictos = new int[lista.GetNumber()];
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                conflictos[i] = lista.ConflictosDeVuelo(i, distanciaSeguridad);
            }
            return conflictos;
        }

        // Escribe la línea de combustible de la propuesta. Recibe el combustible y el CO2 de antes de los cambios y devuelve el texto
        private string TextoCombustible(double combustibleAntes, double co2Antes)
        {
            double combustibleDespues = lista.CombustibleTotal();
            double diferencia = combustibleDespues - combustibleAntes;
            double diferenciaCO2 = lista.CO2Total() - co2Antes;

            // Si gasta más, ponemos un + delante (si gasta menos, el número ya sale con el -)
            string signo = "";
            if (diferencia >= 0)
            {
                signo = "+";
            }

            return "Combustible: " + combustibleAntes.ToString("F0") + " → " + combustibleDespues.ToString("F0") + " kg (" +
                signo + diferencia.ToString("F0") + " kg, " + signo + diferenciaCO2.ToString("F0") + " kg de CO₂)";
        }

        // Guarda en la base de datos una fila por vuelo con sus conflictos, si ha cambiado de velocidad (0 o 1) y su CO2 de más
        // Recibe los conflictos, las velocidades y el CO2 de cada vuelo de antes de aplicar los cambios
        private void GuardarEstadisticas(int[] conflictos, double[] velocidadesAntes, double[] co2Antes)
        {
            bool todoBien = true;
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                FlightPlan plan = lista.GetFlightPlan(i);

                int cambio = 0;
                if (plan.GetVelocidad() != velocidadesAntes[i])
                {
                    cambio = 1;
                }
                double co2DeMas = plan.CO2HastaDestino() - co2Antes[i];

                if (gestorCompanias.GuardarEstadistica(plan.GetCompania(), conflictos[i], cambio, co2DeMas) == false)
                {
                    todoBien = false;
                }
            }

            if (todoBien == false)
            {
                MessageBox.Show("Los cambios se han aplicado, pero no se han podido guardar las estadísticas en la base de datos.");
            }
        }

        private void buttonDetener_Click(object sender, EventArgs e)
        {
            timerSimulacion.Stop();
            buttonIniciar.Enabled = true;
            buttonDetener.Enabled = false;
            buttonMover.Enabled = true;
        }
        private void timerSimulacion_Tick(object sender, EventArgs e)
        {
            // En cada tic se enciende o se apaga el rojo de los aviones en emergencia
            if (parpadeo == true)
            {
                parpadeo = false;
            }
            else
            {
                parpadeo = true;
            }
            PintarEmergencias();
            int ciclosAntes = lista.GetCiclos();   // Para saber si Mover ha movido algo
            lista.Mover(tiempoCiclo);
            GrabarFoto();
            if (lista.GetCiclos() > ciclosAntes)
            {
                mapa.Sumar(lista, distanciaSeguridad);  
            }
            ColocarAviones();
            panelSimulacion.Invalidate();   // Al repintar, las elipses en conflicto salen en rojo
            ActualizarEstado();

            if (lista.TodosHanLlegado() == true)
            {
                timerSimulacion.Stop();
                buttonIniciar.Enabled = true;
                buttonDetener.Enabled = false;
                buttonMover.Enabled = true;
                MessageBox.Show("Todos los vuelos han llegado a su destino.");
            }
        }

        // Botón Ver datos: abre la tabla con los datos de los vuelos
        private void buttonVerDatos_Click_1(object sender, EventArgs e)
        {
            FlightDataForm f = new FlightDataForm(lista, tiempoCiclo);
            f.ShowDialog();
        }

        // Comprueba si habrá conflicto y, si lo hay, ofrece cambiar las velocidades
        private void Conflicte_Click(object sender, EventArgs e)
        {
            timerSimulacion.Stop();
            buttonIniciar.Enabled = true;
            buttonDetener.Enabled = false;
            buttonMover.Enabled = true;

            if (lista.BuscarConflictoFuturo(distanciaSeguridad))
            {
                int a = lista.GetConflictoA();
                int b = lista.GetConflictoB();
                DialogResult respuesta = MessageBox.Show(
                    "Los vuelos " + lista.GetFlightPlan(a).GetId() + " y " + lista.GetFlightPlan(b).GetId()
                    + " SÍ entrarán en conflicto.\nDistancia mínima: " + lista.GetConflictoDistancia().ToString("F2")
                    + "\nDentro de " + (lista.GetConflictoTiempo() / tiempoCiclo).ToString("F1")
                    + " ciclos.\n\n¿Quieres que te proponga cambios de velocidad?",
                    "Comprobación de conflicto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    ProponerCambiosVelocidad();
                }
            }
            else
            {
                MessageBox.Show("Los vuelos NO entrarán en conflicto.", "Comprobación de conflicto",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Vuelve a poner los aviones al principio, para la simulación y actualiza la pantalla
        private void Reiniciar()
        {
            timerSimulacion.Stop();
            lista.Restart();
            EmpezarGrabacion();
            mapa.Vaciar();   // Se limpia el mapa de riesgo al reiniciar la simulación
            conflictoAvisado = false;   // al volver a empezar se vuelve a avisar
            ColocarAviones();

            buttonIniciar.Enabled = true;
            buttonDetener.Enabled = false;
            buttonMover.Enabled = true;

            panelSimulacion.Invalidate();
            ActualizarEstado();
        }

        // Botón Restart
        private void Restart_Click(object sender, EventArgs e)
        {
            Reiniciar();
        }

        private void CargarTablaVelocidades()
        {
            dataGridViewVelocidades.Rows.Clear();
            int i = 0;
            while (i < lista.GetNumber())
            {
                FlightPlan plan = lista.GetFlightPlan(i);
                dataGridViewVelocidades.Rows.Add(plan.GetId(), plan.GetVelocidad().ToString("F2"), plan.GetNivel());
                i++;
            }
        }
        private void buttonVelocidadesOriginales_Click(object sender, EventArgs e)
        {
            lista.RestaurarVelocidadesIniciales();
            CargarTablaVelocidades();
            Reiniciar();

        }
        // Cuando el usuario cambia una velocidad en la tabla: la aplica y reinicia la simulación
        private void dataGridViewVelocidades_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= lista.GetNumber())
            {
                return;
            }
            if (e.ColumnIndex == 2)
            {
                CambiarNivelDesdeTabla(e.RowIndex);
                return;
            }
            if (e.ColumnIndex != 1)
            {
                return;
            }

            FlightPlan plan = lista.GetFlightPlan(e.RowIndex);
            DataGridViewCell celda = dataGridViewVelocidades.Rows[e.RowIndex].Cells[1];
            bool valida = true;

            try
            {
                double nueva = Convert.ToDouble(celda.Value);
                if (plan.SetVelocidad(nueva) == false)
                {
                    valida = false;
                    MessageBox.Show("La velocidad tiene que ser mayor que 0 y como máximo " + plan.GetVelocidadMaxima() + ".");
                }
            }
            catch (Exception)   // Letras, números enormes, etc.
            {
                valida = false;
                MessageBox.Show("La velocidad tiene que ser un número mayor que 0 y como máximo " + plan.GetVelocidadMaxima() + ".");
            }

            // En la celda se queda la velocidad que tiene el vuelo (la nueva o, si era mala, la de antes)
            celda.Value = plan.GetVelocidad().ToString("F2");

            if (valida == true)
            {
                Reiniciar();   // Los aviones vuelven al principio con la velocidad nueva
            }
        }

        // Cuando el usuario cambia un nivel en la tabla: lo aplica sin reiniciar (el avión sube o baja donde está)
        // Recibe la fila de la tabla, que es la misma posición que el vuelo en la lista
        private void CambiarNivelDesdeTabla(int fila)
        {
            FlightPlan plan = lista.GetFlightPlan(fila);
            DataGridViewCell celda = dataGridViewVelocidades.Rows[fila].Cells[2];
            string error = "El nivel tiene que ser un número entero entre " + plan.GetNivelMinimo() + " y " + plan.GetNivelMaximo() + " (por ejemplo 320 = FL320).";

            try
            {
                int nuevo = Convert.ToInt32(celda.Value);
                if (plan.SetNivel(nuevo) == false)
                {
                    MessageBox.Show(error);
                }
            }
            catch (Exception)   // letras, decimales, números enormes...
            {
                MessageBox.Show(error);
            }

            // En la celda se queda el nivel que tiene el vuelo (el nuevo o, si era malo, el de antes)
            celda.Value = plan.GetNivel();
            panelSimulacion.Invalidate();
            ActualizarEstado();
        }

        // Guarda los vuelos, con su posición actual, en el fichero "vuelos_guardados.txt"
        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            timerSimulacion.Stop();   // paramos para guardar las posiciones de este momento
            buttonIniciar.Enabled = true;
            buttonDetener.Enabled = false;
            buttonMover.Enabled = true;

            if (lista.GuardarFichero("Todos los documentos\\vuelos_guardados.txt") == true)
            {
                MessageBox.Show("Vuelos guardados. Para seguir otro día: Menú → Continuar guardada.");
            }
            else
            {
                MessageBox.Show("No se han podido guardar los vuelos.");
            }
        }

        private void buttonDeshacer_Click(object sender, EventArgs e)
        {
            timerSimulacion.Stop();   // si iba en automático, primero paramos
            buttonIniciar.Enabled = true;
            buttonDetener.Enabled = false;
            buttonMover.Enabled = true;

            if (lista.Deshacer() == false)
            {
                MessageBox.Show("No hay ningún paso que deshacer.");
                return;
            }

            grabacion.QuitarUltimaFoto();
            ColocarAviones();
            panelSimulacion.Invalidate();
            ActualizarEstado();
        }

        // Empieza una grabación nueva de la caja negra con la foto de cómo están los aviones ahora
        private void EmpezarGrabacion()
        {
            grabacion.Empezar(lista);
            grabacion.AnadirFoto(lista, lista.HayConflicto(distanciaSeguridad));
        }

        // Añade una foto a la caja negra, pero solo si algún avión se ha movido desde la última foto
        private void GrabarFoto()
        {
            int ultima = grabacion.GetNumFotos() - 1;
            bool seHaMovido = false;
            int i = 0;
            while (i < lista.GetNumber())
            {
                Position antes = grabacion.GetPosicion(ultima, i);
                Position ahora = lista.GetFlightPlan(i).GetCurrentPosition();
                if (antes == null || antes.GetX() != ahora.GetX() || antes.GetY() != ahora.GetY())
                {
                    seHaMovido = true;
                }
                i++;
            }

            if (seHaMovido == true)
            {
                grabacion.AnadirFoto(lista, lista.HayConflicto(distanciaSeguridad));
            }
        }

        // Botón Guardar caja negra: guarda la simulación grabada en el fichero "caja_negra.txt"
        private void buttonCajaNegra_Click(object sender, EventArgs e)
        {
            if (grabacion.GetNumFotos() < 2)
            {
                MessageBox.Show("Todavía no hay nada grabado: mueve los aviones primero.");
                return;
            }

            if (grabacion.GuardarFichero("Todos los documentos\\caja_negra.txt") == true)
            {
                MessageBox.Show("Caja negra guardada (" + (grabacion.GetNumFotos() - 1) + " ciclos). Para verla: Menú → Ver caja negra.");
            }
            else
            {
                MessageBox.Show("No se ha podido guardar la caja negra.");
            }
        }

        private void buttonMapa_Click(object sender, EventArgs e)
        {
            // Enseña o esconde el mapa de riesgo
            if (mostrarMapa == true)
            {
                mostrarMapa = false;
                buttonMapa.Text = "Mapa de riesgo";
            }
            else
            {
                mostrarMapa = true;
                buttonMapa.Text = "Ocultar mapa";
            }
            panelSimulacion.Invalidate();
        }
        // Pinta cada celda con peligro: verde si es menos de 1/3 del máximo, amarillo si es menos de 2/3 y rojo si es más
        // Recibe el Graphics del panel
        private void DibujarMapaRiesgo(Graphics g)
        {
            int maximo = mapa.GetMaximo();
            int tam = mapa.GetTamCelda();
            SolidBrush pincelBajo = new SolidBrush(colorRiesgoBajo);
            SolidBrush pincelMedio = new SolidBrush(colorRiesgoMedio);
            SolidBrush pincelAlto = new SolidBrush(colorRiesgoAlto);

            for (int fila = 0; fila < mapa.GetFilas(); fila++)
            {
                for (int columna = 0; columna < mapa.GetColumnas(); columna++)
                {
                    int valor = mapa.GetValor(fila, columna);
                    if (valor > 0)
                    {
                        SolidBrush pincel = pincelAlto;
                        if (valor < maximo / 3.0)
                        {
                            pincel = pincelBajo;
                        }
                        else if (valor < 2 * maximo / 3.0)
                        {
                            pincel = pincelMedio;
                        }
                        g.FillRectangle(pincel, columna * tam, fila * tam, tam, tam);
                    }
                }
            }
            DibujarLeyenda(g);
        }

        // Dibuja la leyenda de los 3 colores del mapa de riesgo abajo a la izquierda del panel
        // Recibe el Graphics del panel
        private void DibujarLeyenda(Graphics g)
        {
            int x = 10;
            int y = panelSimulacion.Height - 80;
            g.FillRectangle(new SolidBrush(Color.FromArgb(220, Color.White)), x - 5, y - 5, 140, 75);
            g.DrawRectangle(Pens.Gray, x - 5, y - 5, 140, 75);
            DibujarLineaLeyenda(g, colorRiesgoBajo, "Riesgo bajo", x, y);
            DibujarLineaLeyenda(g, colorRiesgoMedio, "Riesgo medio", x, y + 22);
            DibujarLineaLeyenda(g, colorRiesgoAlto, "Riesgo alto", x, y + 44);
        }
        // Dibuja cada tormenta como un círculo gris semitransparente con el borde gris oscuro y la palabra «Tormenta»
        // Recibe el Graphics del panel
        private void DibujarTormentas(Graphics g)
        {
            SolidBrush relleno = new SolidBrush(Color.FromArgb(110, Color.Gray));
            Pen borde = new Pen(Color.DimGray, 2);
            for (int t = 0; t < lista.GetNumTormentas(); t++)
            {
                Tormenta tormenta = lista.GetTormenta(t);
                float cx = (float)tormenta.GetCentro().GetX();
                float cy = (float)tormenta.GetCentro().GetY();
                float r = (float)tormenta.GetRadio();
                g.FillEllipse(relleno, cx - r, cy - r, r * 2, r * 2);
                g.DrawEllipse(borde, cx - r, cy - r, r * 2, r * 2);
                g.DrawString("Tormenta", estilo.GetFuenteNormal(), Brushes.DimGray, cx - 28, cy - 8);
                
                // Flecha del viento, sale del centro y apunta hacia donde se mueve la tormenta
                Pen flecha = new Pen(Color.DimGray, 3);
                flecha.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
                float largo = r / 3;   // largo proporcional por cada unidad de viento
                g.DrawLine(flecha, cx, cy, cx + (float)tormenta.GetVientoX() * largo, cy + (float)tormenta.GetVientoY() * largo);
            }
        }

        // Escribe en labelTormenta qué aviones están dentro de una tormenta (y van a mitad de velocidad)
        private void ActualizarAvisoTormentas()
        {
            if (esperandoTormenta == true || esperandoEmergencia == true)
            {
                return;   // no borramos el mensaje de «Haz clic en el panel...»
            }
            string texto = "";
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                if (lista.EnTormenta(i) == true && lista.GetFlightPlan(i).HasArrived() == false)
                {
                    texto = texto + lista.GetFlightPlan(i).GetId() + " atraviesa una tormenta: va a mitad de velocidad.   ";
                }
            }
            labelTormenta.Text = texto;
        }

        // Dibuja un cuadrado del color que recibe y su texto al lado, en la posición (x, y)
        private void DibujarLineaLeyenda(Graphics g, Color color, string texto, int x, int y)
        {
            g.FillRectangle(new SolidBrush(color), x, y, 16, 16);
            g.DrawRectangle(Pens.Gray, x, y, 16, 16);
            g.DrawString(texto, estilo.GetFuenteNormal(), Brushes.Black, x + 22, y);
        }

        private void buttonAnadirTormenta_Click(object sender, EventArgs e)
        {
            // Comprueba los datos de las cajas y espera el clic en el panel
            if (lista.GetNumTormentas() >= 5)
            {
                MessageBox.Show("No se pueden poner más de 5 tormentas.");
                return;
            }
            try
            {
                radioNuevo = Convert.ToDouble(textBoxRadio.Text);
                vientoXNuevo = Convert.ToDouble(textBoxVientoX.Text);
                vientoYNuevo = Convert.ToDouble(textBoxVientoY.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("El radio y el viento tienen que ser números.");
                return;
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande.");
                return;
            }

            if (radioNuevo < 20 || radioNuevo > 100)
            {
                MessageBox.Show("El radio tiene que estar entre 20 y 100.");
                return;
            }
            if (vientoXNuevo < -3 || vientoXNuevo > 3 || vientoYNuevo < -3 || vientoYNuevo > 3)
            {
                MessageBox.Show("El viento tiene que estar entre -3 y 3 en x y en y.");
                return;
            }

            esperandoTormenta = true;
            labelTormenta.Text = "Haz clic en el panel donde quieres poner la tormenta";
        }

        private void buttonQuitarTormentas_Click(object sender, EventArgs e)
        {
            // Quita todas las tormentas del espacio aéreo
            lista.QuitarTormentas();
            esperandoTormenta = false;
            panelSimulacion.Invalidate();
            ActualizarEstado();
        }

        // Si se ha pulsado «Añadir tormenta», pone la tormenta donde se ha hecho clic
        private void panelSimulacion_MouseClick(object sender, MouseEventArgs e)
        { 
            if (esperandoTormenta == false)
            {
                return;
            }
            esperandoTormenta = false;

            Tormenta t = new Tormenta(e.X, e.Y, radioNuevo, vientoXNuevo, vientoYNuevo);
            if (lista.AnadirTormenta(t) == false)
            {
                MessageBox.Show("No se pueden poner más de 5 tormentas.");
            }
            panelSimulacion.Invalidate();
            ActualizarEstado();
        }

        // Enseña el informe con los últimos cambios de velocidad aceptados
        private void buttonInformeCambios_Click(object sender, EventArgs e)
        {
            string informe = lista.LeerInforme("Todos los documentos\\cambios_velocidad.txt");
            if (informe == null)
            {
                MessageBox.Show("Todavía no hay informe: primero acepta una propuesta de cambios de velocidad.");
                return;
            }
            MessageBox.Show(informe, "Informe de cambios de velocidad");
        }

        // Dibuja la pista (gris con la línea central blanca), las STAR (líneas a rayas que acaban en la cabecera)
        // y cada punto de la STAR como un punto morado con su nombre. Recibe el Graphics del panel
        private void DibujarAeropuerto(Graphics g)
        {
            // Rutas de llegada (STAR) suaves, de fondo, para que no tapen a los aviones
            Pen lapizStar = new Pen(Color.FromArgb(110, 147, 112, 219), 1);   // morado semitransparente y fino
            lapizStar.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            lapizStar.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
            SolidBrush pincelPunto = new SolidBrush(Color.FromArgb(140, 147, 112, 219));
            Font letraPequena = new Font("Segoe UI", 7);
            float xCabecera = (float)aeropuerto.GetCabecera().GetX();
            float yCabecera = (float)aeropuerto.GetCabecera().GetY();

            // Cada punto: línea fina hasta el siguiente, un punto pequeño y su nombre en letra pequeña
            for (int i = 0; i < aeropuerto.GetNumPuntos(); i++)
            {
                float x = (float)aeropuerto.GetPosicionPunto(i).GetX();
                float y = (float)aeropuerto.GetPosicionPunto(i).GetY();
                float xSiguiente = (float)aeropuerto.GetPosicionSiguiente(i).GetX();
                float ySiguiente = (float)aeropuerto.GetPosicionSiguiente(i).GetY();

                g.DrawLine(lapizStar, x, y, xSiguiente, ySiguiente);
                g.FillEllipse(pincelPunto, x - 3, y - 3, 6, 6);
                g.DrawString(aeropuerto.GetNombrePunto(i), letraPequena, pincelPunto, x + 5, y - 13);
            }

            // Nombre de cada STAR debajo del punto donde empieza
            for (int s = 0; s < aeropuerto.GetNumStars(); s++)
            {
                float x = (float)aeropuerto.GetInicioStar(s).GetX();
                float y = (float)aeropuerto.GetInicioStar(s).GetY();
                g.DrawString(aeropuerto.GetNombreStar(s), estilo.GetFuenteNormal(), Brushes.Gray, x + 8, y + 6);
            }

            // Pista: una línea gruesa gris con la línea central blanca a rayas
            float xFinal = (float)aeropuerto.GetFinalPista().GetX();
            float yFinal = (float)aeropuerto.GetFinalPista().GetY();
            g.DrawLine(new Pen(Color.FromArgb(70, 70, 75), 10), xCabecera, yCabecera, xFinal, yFinal);
            Pen central = new Pen(Color.White, 1);
            central.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawLine(central, xCabecera, yCabecera, xFinal, yFinal);
            g.FillEllipse(Brushes.LimeGreen, xCabecera - 4, yCabecera - 4, 8, 8);   // cabecera: donde se aterriza
            g.DrawString("Aeropuerto de " + aeropuerto.GetNombre(), estilo.GetFuenteNormal(), Brushes.DimGray, xCabecera, yCabecera + 10);
        }

        // Botón Secuencia de aterrizaje: ordena las llegadas por hora, comprueba que haya 3 minutos entre ellas
        // y, si no los hay, propone frenar a los que vienen detrás
        private void buttonSecuencia_Click(object sender, EventArgs e)
        {
            if (hayAeropuerto == false)
            {
                MessageBox.Show("No se ha podido leer el fichero aeropuerto.txt.");
                return;
            }

            // Paramos la simulación para que las horas no cambien mientras se mira
            timerSimulacion.Stop();
            buttonIniciar.Enabled = true;
            buttonDetener.Enabled = false;
            buttonMover.Enabled = true;

            int[] orden = aeropuerto.OrdenDeLlegada(lista);
            if (orden.Length == 0)
            {
                MessageBox.Show("Ningún vuelo va a aterrizar en " + aeropuerto.GetNombre() + ".", "Secuencia de aterrizaje");
                return;
            }

            double ahora = lista.MinutosReloj(tiempoCiclo);
            double[] tiempos = aeropuerto.TiemposConSeparacion(lista, orden);

            // Lista con el orden y la hora de cada uno, y los cambios de velocidad que hacen falta
            string secuencia = "";
            string cambios = "";
            double[] nuevasVelocidades = new double[orden.Length];
            for (int k = 0; k < orden.Length; k++)
            {
                FlightPlan plan = lista.GetFlightPlan(orden[k]);
                double llegada = plan.TiempoHastaLlegada();
                if (k > 0)
                {
                    secuencia = secuencia + " · ";
                }
                secuencia = secuencia + (k + 1) + "º " + plan.GetId() + " " + lista.HoraTexto(ahora + llegada);

                nuevasVelocidades[k] = plan.GetVelocidad();
                if (tiempos[k] != llegada)   // TiemposConSeparacion lo ha retrasado: hay que frenarlo
                {
                    nuevasVelocidades[k] = plan.VelocidadParaLlegarEn(tiempos[k]);
                    string anterior = lista.GetFlightPlan(orden[k - 1]).GetId();
                    double hueco = llegada - tiempos[k - 1];
                    cambios = cambios + plan.GetId() + ": llega solo " + hueco.ToString("F1") + " min después de " + anterior + ". ";
                    cambios = cambios + "Velocidad " + plan.GetVelocidad().ToString("F0") + " → " + nuevasVelocidades[k].ToString("F0");
                    cambios = cambios + " (aterriza a las " + lista.HoraTexto(ahora + tiempos[k]) + ")\n";
                }
            }

            string texto = "Llegadas a " + aeropuerto.GetNombre() + ":\n" + secuencia + "\n\n";
            if (cambios == "")
            {
                MessageBox.Show(texto + "Entre cada aterrizaje hay al menos " + aeropuerto.GetSeparacion() + " minutos. Todo en orden.",
                    "Secuencia de aterrizaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            texto = texto + "Hacen falta " + aeropuerto.GetSeparacion() + " minutos entre aterrizajes. Propuesta:\n" + cambios
                + "\n¿Frenar estos vuelos?";
            if (MessageBox.Show(texto, "Secuencia de aterrizaje", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                for (int k = 0; k < orden.Length; k++)
                {
                    lista.GetFlightPlan(orden[k]).SetVelocidad(nuevasVelocidades[k]);
                }
                CargarTablaVelocidades();
                panelSimulacion.Invalidate();
                ActualizarEstado();
            }
        }

        private void buttonRadar_Click(object sender, EventArgs e)
        {
            if (modoRadar == false)
            {
                modoRadar = true;
                buttonRadar.Text = "Vista Normal";
                timerRadar.Start();
            }
            else
            {
                modoRadar = false;
                buttonRadar.Text = "Modo radar";
                timerRadar.Stop();
            }
            // En el radar los aviones son puntos, así que escondemos los dibujos de los aviones
            for (int i = 0; i < aviones.Count; i++)
            {
                aviones[i].Visible = (modoRadar == false);
            }
            panelSimulacion.Invalidate();
        }

        //Cada tick se mueve 5 grados
        private void timerRadar_Tick(object sender, EventArgs e)
        {
            anguloRadar = anguloRadar + 5;
            if (anguloRadar >= 360)
            {
                anguloRadar = 0;
            }
            panelSimulacion.Invalidate();
        }
        private void DibujarRadar(Graphics g)
        {
            int cx = panelSimulacion.Width / 2;
            int cy = panelSimulacion.Height / 2;
            // El radio más grande es la mitad del lado más corto del panel
            float radioMax = cx;
            if (cy < cx)
            {
                radioMax = cy;
            }   

            g.FillRectangle(new SolidBrush(Color.FromArgb(5, 30, 15)), 0, 0, panelSimulacion.Width, panelSimulacion.Height);

            if (mostrarMapa == true)
            {
                DibujarMapaRiesgo(g);
            }

            // 4 círculos de distancia y la cruz del centro
            Pen verde = new Pen(Color.FromArgb(0, 140, 60), 1);
            for (int k = 1; k <= 4; k++)
            {
                float r = radioMax * k / 4;
                g.DrawEllipse(verde, cx - r, cy - r, 2 * r, 2 * r);
            }

            g.DrawLine(verde, cx, 0, cx, panelSimulacion.Height);
            g.DrawLine(verde, 0, cy, panelSimulacion.Width, cy);

            // Las tormentas también se ven en el radar
            DibujarTormentas(g);

            // Solo decoración: barrido: un abanico que gira, suave detrás y con el borde de delante más brillante
            float izquierda = cx - radioMax;
            float arriba = cy - radioMax;
            float lado = 2 * radioMax;
            g.FillPie(new SolidBrush(Color.FromArgb(60, 120, 200, 255)), izquierda, arriba, lado, lado, anguloRadar - 40, 40);
            g.FillPie(new SolidBrush(Color.FromArgb(220, 120, 200, 255)), izquierda, arriba, lado, lado, anguloRadar - 2, 2);

            // Aviones: un punto blanco con su identificador (rojo si está en conflicto)
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                FlightPlan plan = lista.GetFlightPlan(i);
                float x = (float)plan.GetCurrentPosition().GetX();
                float y = (float)plan.GetCurrentPosition().GetY();

                Brush pincel = Brushes.White;
                if (lista.EnConflicto(i, distanciaSeguridad) == true)
                {
                    pincel = Brushes.Red;
                }
                g.FillEllipse(pincel, x - 4, y - 4, 8, 8);
                
                // Vector predicción dónde estará dentro de 5 minutos si sigue igual
                float xFuturo = x + (float)(plan.GetVelocidadX() * 5);
                float yFuturo = y + (float)(plan.GetVelocidadY() * 5);
                g.DrawLine(new Pen(pincel, 1), x, y, xFuturo, yFuturo);

                // Ficha de datos, como en los radares reales: identificador y velocidad
                string ficha = plan.GetId() + "\n" + plan.GetVelocidad().ToString("F0") + " kt · FL" + plan.GetNivel();
                g.DrawString(ficha, estilo.GetFuenteNormal(), pincel, x + 8, y - 18);

                // Une con una línea roja discontinua cada pareja de aviones que va a tener un conflicto
                Pen rojo = new Pen(Color.Red, 2);
                rojo.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                for (int k = 0; k < lista.GetNumber(); k++)
                {
                    for (int j = k + 1; j < lista.GetNumber(); j++)
                    {
                        FlightPlan a = lista.GetFlightPlan(k);
                        FlightPlan b = lista.GetFlightPlan(j);
                        if (a.HabraConflicto(b, distanciaSeguridad) == true)
                        {
                            g.DrawLine(rojo, (float)a.GetCurrentPosition().GetX(), (float)a.GetCurrentPosition().GetY(),
                                             (float)b.GetCurrentPosition().GetX(), (float)b.GetCurrentPosition().GetY());
                        }
                    }
                }
            }
        }
        // Persona 4: pone el fondo del avión en rojo si está en emergencia y toca encendido; si no, transparente
        private void PintarEmergencias()
        {
            for (int i = 0; i < aviones.Count; i++)
            {
                if (lista.GetFlightPlan(i).GetEmergencia() == true && parpadeo == true)
                {
                    aviones[i].BackColor = Color.Red;
                }
                else
                {
                    aviones[i].BackColor = Color.Transparent;
                }
            }
        }

        // Declara o quita la emergencia del vuelo i, preguntando antes.
        // Al declararla, el vuelo va en línea recta a la pista; al quitarla, vuelve hacia su destino
        private void CambiarEmergencia(int i)
        {
            FlightPlan plan = lista.GetFlightPlan(i);
            if (plan.GetEmergencia() == false)
            {
                if (MessageBox.Show("¿Declarar emergencia del vuelo " + plan.GetId() + "?", "Emergencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    plan.SetEmergencia(true);
                    parpadeo = true;   // que se vea en rojo enseguida, aunque la simulación esté parada
                    string texto = "MAYDAY – " + plan.GetId() + " – 7700\nEste vuelo tiene prioridad: al resolver conflictos no se le cambia la velocidad.";
                    if (hayAeropuerto == false)
                    {
                        texto = texto + "\nNo se ha podido leer aeropuerto.txt: sigue hacia su destino.";
                    }
                    else if (plan.HasArrived() == false)
                    {
                        plan.DesviarA(aeropuerto.GetCabecera());
                        GirarAvion(i);
                        texto = texto + "\nSe desvía directo a la pista de " + aeropuerto.GetNombre() + ".";
                    }
                    MessageBox.Show(texto, "MAYDAY");

                    // La ruta nueva hacia la pista puede cruzarse con otros vuelos: se vuelven a calcular los cambios
                    // (el vuelo en emergencia no se toca: MejorarVuelo y CambiarNivel lo saltan)
                    if (lista.BuscarConflictoFuturo(distanciaSeguridad) == true)
                    {
                        ProponerCambiosVelocidad();
                    }
                }
            }
            else
            {
                if (MessageBox.Show("¿Quitar la emergencia del vuelo " + plan.GetId() + "?", "Emergencia", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    plan.SetEmergencia(false);
                    if (plan.HasArrived() == false)   // si ya ha aterrizado, se queda en la pista
                    {
                        plan.VolverDestinoOriginal();
                        GirarAvion(i);
                        if (lista.BuscarConflictoFuturo(distanciaSeguridad) == true)
                        {
                            ProponerCambiosVelocidad();
                        }
                    }
                }
            }
            PintarEmergencias();
            panelSimulacion.Invalidate();
        }

        // Vuelve a dibujar la silueta del avión i girada hacia su destino actual (para cuando cambia de destino)
        private void GirarAvion(int i)
        {
            FlightPlan plan = lista.GetFlightPlan(i);
            Position actual = plan.GetCurrentPosition();
            Position final = plan.GetFinalPosition();
            float angulo = (float)(Math.Atan2(final.GetY() - actual.GetY(), final.GetX() - actual.GetX()) * 180 / Math.PI);

            Bitmap dibujo = new Bitmap(tamanoAvion, tamanoAvion);
            Graphics g = Graphics.FromImage(dibujo);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            estilo.DibujarAvion(g, tamanoAvion / 2f, tamanoAvion / 2f, 0.12f, angulo, estilo.GetColorAvion(i));
            g.Dispose();
            aviones[i].Image = dibujo;
        }
        private void Simulation_Load(object sender, EventArgs e)
        {

        }

        private void buttonEmergencia_Click(object sender, EventArgs e)
        {
            // Espera el clic en un avión para declararle o quitarle la 
            esperandoEmergencia = true;
            labelTormenta.Text = "Haz clic en el avión que declara (o deja) la emergencia";
        }
    }
}
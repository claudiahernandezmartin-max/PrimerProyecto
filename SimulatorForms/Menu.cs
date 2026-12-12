using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;
using System.IO;

namespace SimulatorForms
{
    public partial class Menu : Form
    {
        FlightPlanList lista = new FlightPlanList();

        // Valores por defecto si el usuario no los cambia
        double distanciaSeguridad = 15;
        double tiempoCiclo = 2;
        bool reiniciar = true; // false justo después de cargar un fichero, para seguir desde donde se guardó

        Estilo estilo = new Estilo();
        Label labelVuelos = new Label();   // "Vuelos cargados: N", abajo del todo
        // Títulos de los pasos (se ponen en verde con ✓ cuando ya están hechos)
        Label labelPaso1 = new Label();
        Label labelPaso2 = new Label();
        Label labelPaso3 = new Label();
        Label labelExtras = new Label();

        // Medidas de las tarjetas
        int margen = 40;
        int anchoTarjeta = 310;
        int altoTarjeta = 76;
        int hueco = 20;        // espacio entre las dos columnas
        int separacion = 12;   // espacio entre filas

        public Menu()
        {
            InitializeComponent();
            CrearInterfaz();
        }

        // Crea la cabecera y el menú ordenado por pasos: 1 vuelos, 2 distancia y ciclo, 3 simulación y, abajo, los extras
        private void CrearInterfaz()
        {
            estilo.PonerVentana(this, "Menú");
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            int y = estilo.GetAltoCabecera() + 20;   // altura por donde vamos colocando las cosas

            // Paso 1: elegir los vuelos
            y = PonerTituloPaso(labelPaso1, "1 · Elige los vuelos", "Escríbelos, ábrelos de un fichero o usa los de prueba", margen, y, 2 * anchoTarjeta + hueco);
            Panel[] paso1 = new Panel[4];
            paso1[0] = CrearTarjeta("Planes de vuelo", "Escribe los datos de los vuelos", "planes", false, 0);
            paso1[1] = CrearTarjeta("Cargar desde fichero", "Abre un fichero con vuelos", "carpeta", false, 1);
            paso1[2] = CrearTarjeta("Vuelos de prueba", "Carga los 8 vuelos de ejemplo", "prueba", false, 2);
            paso1[3] = CrearTarjeta("Continuar guardada", "Sigue donde lo dejaste", "historial", false, 3);
            y = ColocarTarjetas(paso1, margen, y) + 18;

            // Pasos 2 y 3, uno al lado del otro
            PonerTituloPaso(labelPaso2, "2 · Ajusta la seguridad", "Si no lo cambias: 15 de distancia y 2 minutos", margen, y, anchoTarjeta);
            y = PonerTituloPaso(labelPaso3, "3 · Simula", "Conflictos, velocidades, combustible y CO₂", margen + anchoTarjeta + hueco, y, anchoTarjeta); 
            Panel[] pasos23 = new Panel[2];
            pasos23[0] = CrearTarjeta("Distancia y ciclo", "Ajusta la seguridad y el tiempo", "parametros", false, 4);
            pasos23[1] = CrearTarjeta("Simulación", "Radar, tormentas y mapa de riesgos", "simulacion", true, 5);
            y = ColocarTarjetas(pasos23, margen, y) + 18;

            // Extras
            y = PonerTituloPaso(labelExtras, "Extras · Analiza", "Revisa lo que ha pasado y los datos de las compañías", margen, y, 2 * anchoTarjeta + hueco);
            Panel[] extras = new Panel[3];
            extras[0] = CrearTarjeta("Ver caja negra", "Repite una simulación grabada", "play", false, 6);
            extras[1] = CrearTarjeta("Compañías", "Teléfono y email de cada compañía", "planes", false, 7);
            extras[2] = CrearTarjeta("Estadísticas", "Conflictos y CO₂ por compañía", "datos", false, 8);
            y = ColocarTarjetas(extras, margen, y);

            // Texto de abajo con los vuelos que hay cargados
            estilo.PonerEtiqueta(labelVuelos);
            labelVuelos.ForeColor = Color.FromArgb(100, 110, 125);
            labelVuelos.AutoSize = false;
            labelVuelos.TextAlign = ContentAlignment.MiddleCenter;
            labelVuelos.Location = new Point(margen, y + 14);
            labelVuelos.Size = new Size(2 * anchoTarjeta + hueco, 24);
            this.Controls.Add(labelVuelos);

            this.ClientSize = new Size(2 * margen + 2 * anchoTarjeta + hueco, labelVuelos.Bottom + 20);
            estilo.PonerCabecera(this, "Deconflicting Tool", "Centro de control de vuelos", false);
            ActualizarContador();
        }

        // Pone el título de un paso en negrita y una frase de ayuda debajo, centrados en el ancho que recibe
        // Devuelve la altura donde acaba, para colocar lo siguiente debajo
        private int PonerTituloPaso(Label titulo, string texto, string ayuda, int x, int y, int ancho)
        {
            titulo.Text = texto;
            titulo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            titulo.ForeColor = Color.FromArgb(11, 31, 58);
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Location = new Point(x, y);
            titulo.Size = new Size(ancho, 24);
            this.Controls.Add(titulo);

            Label textoAyuda = new Label();
            textoAyuda.Text = ayuda;
            textoAyuda.Font = new Font("Segoe UI", 9);
            textoAyuda.ForeColor = Color.FromArgb(100, 110, 125);
            textoAyuda.TextAlign = ContentAlignment.MiddleCenter;
            textoAyuda.Location = new Point(x, y + 24);
            textoAyuda.Size = new Size(ancho, 18);
            this.Controls.Add(textoAyuda);

            return y + 46;
        }

        // Coloca las tarjetas de dos en dos a partir de (x, y)
        // Devuelve la altura donde acaba la última fila
        private int ColocarTarjetas(Panel[] tarjetas, int x, int y)
        {
            for (int i = 0; i < tarjetas.Length; i++)
            {
                int columna = i % 2;
                int fila = i / 2;
                tarjetas[i].Size = new Size(anchoTarjeta, altoTarjeta);
                int posX = x + columna * (anchoTarjeta + hueco);
                tarjetas[i].Location = new Point(posX, y + fila * (altoTarjeta + separacion));
                this.Controls.Add(tarjetas[i]);
            }
            int filas = (tarjetas.Length + 1) / 2;
            return y + filas * altoTarjeta + (filas - 1) * separacion;
        }

        // Crea una tarjeta usando únicamente Panel, PictureBox y Label.
        private Panel CrearTarjeta(string titulo, string descripcion, string icono, bool principal, int accion)
        {
            Panel tarjeta = new Panel();
            tarjeta.Size = new Size(anchoTarjeta, altoTarjeta);
            tarjeta.BorderStyle = BorderStyle.FixedSingle;
            tarjeta.Cursor = Cursors.Hand;

            Color fondo = Color.White;
            Color colorTitulo = Color.FromArgb(11, 31, 58);
            Color colorDescripcion = Color.FromArgb(100, 110, 125);
            Color fondoIcono = Color.FromArgb(226, 236, 252);
            Color colorIcono = estilo.GetColorAzul();

            if (principal)
            {
                fondo = Color.FromArgb(255, 112, 67);
                colorTitulo = Color.White;
                colorDescripcion = Color.White;
                fondoIcono = Color.FromArgb(255, 145, 110);
                colorIcono = Color.White;
            }

            tarjeta.BackColor = fondo;

            PictureBox imagen = new PictureBox();
            imagen.Location = new Point(18, (altoTarjeta - 52) / 2);
            imagen.Size = new Size(52, 52);
            imagen.BackColor = fondoIcono;
            imagen.SizeMode = PictureBoxSizeMode.CenterImage;
            imagen.Image = estilo.CrearIcono(icono, 28, colorIcono);

            Label etiquetaTitulo = new Label();
            etiquetaTitulo.Location = new Point(84, altoTarjeta / 2 - 22);
            etiquetaTitulo.Size = new Size(210, 24);
            etiquetaTitulo.Text = titulo;
            etiquetaTitulo.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            etiquetaTitulo.ForeColor = colorTitulo;
            etiquetaTitulo.BackColor = Color.Transparent;

            Label etiquetaDescripcion = new Label();
            etiquetaDescripcion.Location = new Point(84, altoTarjeta / 2 + 4);
            etiquetaDescripcion.Size = new Size(210, 22);
            etiquetaDescripcion.Text = descripcion;
            etiquetaDescripcion.Font = new Font("Segoe UI", 9);
            etiquetaDescripcion.ForeColor = colorDescripcion;
            etiquetaDescripcion.BackColor = Color.Transparent;

            tarjeta.Controls.Add(imagen);
            tarjeta.Controls.Add(etiquetaTitulo);
            tarjeta.Controls.Add(etiquetaDescripcion);

            AsignarAccion(tarjeta, accion);
            AsignarAccion(imagen, accion);
            AsignarAccion(etiquetaTitulo, accion);
            AsignarAccion(etiquetaDescripcion, accion);

            return tarjeta;
        }

        // Asigna la acción correspondiente a la tarjeta y a los controles que contiene.
        private void AsignarAccion(Control control, int accion)
        {
            if (accion == 0)
            {
                control.Click += planesDeVueloToolStripMenuItem_Click;
            }
            else if (accion == 1)
            {
                control.Click += cargarPlanesDesdeFicheroToolStripMenuItem_Click;
            }
            else if (accion == 2)
            {
                control.Click += cargarVuelosDePruebaToolStripMenuItem_Click;
            }
            else if (accion == 3)
            {
                control.Click += continuarSimulacionGuardadaToolStripMenuItem_Click;
            }
            else if (accion == 4)
            {
                control.Click += distanciaDeSeguridadYTiempoDeCicloToolStripMenuItem_Click;
            }
            else if (accion == 5)
            {
                control.Click += simulacionToolStripMenuItem_Click;
            }
            else if (accion == 6)
            {
                control.Click += verCajaNegraToolStripMenuItem_Click;
            }
            else if (accion == 7)
            {
                control.Click += companiasToolStripMenuItem_Click;
            }
            else if (accion == 8)
            {
                control.Click += estadisticasToolStripMenuItem_Click;
            }
        }

        // Actualiza el texto de abajo con el número de vuelos cargados y marca el paso 1 si ya hay vuelos
        private void ActualizarContador()
        {
            labelVuelos.Text = "Vuelos cargados: " + lista.GetNumber();
            if (lista.GetNumber() > 0)
            {
                labelPaso1.Text = "1 · Elige los vuelos  ✓";
                labelPaso1.ForeColor = Color.SeaGreen;
            }
            else
            {
                labelPaso1.Text = "1 · Elige los vuelos";
                labelPaso1.ForeColor = Color.FromArgb(11, 31, 58);
            }
        }

        private void planesDeVueloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FlightPlansInterface f = new FlightPlansInterface();
            f.SetLista(lista);
            f.ShowDialog();
            ActualizarContador();

        }

        private void simulacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Hacen falta al menos 2 vuelos (pueden ser más, por ejemplo los 8 de prueba)
            if (lista.GetNumber() < 2)
            {
                MessageBox.Show("Primero hay que introducir al menos dos planes de vuelo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Los vuelos empiezan desde su posición inicial, menos si se acaba de cargar un fichero
            if (reiniciar)
            {
                lista.Restart();
            }
            reiniciar = true;

            // Ahora se pasa la lista entera en vez de plan1 y plan2
            Simulation f = new Simulation(lista, distanciaSeguridad, tiempoCiclo);
            f.ShowDialog();
        }

        private void distanciaDeSeguridadYTiempoDeCicloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ParametrosForm f = new ParametrosForm();
            f.ShowDialog();

            if (f.GetAceptado() == true)
            {
                distanciaSeguridad = f.GetDistancia();
                tiempoCiclo = f.GetCiclo();
                labelPaso2.Text = "2 · Ajusta la seguridad  ✓";
                labelPaso2.ForeColor = Color.SeaGreen;
            }
        }

        // Elige el fichero de vuelos con un OpenFileDialog y lo carga en la lista
        private void cargarPlanesDesdeFicheroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.InitialDirectory = Application.StartupPath + "\\Todos los documentos";
            dialogo.Filter = "Ficheros de texto (*.txt)|*.txt";
            dialogo.RestoreDirectory = true;   
            // al cerrar, vuelve a la carpeta del programa

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                int resultado = lista.CargarFichero(dialogo.FileName);

                if (resultado == -1)
                {
                    MessageBox.Show("El fichero no existe.");
                }
                else if (resultado == -2)
                {
                    MessageBox.Show("Hay datos mal escritos o que faltan en el fichero.");
                }
                else if (resultado == -3)
                {
                    MessageBox.Show("Alguna velocidad del fichero no está permitida (tiene que ser mayor que 0 y como máximo 600).");
                }
                else if (resultado == -4)
                {
                    MessageBox.Show("Hay coordenadas fuera del espacio aéreo (x entre 0 y 680, y entre 0 y 560).");
                }
                else if (lista.GetNumber() == 0)
                {
                    MessageBox.Show("El fichero está vacío.");
                }
                else
                {
                    reiniciar = false; // la simulación seguirá desde la posición guardada
                    MessageBox.Show("Se han cargado " + lista.GetNumber() + " vuelos.");
                }
            }
            ActualizarContador();
        }
        // Carga el fichero de prueba sin tener que buscarlo (está en bin\Debug, junto al programa)
        private void cargarVuelosDePruebaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int resultado = lista.CargarFichero("Todos los documentos\\Fichero Vuelos Prueba.txt");

            if (resultado == -1)
            {
                MessageBox.Show("No se encuentra el fichero Fichero Vuelos Prueba.txt.");
            }
            else if (resultado == -2 || resultado == -3 || resultado == -4)
            {
                MessageBox.Show("El fichero de prueba tiene datos mal escritos.");
            }
            else
            {
                reiniciar = false;
                MessageBox.Show("Se han cargado " + lista.GetNumber() + " vuelos de prueba.");
            }
            ActualizarContador();
        }

        // Carga los vuelos que se guardaron con el botón Guardar, para seguir donde se dejó
        private void continuarSimulacionGuardadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int resultado = lista.CargarFichero("Todos los documentos\\vuelos_guardados.txt");

            if (resultado == -1)
            {
                MessageBox.Show("Todavía no hay ninguna simulación guardada.");
            }
            else if (resultado == -2 || resultado == -3 || resultado == -4)
            {
                MessageBox.Show("El fichero vuelos_guardados.txt tiene datos mal escritos.");
            }
            else
            {
                reiniciar = false; // la simulación seguirá desde la posición guardada
                MessageBox.Show("Se han cargado " + lista.GetNumber() + " vuelos. Abre Simulación para continuar.");
            }
            ActualizarContador();
        }

        // Abre la ventana de las compañías para ver, añadir y borrar sus datos de contacto
        private void companiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CompaniasForm f = new CompaniasForm();
            f.ShowDialog();
        }

        // Abre la ventana con la tabla y el gráfico de estadísticas por compañía
        private void estadisticasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EstadisticasForm f = new EstadisticasForm();
            f.ShowDialog();
        }

        // Elige un fichero de caja negra con un OpenFileDialog, lo carga y abre el reproductor
        private void verCajaNegraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.RestoreDirectory = true;
            dialogo.Title = "Elige una caja negra";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                Grabacion grabacion = new Grabacion();
                int resultado = grabacion.CargarFichero(dialogo.FileName);

                if (resultado == -1)
                {
                    MessageBox.Show("El fichero no existe o no se puede abrir.");
                }
                else if (resultado == -2)
                {
                    MessageBox.Show("El fichero no es una caja negra válida: tiene datos mal escritos o no tiene ningún ciclo.");
                }
                else
                {
                    ReproductorForm f = new ReproductorForm(grabacion);
                    f.ShowDialog();
                }
            }
        }
    }
}
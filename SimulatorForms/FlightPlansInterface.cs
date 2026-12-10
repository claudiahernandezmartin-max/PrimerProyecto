using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimulatorForms
{
    public partial class FlightPlansInterface : Form
    {
        FlightPlanList lista;
        public void SetLista(FlightPlanList lista)
        {
            this.lista = lista;

            // Si ya había vuelos guardados, los ponemos en las cajas para no tener que escribirlos otra vez
            if (lista.GetFlightPlan(0) != null)
            {
                PonerDatos(lista.GetFlightPlan(0), FP1_id, FP1_compania, FP1_vel, FP1_xi, FP1_yi, FP1_xf, FP1_yf);
            }
            if (lista.GetFlightPlan(1) != null)
            {
                PonerDatos(lista.GetFlightPlan(1), FP2_id, FP2_compania, FP2_vel, FP2_xi, FP2_yi, FP2_xf, FP2_yf);
            }
        }
        // Pone en las cajas los datos del vuelo p (identificador, compañía, velocidad y posiciones)
        private void PonerDatos(FlightPlan p, TextBox id, TextBox compania, TextBox vel, TextBox xi, TextBox yi, TextBox xf, TextBox yf)
        {
            id.Text = p.GetId();
            compania.Text = p.GetCompania();
            vel.Text = p.GetVelocidadInicial().ToString();
            xi.Text = p.GetInitialPosition().GetX().ToString();
            yi.Text = p.GetInitialPosition().GetY().ToString();
            xf.Text = p.GetFinalPosition().GetX().ToString();
            yf.Text = p.GetFinalPosition().GetY().ToString();
        }

        Estilo estilo = new Estilo();

        public FlightPlansInterface()
        {
            InitializeComponent();
            AplicarEstilo();
        }

        // Aspecto de la ventana: cada vuelo va en su "tarjeta" blanca
        private void AplicarEstilo()
        {
            estilo.PonerDialogo(this, "Planes de vuelo");

            Label[] etiquetas = { label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, label11, label12, labelCompania1, labelCompania2 };
            int i = 0;
            while (i < etiquetas.Length)
            {
                estilo.PonerEtiqueta(etiquetas[i]);
                etiquetas[i].BackColor = Color.Transparent;   // para que se vea la tarjeta blanca detrás
                i++;
            }

            TextBox[] cajas = { FP1_id, FP1_vel, FP1_xi, FP1_yi, FP1_xf, FP1_yf, FP2_id, FP2_vel, FP2_xi, FP2_yi, FP2_xf, FP2_yf, FP1_compania, FP2_compania };
            i = 0;
            while (i < cajas.Length)
            {
                estilo.PonerCaja(cajas[i]);
                i++;
            }

            FlightPlan1Label.Text = "Vuelo 1";
            FlightPlan2Label.Text = "Vuelo 2";
            Label[] titulos = { FlightPlan1Label, FlightPlan2Label };
            i = 0;
            while (i < titulos.Length)
            {
                titulos[i].Font = new Font("Segoe UI", 13, FontStyle.Bold);
                titulos[i].ForeColor = estilo.GetColorAzul();
                titulos[i].BackColor = Color.Transparent;
                i++;
            }

            AcceptButtonFlightplans.Text = "Aceptar";
            estilo.PonerBotonConIcono(AcceptButtonFlightplans, "aceptar", true);
            estilo.PonerBotonConIcono(button1, "varita", false);
            estilo.PonerBotonConIcono(buttonOchoVuelos, "planes", false);
            this.AcceptButton = AcceptButtonFlightplans;

            this.Paint += new PaintEventHandler(FlightPlansInterface_Paint);
            estilo.PonerCabecera(this, "Planes de vuelo", "Introduce los datos de los dos vuelos", true);
        }

        // Dibuja las dos tarjetas blancas detrás de los campos de cada vuelo
        private void FlightPlansInterface_Paint(object sender, PaintEventArgs e)
        {
            Control[] vuelo1 = { FlightPlan1Label, FP1_id, FP1_compania, label1, labelCompania1 };
            Control[] vuelo2 = { FlightPlan2Label, FP2_id, FP2_compania, label7, labelCompania2 };
            estilo.DibujarTarjetaFondo(e.Graphics, CajaDe(vuelo1));
            estilo.DibujarTarjetaFondo(e.Graphics, CajaDe(vuelo2));
        }

        // Rectángulo que rodea a un grupo de controles, con un poco de margen
        private Rectangle CajaDe(Control[] controles)
        {
            Rectangle r = controles[0].Bounds;
            int i = 1;
            while (i < controles.Length)
            {
                r = Rectangle.Union(r, controles[i].Bounds);
                i++;
            }
            r.Inflate(20, 16);
            return r;
        }

        private void AcceptButtonFlightplans_Click(object sender, EventArgs e)
        {
            try
            {
                // Avión 1: leer los datos
                string id1 = FP1_id.Text.Trim();
                double vel1 = Convert.ToDouble(FP1_vel.Text);
                double xi1 = Convert.ToDouble(FP1_xi.Text);
                double yi1 = Convert.ToDouble(FP1_yi.Text);
                double xf1 = Convert.ToDouble(FP1_xf.Text);
                double yf1 = Convert.ToDouble(FP1_yf.Text);

                // Avión 2: leer los datos
                string id2 = FP2_id.Text.Trim();
                double vel2 = Convert.ToDouble(FP2_vel.Text);
                double xi2 = Convert.ToDouble(FP2_xi.Text);
                double yi2 = Convert.ToDouble(FP2_yi.Text);
                double xf2 = Convert.ToDouble(FP2_xf.Text);
                double yf2 = Convert.ToDouble(FP2_yf.Text);

                // Comprobaciones ANTES de crear los vuelos

                if (id1 == "" || id2 == "")
                {
                    MessageBox.Show("Los dos vuelos necesitan un identificador.");
                    return;
                }
                if (id1 == id2)
                {
                    MessageBox.Show("Los dos vuelos no pueden tener el mismo identificador.");
                    return;
                }

                // La compañía: no puede estar vacía ni tener espacios (si no, el fichero de vuelos no se podría leer)
                string compania1 = FP1_compania.Text.Trim();
                string compania2 = FP2_compania.Text.Trim();
                if (compania1 == "" || compania2 == "")
                {
                    MessageBox.Show("Los dos vuelos necesitan una compañía.");
                    return;
                }
                if (compania1.Split(' ').Length > 1 || compania2.Split(' ').Length > 1 || id1.Split(' ').Length > 1 || id2.Split(' ').Length > 1)
                {
                    MessageBox.Show("El identificador y la compañía tienen que ser una sola palabra, sin espacios (por ejemplo AirEuropa).");
                    return;
                }

                // Ahora sí, creamos los vuelos
                FlightPlan plan1 = new FlightPlan(id1, xi1, yi1, xf1, yf1, vel1);
                FlightPlan plan2 = new FlightPlan(id2, xi2, yi2, xf2, yf2, vel2);
                plan1.SetCompania(compania1);
                plan2.SetCompania(compania2);

                if (plan1.PosicionesValidas() == false || plan2.PosicionesValidas() == false)
                {
                    MessageBox.Show("Las coordenadas tienen que estar dentro del espacio aéreo: x entre 0 y " + plan1.GetXMaxima() + ", y entre 0 y " + plan1.GetYMaxima() + ".");
                    return;
                }

                // Comprobamos que las velocidades están permitidas
                if (plan1.VelocidadValida(vel1) == false || plan2.VelocidadValida(vel2) == false)
                {
                    MessageBox.Show("La velocidad tiene que ser mayor que 0 y como máximo " + plan1.GetVelocidadMaxima());
                    return;
                }

                // Quitamos los vuelos anteriores para que no se acumulen
                lista.Vaciar();

                // Añadir los dos a la lista y cerrar
                lista.AddFlightPlan(plan1);
                lista.AddFlightPlan(plan2);
                Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Hay algún dato mal escrito. Revisa que los números sean correctos.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Alguno de los números es demasiado grande.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Vuelo 1
            FP1_id.Text = "IB101";
            FP1_compania.Text = "Iberia";
            FP1_vel.Text = "100";
            FP1_xi.Text = "0";
            FP1_yi.Text = "0";
            FP1_xf.Text = "250";
            FP1_yf.Text = "250";

            // Vuelo 2 (se cruza con el 1 en el centro, así hay conflicto)
            FP2_id.Text = "VY202";
            FP2_compania.Text = "Vueling";
            FP2_vel.Text = "100";
            FP2_xi.Text = "0";
            FP2_yi.Text = "250";
            FP2_xf.Text = "250";
            FP2_yf.Text = "0";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int resultado = lista.CargarFichero("Todos los documentos\\vuelos8.txt");
            if (resultado != 0)
            {
                MessageBox.Show("No se ha podido cargar el fichero vuelos8.txt.");
            }
            Close();
        }
    }
}
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FlightDataForm : Form
    {
        FlightPlanList lista;
        double tiempoCiclo;   // minutos de cada ciclo, para calcular la hora de llegada
        Estilo estilo = new Estilo();
        GestionCompanias gestorCompanias = new GestionCompanias("Todos los documentos\\usuarios.db");   //Teléfono y email de cada compañía

        // Constructor. Recibe los vuelos y la duración de un ciclo
        public FlightDataForm(FlightPlanList lista, double tiempoCiclo)
        {
            InitializeComponent();
            AplicarEstilo();

            this.lista = lista;
            this.tiempoCiclo = tiempoCiclo;

            CargarDatos();
        }

        public FlightDataForm()
        {
            InitializeComponent();
            AplicarEstilo();
        }

        // Aspecto de la ventana: cabecera y tabla con los colores del programa
        private void AplicarEstilo()
        {
            estilo.PonerVentana(this, "Datos de vuelo");
            this.ClientSize = new Size(1000, 440);
            estilo.PonerTabla(dataGridViewVuelos);
            estilo.PonerCabecera(this, "Datos de vuelo", "Pulsa un vuelo para ver sus distancias", false);
        }

        // Rellena la tabla con los datos de todos los vuelos (como el grid del BLO2)
        private void CargarDatos()
        {
            dataGridViewVuelos.ColumnCount = 9;
            dataGridViewVuelos.Columns[0].HeaderText = "Identificador";
            dataGridViewVuelos.Columns[1].HeaderText = "Compañía";
            dataGridViewVuelos.Columns[2].HeaderText = "Velocidad";
            dataGridViewVuelos.Columns[3].HeaderText = "Nivel";
            dataGridViewVuelos.Columns[4].HeaderText = "Posición actual";
            dataGridViewVuelos.Columns[5].HeaderText = "Ha llegado";
            dataGridViewVuelos.Columns[6].HeaderText = "Llegada";
            dataGridViewVuelos.Columns[7].HeaderText = "Teléfono";
            dataGridViewVuelos.Columns[8].HeaderText = "Email";

            dataGridViewVuelos.RowCount = lista.GetNumber();   // tantas filas como vuelos
            for (int j = 0; j < lista.GetNumber(); j++)
            {
                FlightPlan plan = lista.GetFlightPlan(j);

                string llegado = "No";
                string horaLlegada = lista.HoraTexto(lista.MinutosReloj(tiempoCiclo) + plan.TiempoHastaLlegada());
                if (plan.HasArrived() == true)
                {
                    llegado = "Sí";
                    horaLlegada = "-";
                }

                dataGridViewVuelos.Rows[j].Cells[0].Value = plan.GetId();
                dataGridViewVuelos.Rows[j].Cells[1].Value = plan.GetCompania();
                dataGridViewVuelos.Rows[j].Cells[2].Value = plan.GetVelocidad().ToString("F2");
                dataGridViewVuelos.Rows[j].Cells[3].Value = "FL" + plan.GetNivel();
                dataGridViewVuelos.Rows[j].Cells[4].Value = "(" + plan.GetCurrentPosition().GetX().ToString("F2") + ", "
                                                           + plan.GetCurrentPosition().GetY().ToString("F2") + ")";
                dataGridViewVuelos.Rows[j].Cells[5].Value = llegado;
                dataGridViewVuelos.Rows[j].Cells[6].Value = horaLlegada;
                dataGridViewVuelos.Rows[j].Cells[7].Value = gestorCompanias.BuscarTelefono(plan.GetCompania());
                dataGridViewVuelos.Rows[j].Cells[8].Value = gestorCompanias.BuscarEmail(plan.GetCompania());
            }
        }

        private void DataGridViewVuelos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < lista.GetNumber())
            {
                DistanceForm df = new DistanceForm(lista, e.RowIndex);
                df.ShowDialog();
            }
        }
    }
}
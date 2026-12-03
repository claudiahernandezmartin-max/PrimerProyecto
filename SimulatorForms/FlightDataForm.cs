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
        Estilo estilo = new Estilo();

        public FlightDataForm(FlightPlanList lista)
        {
            InitializeComponent();
            AplicarEstilo();

            this.lista = lista;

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
            this.ClientSize = new Size(780, 440);
            estilo.PonerTabla(dataGridViewVuelos);
            estilo.PonerCabecera(this, "Datos de vuelo", "Pulsa un vuelo para ver sus distancias", false);
        }

        // Rellena la tabla con los datos de todos los vuelos (como el grid del BLO2)
        private void CargarDatos()
        {
            dataGridViewVuelos.ColumnCount = 5;
            dataGridViewVuelos.Columns[0].HeaderText = "Identificador";
            dataGridViewVuelos.Columns[1].HeaderText = "Compañía";
            dataGridViewVuelos.Columns[2].HeaderText = "Velocidad";
            dataGridViewVuelos.Columns[3].HeaderText = "Posición actual";
            dataGridViewVuelos.Columns[4].HeaderText = "Ha llegado";

            dataGridViewVuelos.RowCount = lista.GetNumber();   // tantas filas como vuelos
            for (int j = 0; j < lista.GetNumber(); j++)
            {
                FlightPlan plan = lista.GetFlightPlan(j);

                string llegado = "No";
                if (plan.HasArrived() == true)
                {
                    llegado = "Sí";
                }

                dataGridViewVuelos.Rows[j].Cells[0].Value = plan.GetId();
                dataGridViewVuelos.Rows[j].Cells[1].Value = plan.GetCompania();
                dataGridViewVuelos.Rows[j].Cells[2].Value = plan.GetVelocidad().ToString("F2");
                dataGridViewVuelos.Rows[j].Cells[3].Value = "(" + plan.GetCurrentPosition().GetX().ToString("F2") + ", "
                                                           + plan.GetCurrentPosition().GetY().ToString("F2") + ")";
                dataGridViewVuelos.Rows[j].Cells[4].Value = llegado;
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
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
    public partial class DistanceForm : Form
    {
        FlightPlanList lista;       // todos los vuelos
        int seleccionado;           // posición del vuelo que se ha elegido en la tabla
        Estilo estilo = new Estilo();

        // Constructor. Recibe la lista de vuelos y la posición del vuelo elegido
        public DistanceForm(FlightPlanList lista, int seleccionado)
        {
            InitializeComponent();
            this.lista = lista;
            this.seleccionado = seleccionado;

            // Aspecto de la ventana (igual que el resto del programa)
            estilo.PonerDialogo(this, "Distancias");
            estilo.PonerTabla(dataGridViewDistancias);
            estilo.PonerCabecera(this, "Distancias", "Vuelo seleccionado: " + lista.GetFlightPlan(seleccionado).GetId(), true);

            CargarDistancias();
        }

        // Rellena la tabla con la distancia actual entre el vuelo elegido y cada uno de los demás
        private void CargarDistancias()
        {
            FlightPlan plan = lista.GetFlightPlan(seleccionado);

            dataGridViewDistancias.ColumnCount = 2;
            dataGridViewDistancias.Columns[0].HeaderText = "Vuelo";
            dataGridViewDistancias.Columns[1].HeaderText = "Distancia";
            dataGridViewDistancias.RowCount = lista.GetNumber() - 1;   // todos menos el elegido

            int fila = 0;   // fila de la tabla donde escribimos (no es la misma que i, porque saltamos el elegido)
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                if (i != seleccionado)
                {
                    FlightPlan otro = lista.GetFlightPlan(i);
                    double distancia = plan.GetCurrentPosition().Distancia(otro.GetCurrentPosition());
                    dataGridViewDistancias.Rows[fila].Cells[0].Value = otro.GetId();
                    dataGridViewDistancias.Rows[fila].Cells[1].Value = distancia.ToString("F2");
                    fila++;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class EstadisticasForm : Form
    {
        GestionCompanias gestor = new GestionCompanias("Todos los documentos\\usuarios.db");
        List<TotalCompania> totales = new List<TotalCompania>();
        int criterio = 0;   // lo que enseña el gráfico: 0 conflictos, 1 cambios de velocidad y 2 CO2
        Estilo estilo = new Estilo();

        public EstadisticasForm()
        {
            InitializeComponent();

            // Aspecto de la ventana (igual que las demás)
            estilo.PonerDialogo(this, "Estadísticas");
            estilo.PonerTabla(dataGridViewEstadisticas);
            estilo.PonerEtiqueta(labelGrafico);
            labelGrafico.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            estilo.PonerBotonSecundario(buttonConflictos);
            estilo.PonerBotonSecundario(buttonCambios);
            estilo.PonerBotonSecundario(buttonCO2);
            estilo.PonerBotonSecundario(buttonBorrar);
            panelGrafico.BackColor = Color.White;
        }

        // Al abrir la ventana prepara la tabla y carga las estadísticas
        private void EstadisticasForm_Load(object sender, EventArgs e)
        {
            dataGridViewEstadisticas.ReadOnly = true;
            dataGridViewEstadisticas.AllowUserToAddRows = false;
            dataGridViewEstadisticas.ColumnCount = 4;
            dataGridViewEstadisticas.Columns[0].HeaderText = "Compañía";
            dataGridViewEstadisticas.Columns[1].HeaderText = "Conflictos";
            dataGridViewEstadisticas.Columns[2].HeaderText = "Cambios";
            dataGridViewEstadisticas.Columns[3].HeaderText = "CO₂ de más (kg)";
            CargarDatos();
        }

        // Lee los totales ordenados por lo que enseña el gráfico, rellena la tabla y repinta el gráfico
        private void CargarDatos()
        {
            totales = gestor.TodosLosTotales(criterio);
            if (totales == null)
            {
                MessageBox.Show("No se han podido leer las estadísticas. Comprueba que usuarios.db tiene la tabla estadisticas.");
                totales = new List<TotalCompania>();
            }

            dataGridViewEstadisticas.Rows.Clear();
            if (totales.Count > 0)
            {
                dataGridViewEstadisticas.RowCount = totales.Count;
            }
            for (int j = 0; j < totales.Count; j++)
            {
                dataGridViewEstadisticas.Rows[j].Cells[0].Value = totales[j].GetNombre();
                dataGridViewEstadisticas.Rows[j].Cells[1].Value = totales[j].GetConflictos();
                dataGridViewEstadisticas.Rows[j].Cells[2].Value = totales[j].GetCambios();
                dataGridViewEstadisticas.Rows[j].Cells[3].Value = totales[j].GetCo2();
            }

            labelGrafico.Text = "Gráfico: " + NombreCriterio();
            panelGrafico.Invalidate();
        }

        // Devuelve el nombre de lo que enseña el gráfico
        private string NombreCriterio()
        {
            if (criterio == 0)
            {
                return "conflictos por compañía";
            }
            else if (criterio == 1)
            {
                return "cambios de velocidad por compañía";
            }
            else
            {
                return "kg de CO₂ de más por compañía";
            }
        }

        // Devuelve el color de las barras según lo que enseña el gráfico
        private Color ColorCriterio()
        {
            if (criterio == 0)
            {
                return Color.FromArgb(220, 53, 69);    // rojo para los conflictos
            }
            else if (criterio == 1)
            {
                return estilo.GetColorAzul();          // azul para los cambios
            }
            else
            {
                return Color.FromArgb(120, 120, 120);  // gris para el CO2
            }
        }

        // Dibuja el gráfico de barras: una barra por compañía y la más alta ocupa todo el ancho
        private void panelGrafico_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Font letra = new Font("Segoe UI", 9);

            if (totales.Count == 0)
            {
                g.DrawString("Todavía no hay estadísticas: acepta algún cambio de velocidad en la simulación.", letra, Brushes.Gray, 10, 10);
                return;
            }

            // Buscamos el valor más alto para saber la escala
            int maximo = 0;
            for (int i = 0; i < totales.Count; i++)
            {
                if (totales[i].GetValor(criterio) > maximo)
                {
                    maximo = totales[i].GetValor(criterio);
                }
            }

            int margen = 10;
            int anchoNombre = 100;   // sitio para el nombre de la compañía, a la izquierda
            int anchoNumero = 60;    // sitio para el número, al final de la barra
            int anchoMaximo = panelGrafico.Width - anchoNombre - anchoNumero - 2 * margen;
            int altoFila = (panelGrafico.Height - 2 * margen) / totales.Count;
            if (altoFila > 40)
            {
                altoFila = 40;
            }

            SolidBrush pincel = new SolidBrush(ColorCriterio());
            for (int i = 0; i < totales.Count; i++)
            {
                int valor = totales[i].GetValor(criterio);
                int y = margen + i * altoFila;

                // Largo de la barra proporcional al máximo (si el valor es 0 o negativo, no hay barra)
                int ancho = 0;
                if (maximo > 0 && valor > 0)
                {
                    ancho = valor * anchoMaximo / maximo;
                }

                g.DrawString(totales[i].GetNombre(), letra, Brushes.Black, margen, y + altoFila / 4);
                g.FillRectangle(pincel, margen + anchoNombre, y + altoFila / 6, ancho, altoFila * 2 / 3);
                g.DrawString(valor.ToString(), letra, Brushes.Black, margen + anchoNombre + ancho + 5, y + altoFila / 4);
            }
        }

        // Botón Conflictos: el gráfico y la tabla pasan a enseñar los conflictos
        private void buttonConflictos_Click(object sender, EventArgs e)
        {
            criterio = 0;
            CargarDatos();
        }

        // Botón Cambios: el gráfico y la tabla pasan a enseñar los cambios de velocidad
        private void buttonCambios_Click(object sender, EventArgs e)
        {
            criterio = 1;
            CargarDatos();
        }

        // Botón CO2: el gráfico y la tabla pasan a enseñar el CO2 de más
        private void buttonCO2_Click(object sender, EventArgs e)
        {
            criterio = 2;
            CargarDatos();
        }

        // Botón Borrar estadísticas: pregunta y, si se acepta, vacía la tabla estadisticas
        private void buttonBorrar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres borrar todas las estadísticas? No se pueden recuperar.",
                "Borrar estadísticas", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.No)
            {
                return;
            }

            if (gestor.BorrarEstadisticas() == true)
            {
                MessageBox.Show("Estadísticas borradas.");
            }
            else
            {
                MessageBox.Show("Error con la base de datos.");
            }
            CargarDatos();
        }

        private void labelGrafico_Click(object sender, EventArgs e)
        {

        }
    }
}
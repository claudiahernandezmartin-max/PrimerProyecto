using System;
using System.Data;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class CompaniasForm : Form
    {
        GestionCompanias gestor = new GestionCompanias("Todos los documentos\\usuarios.db");
        Estilo estilo = new Estilo();

        public CompaniasForm()
        {
            InitializeComponent();

            // Aspecto de la ventana (igual que las demás)
            estilo.PonerDialogo(this, "Compañías");
            estilo.PonerTabla(dataGridViewCompanias);
            estilo.PonerEtiqueta(labelNombre);
            estilo.PonerEtiqueta(labelTelefono);
            estilo.PonerEtiqueta(labelEmail);
            estilo.PonerCaja(textBoxNombre);
            estilo.PonerCaja(textBoxTelefono);
            estilo.PonerCaja(textBoxEmail);
            estilo.PonerBotonPrincipal(buttonAnadir);
            estilo.PonerBotonSecundario(buttonBorrar);
        }

        // Al abrir la ventana prepara la tabla y enseña las compañías de la base de datos
        private void CompaniasForm_Load(object sender, EventArgs e)
        {
            dataGridViewCompanias.ReadOnly = true;
            dataGridViewCompanias.AllowUserToAddRows = false;
            dataGridViewCompanias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCompanias.ColumnCount = 3;
            dataGridViewCompanias.Columns[0].HeaderText = "Compañía";
            dataGridViewCompanias.Columns[1].HeaderText = "Teléfono";
            dataGridViewCompanias.Columns[2].HeaderText = "Email";
            MostrarCompanias();
        }

        // Pone en la tabla todas las compañías de la base de datos
        private void MostrarCompanias()
        {
            dataGridViewCompanias.Rows.Clear();

            DataTable tabla = gestor.ListaCompanias();
            if (tabla == null)
            {
                MessageBox.Show("No se han podido leer las compañías. Comprueba que usuarios.db tiene la tabla companias.");
                return;
            }

            if (tabla.Rows.Count > 0)
            {
                dataGridViewCompanias.RowCount = tabla.Rows.Count;
            }
            for (int j = 0; j < tabla.Rows.Count; j++)
            {
                dataGridViewCompanias.Rows[j].Cells[0].Value = tabla.Rows[j]["nombre"].ToString();
                dataGridViewCompanias.Rows[j].Cells[1].Value = tabla.Rows[j]["telefono"].ToString();
                dataGridViewCompanias.Rows[j].Cells[2].Value = tabla.Rows[j]["email"].ToString();
            }
        }

        // Dice si el teléfono solo tiene cifras y como mínimo 9. Recibe el texto y devuelve true si es válido
        private bool TelefonoValido(string telefono)
        {
            if (telefono.Length < 9)
            {
                return false;
            }
            for (int i = 0; i < telefono.Length; i++)
            {
                if (telefono[i] < '0' || telefono[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }

        // Botón Añadir: comprueba los datos escritos y guarda la compañía nueva
        private void buttonAnadir_Click(object sender, EventArgs e)
        {
            string nombre = textBoxNombre.Text.Trim();
            string telefono = textBoxTelefono.Text.Trim();
            string email = textBoxEmail.Text.Trim();

            if (nombre == "" || telefono == "" || email == "")
            {
                MessageBox.Show("Escribe el nombre, el teléfono y el email de la compañía.");
                return;
            }
            // En los ficheros de vuelos los datos se separan con espacios, así que el nombre no puede tener ninguno
            if (nombre.Contains(" ") == true)
            {
                MessageBox.Show("El nombre no puede tener espacios (por ejemplo AirEuropa en vez de Air Europa).");
                return;
            }
            // Una comilla simple estropearía el texto SQL
            if (nombre.Contains("'") == true || email.Contains("'") == true)
            {
                MessageBox.Show("El nombre y el email no pueden tener comillas.");
                return;
            }
            if (TelefonoValido(telefono) == false)
            {
                MessageBox.Show("El teléfono tiene que ser un número de al menos 9 cifras, sin espacios ni letras.");
                return;
            }
            if (email.Contains("@") == false)
            {
                MessageBox.Show("El email tiene que tener una @.");
                return;
            }

            int resultado = gestor.AnadirCompania(nombre, telefono, email);
            if (resultado == 0)
            {
                MessageBox.Show("Compañía añadida.");
                textBoxNombre.Text = "";
                textBoxTelefono.Text = "";
                textBoxEmail.Text = "";
                MostrarCompanias();
            }
            else if (resultado == 1)
            {
                MessageBox.Show("Ya existe una compañía con ese nombre.");
            }
            else
            {
                MessageBox.Show("Error con la base de datos.");
            }
        }

        // Botón Borrar: borra la compañía cuyo nombre está escrito (se puede elegir haciendo clic en la tabla)
        private void buttonBorrar_Click(object sender, EventArgs e)
        {
            string nombre = textBoxNombre.Text.Trim();
            if (nombre == "")
            {
                MessageBox.Show("Haz clic en una compañía de la tabla o escribe su nombre.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres borrar " + nombre + "?", "Borrar compañía", MessageBoxButtons.YesNo);
            if (respuesta == DialogResult.No)
            {
                return;
            }

            int resultado = gestor.BorrarCompania(nombre);
            if (resultado == 0)
            {
                MessageBox.Show("Compañía borrada.");
                textBoxNombre.Text = "";
                textBoxTelefono.Text = "";
                textBoxEmail.Text = "";
                MostrarCompanias();
            }
            else if (resultado == 1)
            {
                MessageBox.Show("No existe ninguna compañía con ese nombre.");
            }
            else
            {
                MessageBox.Show("Error con la base de datos.");
            }
        }


        // Al hacer clic en una fila, sus datos pasan a las cajas de texto
        private void dataGridViewCompanias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridViewCompanias.RowCount)
            {
                return;
            }
            textBoxNombre.Text = dataGridViewCompanias.Rows[e.RowIndex].Cells[0].Value.ToString();
            textBoxTelefono.Text = dataGridViewCompanias.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBoxEmail.Text = dataGridViewCompanias.Rows[e.RowIndex].Cells[2].Value.ToString();
        }
    }
}
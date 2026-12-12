using System;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    partial class Simulation : Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelSimulacion = new System.Windows.Forms.PictureBox();
            this.buttonMover = new System.Windows.Forms.Button();
            this.buttonIniciar = new System.Windows.Forms.Button();
            this.buttonDetener = new System.Windows.Forms.Button();
            this.timerSimulacion = new System.Windows.Forms.Timer(this.components);
            this.buttonVerDatos = new System.Windows.Forms.Button();
            this.Conflicte = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.labelEstado = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewVelocidades = new System.Windows.Forms.DataGridView();
            this.columnaVuelo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnaVelocidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnaNivel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonVelocidadesOriginales = new System.Windows.Forms.Button();
            this.labelDistancia = new System.Windows.Forms.Label();
            this.buttonGuardar = new System.Windows.Forms.Button();
            this.buttonDeshacer = new System.Windows.Forms.Button();
            this.buttonCajaNegra = new System.Windows.Forms.Button();
            this.labelHora = new System.Windows.Forms.Label();
            this.buttonMapa = new System.Windows.Forms.Button();
            this.labelRadio = new System.Windows.Forms.Label();
            this.textBoxRadio = new System.Windows.Forms.TextBox();
            this.labelViento = new System.Windows.Forms.Label();
            this.textBoxVientoX = new System.Windows.Forms.TextBox();
            this.textBoxVientoY = new System.Windows.Forms.TextBox();
            this.buttonAnadirTormenta = new System.Windows.Forms.Button();
            this.buttonQuitarTormentas = new System.Windows.Forms.Button();
            this.labelTormenta = new System.Windows.Forms.Label();
            this.buttonInformeCambios = new System.Windows.Forms.Button();
            this.buttonRadar = new System.Windows.Forms.Button();
            this.buttonSecuencia = new System.Windows.Forms.Button();
            this.timerRadar = new System.Windows.Forms.Timer(this.components);
            this.toolTipAyuda = new System.Windows.Forms.ToolTip(this.components);
            this.buttonEmergencia = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.panelSimulacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVelocidades)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSimulacion
            // 
            this.panelSimulacion.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panelSimulacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSimulacion.Location = new System.Drawing.Point(20, 12);
            this.panelSimulacion.Name = "panelSimulacion";
            this.panelSimulacion.Size = new System.Drawing.Size(688, 581);
            this.panelSimulacion.TabIndex = 0;
            this.panelSimulacion.TabStop = false;
            this.panelSimulacion.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSimulacion_Paint);
            this.panelSimulacion.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelSimulacion_MouseClick);
            // 
            // buttonMover
            // 
            this.buttonMover.Location = new System.Drawing.Point(1030, 12);
            this.buttonMover.Name = "buttonMover";
            this.buttonMover.Size = new System.Drawing.Size(130, 48);
            this.buttonMover.TabIndex = 1;
            this.buttonMover.Text = "Mover";
            this.toolTipAyuda.SetToolTip(this.buttonMover, "Avanza un solo ciclo");
            this.buttonMover.UseVisualStyleBackColor = true;
            this.buttonMover.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonIniciar
            // 
            this.buttonIniciar.Location = new System.Drawing.Point(737, 12);
            this.buttonIniciar.Name = "buttonIniciar";
            this.buttonIniciar.Size = new System.Drawing.Size(143, 48);
            this.buttonIniciar.TabIndex = 2;
            this.buttonIniciar.Text = "Iniciar";
            this.toolTipAyuda.SetToolTip(this.buttonIniciar, "Mueve los aviones solos, un ciclo detrás de otro");
            this.buttonIniciar.UseVisualStyleBackColor = true;
            this.buttonIniciar.Click += new System.EventHandler(this.buttonIniciar_Click);
            // 
            // buttonDetener
            // 
            this.buttonDetener.Enabled = false;
            this.buttonDetener.Location = new System.Drawing.Point(890, 12);
            this.buttonDetener.Name = "buttonDetener";
            this.buttonDetener.Size = new System.Drawing.Size(130, 48);
            this.buttonDetener.TabIndex = 3;
            this.buttonDetener.Text = "Detener";
            this.toolTipAyuda.SetToolTip(this.buttonDetener, "Para el movimiento automático");
            this.buttonDetener.UseVisualStyleBackColor = true;
            this.buttonDetener.Click += new System.EventHandler(this.buttonDetener_Click);
            // 
            // timerSimulacion
            // 
            this.timerSimulacion.Tick += new System.EventHandler(this.timerSimulacion_Tick);
            // 
            // buttonVerDatos
            // 
            this.buttonVerDatos.Location = new System.Drawing.Point(897, 356);
            this.buttonVerDatos.Name = "buttonVerDatos";
            this.buttonVerDatos.Size = new System.Drawing.Size(130, 48);
            this.buttonVerDatos.TabIndex = 4;
            this.buttonVerDatos.Text = "Ver datos";
            this.toolTipAyuda.SetToolTip(this.buttonVerDatos, "Datos de todos los vuelos y distancias entre ellos");
            this.buttonVerDatos.UseVisualStyleBackColor = true;
            this.buttonVerDatos.Click += new System.EventHandler(this.buttonVerDatos_Click_1);
            // 
            // Conflicte
            // 
            this.Conflicte.Location = new System.Drawing.Point(1037, 356);
            this.Conflicte.Name = "Conflicte";
            this.Conflicte.Size = new System.Drawing.Size(130, 48);
            this.Conflicte.TabIndex = 5;
            this.Conflicte.Text = "Conflicto";
            this.toolTipAyuda.SetToolTip(this.Conflicte, "Comprueba si habrá conflicto y propone cambios de velocidad");
            this.Conflicte.UseVisualStyleBackColor = true;
            this.Conflicte.Click += new System.EventHandler(this.Conflicte_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(890, 70);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 48);
            this.button1.TabIndex = 6;
            this.button1.Text = "Restart";
            this.toolTipAyuda.SetToolTip(this.button1, "Vuelve a poner los aviones al principio");
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Restart_Click);
            // 
            // labelEstado
            // 
            this.labelEstado.Location = new System.Drawing.Point(750, 455);
            this.labelEstado.Name = "labelEstado";
            this.labelEstado.Size = new System.Drawing.Size(410, 48);
            this.labelEstado.TabIndex = 7;
            this.labelEstado.Text = "Estado";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(730, 136);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(300, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Vuelos, velocidades y niveles (clic para cambiar)";
            // 
            // dataGridViewVelocidades
            // 
            this.dataGridViewVelocidades.AllowUserToAddRows = false;
            this.dataGridViewVelocidades.AllowUserToDeleteRows = false;
            this.dataGridViewVelocidades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewVelocidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewVelocidades.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnaVuelo,
            this.columnaVelocidad,
            this.columnaNivel});
            this.dataGridViewVelocidades.Location = new System.Drawing.Point(730, 160);
            this.dataGridViewVelocidades.Name = "dataGridViewVelocidades";
            this.dataGridViewVelocidades.RowHeadersVisible = false;
            this.dataGridViewVelocidades.RowHeadersWidth = 51;
            this.dataGridViewVelocidades.RowTemplate.Height = 24;
            this.dataGridViewVelocidades.Size = new System.Drawing.Size(446, 180);
            this.dataGridViewVelocidades.TabIndex = 9;
            this.dataGridViewVelocidades.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewVelocidades_CellEndEdit);
            // 
            // columnaVuelo
            // 
            this.columnaVuelo.HeaderText = "Vuelo";
            this.columnaVuelo.MinimumWidth = 6;
            this.columnaVuelo.Name = "columnaVuelo";
            // 
            // columnaVelocidad
            // 
            this.columnaVelocidad.HeaderText = "Velocidad";
            this.columnaVelocidad.MinimumWidth = 6;
            this.columnaVelocidad.Name = "columnaVelocidad";
            // 
            // columnaNivel
            // 
            this.columnaNivel.HeaderText = "Nivel (FL)";
            this.columnaNivel.MinimumWidth = 6;
            this.columnaNivel.Name = "columnaNivel";
            // 
            // buttonVelocidadesOriginales
            // 
            this.buttonVelocidadesOriginales.Location = new System.Drawing.Point(757, 356);
            this.buttonVelocidadesOriginales.Name = "buttonVelocidadesOriginales";
            this.buttonVelocidadesOriginales.Size = new System.Drawing.Size(130, 48);
            this.buttonVelocidadesOriginales.TabIndex = 10;
            this.buttonVelocidadesOriginales.Text = "Originales";
            this.toolTipAyuda.SetToolTip(this.buttonVelocidadesOriginales, "Vuelve a las velocidades que tenían los vuelos al principio");
            this.buttonVelocidadesOriginales.UseVisualStyleBackColor = true;
            this.buttonVelocidadesOriginales.Click += new System.EventHandler(this.buttonVelocidadesOriginales_Click);
            // 
            // labelDistancia
            // 
            this.labelDistancia.Location = new System.Drawing.Point(750, 423);
            this.labelDistancia.Name = "labelDistancia";
            this.labelDistancia.Size = new System.Drawing.Size(410, 24);
            this.labelDistancia.TabIndex = 11;
            this.labelDistancia.Text = "Pareja más cercana";
            // 
            // buttonGuardar
            // 
            this.buttonGuardar.Location = new System.Drawing.Point(1030, 70);
            this.buttonGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.buttonGuardar.Name = "buttonGuardar";
            this.buttonGuardar.Size = new System.Drawing.Size(130, 48);
            this.buttonGuardar.TabIndex = 13;
            this.buttonGuardar.Text = "Guardar";
            this.toolTipAyuda.SetToolTip(this.buttonGuardar, "Guarda la simulación para seguir otro día desde el Menú");
            this.buttonGuardar.UseVisualStyleBackColor = true;
            this.buttonGuardar.Click += new System.EventHandler(this.buttonGuardar_Click);
            // 
            // buttonDeshacer
            // 
            this.buttonDeshacer.Location = new System.Drawing.Point(737, 70);
            this.buttonDeshacer.Name = "buttonDeshacer";
            this.buttonDeshacer.Size = new System.Drawing.Size(143, 48);
            this.buttonDeshacer.TabIndex = 14;
            this.buttonDeshacer.Text = "Deshacer Paso";
            this.toolTipAyuda.SetToolTip(this.buttonDeshacer, "Vuelve un ciclo atrás");
            this.buttonDeshacer.UseVisualStyleBackColor = true;
            this.buttonDeshacer.Click += new System.EventHandler(this.buttonDeshacer_Click);
            // 
            // buttonCajaNegra
            // 
            this.buttonCajaNegra.Location = new System.Drawing.Point(20, 599);
            this.buttonCajaNegra.Name = "buttonCajaNegra";
            this.buttonCajaNegra.Size = new System.Drawing.Size(234, 48);
            this.buttonCajaNegra.TabIndex = 15;
            this.buttonCajaNegra.Text = "Guardar caja negra";
            this.toolTipAyuda.SetToolTip(this.buttonCajaNegra, "Guarda la grabación para verla después en el Menú");
            this.buttonCajaNegra.UseVisualStyleBackColor = true;
            this.buttonCajaNegra.Click += new System.EventHandler(this.buttonCajaNegra_Click);
            // 
            // labelHora
            // 
            this.labelHora.Location = new System.Drawing.Point(750, 505);
            this.labelHora.Name = "labelHora";
            this.labelHora.Size = new System.Drawing.Size(207, 30);
            this.labelHora.TabIndex = 20;
            this.labelHora.Text = "Hora: 08:00";
            // 
            // buttonMapa
            // 
            this.buttonMapa.Location = new System.Drawing.Point(264, 599);
            this.buttonMapa.Name = "buttonMapa";
            this.buttonMapa.Size = new System.Drawing.Size(180, 48);
            this.buttonMapa.TabIndex = 21;
            this.buttonMapa.Text = "Mapa de riesgos";
            this.toolTipAyuda.SetToolTip(this.buttonMapa, "Enseña las zonas donde los aviones han pasado demasiado cerca");
            this.buttonMapa.UseVisualStyleBackColor = true;
            this.buttonMapa.Click += new System.EventHandler(this.buttonMapa_Click);
            // 
            // labelRadio
            // 
            this.labelRadio.AutoSize = true;
            this.labelRadio.Location = new System.Drawing.Point(454, 599);
            this.labelRadio.Name = "labelRadio";
            this.labelRadio.Size = new System.Drawing.Size(91, 16);
            this.labelRadio.TabIndex = 22;
            this.labelRadio.Text = "Radio(20-100)";
            // 
            // textBoxRadio
            // 
            this.textBoxRadio.Location = new System.Drawing.Point(454, 622);
            this.textBoxRadio.Name = "textBoxRadio";
            this.textBoxRadio.Size = new System.Drawing.Size(80, 22);
            this.textBoxRadio.TabIndex = 23;
            this.textBoxRadio.Text = "40";
            // 
            // labelViento
            // 
            this.labelViento.AutoSize = true;
            this.labelViento.Location = new System.Drawing.Point(545, 599);
            this.labelViento.Name = "labelViento";
            this.labelViento.Size = new System.Drawing.Size(110, 16);
            this.labelViento.TabIndex = 24;
            this.labelViento.Text = "Viento x,y (-3 a 3) ";
            // 
            // textBoxVientoX
            // 
            this.textBoxVientoX.Location = new System.Drawing.Point(545, 622);
            this.textBoxVientoX.Name = "textBoxVientoX";
            this.textBoxVientoX.Size = new System.Drawing.Size(60, 22);
            this.textBoxVientoX.TabIndex = 25;
            this.textBoxVientoX.Text = "1";
            // 
            // textBoxVientoY
            // 
            this.textBoxVientoY.Location = new System.Drawing.Point(615, 622);
            this.textBoxVientoY.Name = "textBoxVientoY";
            this.textBoxVientoY.Size = new System.Drawing.Size(60, 22);
            this.textBoxVientoY.TabIndex = 26;
            this.textBoxVientoY.Text = "1";
            // 
            // buttonAnadirTormenta
            // 
            this.buttonAnadirTormenta.Location = new System.Drawing.Point(757, 579);
            this.buttonAnadirTormenta.Name = "buttonAnadirTormenta";
            this.buttonAnadirTormenta.Size = new System.Drawing.Size(200, 48);
            this.buttonAnadirTormenta.TabIndex = 27;
            this.buttonAnadirTormenta.Text = "Añadir tormenta";
            this.toolTipAyuda.SetToolTip(this.buttonAnadirTormenta, "Escribe el radio y el viento, pulsa aquí y haz clic en el panel");
            this.buttonAnadirTormenta.UseVisualStyleBackColor = true;
            this.buttonAnadirTormenta.Click += new System.EventHandler(this.buttonAnadirTormenta_Click);
            // 
            // buttonQuitarTormentas
            // 
            this.buttonQuitarTormentas.Location = new System.Drawing.Point(967, 579);
            this.buttonQuitarTormentas.Name = "buttonQuitarTormentas";
            this.buttonQuitarTormentas.Size = new System.Drawing.Size(200, 48);
            this.buttonQuitarTormentas.TabIndex = 28;
            this.buttonQuitarTormentas.Text = "Quitar tormentas";
            this.toolTipAyuda.SetToolTip(this.buttonQuitarTormentas, "Borra todas las tormentas");
            this.buttonQuitarTormentas.UseVisualStyleBackColor = true;
            this.buttonQuitarTormentas.Click += new System.EventHandler(this.buttonQuitarTormentas_Click);
            // 
            // labelTormenta
            // 
            this.labelTormenta.Location = new System.Drawing.Point(12, 665);
            this.labelTormenta.Name = "labelTormenta";
            this.labelTormenta.Size = new System.Drawing.Size(700, 28);
            this.labelTormenta.TabIndex = 29;
            // 
            // buttonInformeCambios
            // 
            this.buttonInformeCambios.Location = new System.Drawing.Point(757, 633);
            this.buttonInformeCambios.Name = "buttonInformeCambios";
            this.buttonInformeCambios.Size = new System.Drawing.Size(200, 51);
            this.buttonInformeCambios.TabIndex = 30;
            this.buttonInformeCambios.Text = "Informe de cambios";
            this.toolTipAyuda.SetToolTip(this.buttonInformeCambios, "Crea el fichero con los cambios de velocidad para avisar a las compañías");
            this.buttonInformeCambios.UseVisualStyleBackColor = true;
            this.buttonInformeCambios.Click += new System.EventHandler(this.buttonInformeCambios_Click);
            // 
            // buttonRadar
            // 
            this.buttonRadar.Location = new System.Drawing.Point(967, 536);
            this.buttonRadar.Name = "buttonRadar";
            this.buttonRadar.Size = new System.Drawing.Size(200, 38);
            this.buttonRadar.TabIndex = 31;
            this.buttonRadar.Text = "Modo Radar";
            this.toolTipAyuda.SetToolTip(this.buttonRadar, "Cambia entre la vista normal y la pantalla de radar");
            this.buttonRadar.UseVisualStyleBackColor = true;
            this.buttonRadar.Click += new System.EventHandler(this.buttonRadar_Click);
            // 
            // buttonSecuencia
            // 
            this.buttonSecuencia.Location = new System.Drawing.Point(967, 633);
            this.buttonSecuencia.Name = "buttonSecuencia";
            this.buttonSecuencia.Size = new System.Drawing.Size(200, 51);
            this.buttonSecuencia.TabIndex = 32;
            this.buttonSecuencia.Text = "Secuencia de aterrizaje";
            this.toolTipAyuda.SetToolTip(this.buttonSecuencia, "Orden y hora de aterrizaje de los vuelos que van al aeropuerto");
            this.buttonSecuencia.UseVisualStyleBackColor = true;
            this.buttonSecuencia.Click += new System.EventHandler(this.buttonSecuencia_Click);
            // 
            // timerRadar
            // 
            this.timerRadar.Interval = 50;
            this.timerRadar.Tick += new System.EventHandler(this.timerRadar_Tick);
            // 
            // buttonEmergencia
            // 
            this.buttonEmergencia.Location = new System.Drawing.Point(757, 536);
            this.buttonEmergencia.Name = "buttonEmergencia";
            this.buttonEmergencia.Size = new System.Drawing.Size(200, 38);
            this.buttonEmergencia.TabIndex = 33;
            this.buttonEmergencia.Text = "Emergencia";
            this.buttonEmergencia.UseVisualStyleBackColor = true;
            this.buttonEmergencia.Click += new System.EventHandler(this.buttonEmergencia_Click);
            // 
            // Simulation
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1197, 699);
            this.Controls.Add(this.buttonEmergencia);
            this.Controls.Add(this.buttonRadar);
            this.Controls.Add(this.buttonSecuencia);
            this.Controls.Add(this.buttonInformeCambios);
            this.Controls.Add(this.labelTormenta);
            this.Controls.Add(this.buttonQuitarTormentas);
            this.Controls.Add(this.buttonAnadirTormenta);
            this.Controls.Add(this.textBoxVientoY);
            this.Controls.Add(this.textBoxVientoX);
            this.Controls.Add(this.labelViento);
            this.Controls.Add(this.textBoxRadio);
            this.Controls.Add(this.labelRadio);
            this.Controls.Add(this.buttonMapa);
            this.Controls.Add(this.labelHora);
            this.Controls.Add(this.buttonCajaNegra);
            this.Controls.Add(this.buttonDeshacer);
            this.Controls.Add(this.buttonGuardar);
            this.Controls.Add(this.labelDistancia);
            this.Controls.Add(this.buttonVelocidadesOriginales);
            this.Controls.Add(this.dataGridViewVelocidades);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelEstado);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Conflicte);
            this.Controls.Add(this.buttonVerDatos);
            this.Controls.Add(this.buttonDetener);
            this.Controls.Add(this.buttonIniciar);
            this.Controls.Add(this.buttonMover);
            this.Controls.Add(this.panelSimulacion);
            this.Name = "Simulation";
            this.Text = "Simulación";
            this.Load += new System.EventHandler(this.Simulation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelSimulacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVelocidades)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox panelSimulacion;
        private System.Windows.Forms.Label labelHora;
        private System.Windows.Forms.Button buttonMover;
        private System.Windows.Forms.ToolTip toolTipAyuda;
        private System.Windows.Forms.Button buttonIniciar;
        private System.Windows.Forms.Button buttonDetener;
        private System.Windows.Forms.Timer timerSimulacion;
        private System.Windows.Forms.Button buttonVerDatos;
        private System.Windows.Forms.Button Conflicte;
        private Button button1;
        private Label labelEstado;
        private Label label1;
        private DataGridView dataGridViewVelocidades;
        private DataGridViewTextBoxColumn columnaVuelo;
        private DataGridViewTextBoxColumn columnaVelocidad;
        private DataGridViewTextBoxColumn columnaNivel;
        private Button buttonVelocidadesOriginales;
        private Label labelDistancia;
        private Button buttonGuardar;
        private Button buttonDeshacer;
        private Button buttonCajaNegra;
        private Button buttonMapa;
        private Label labelRadio;
        private TextBox textBoxRadio;
        private Label labelViento;
        private TextBox textBoxVientoX;
        private TextBox textBoxVientoY;
        private Button buttonAnadirTormenta;
        private Button buttonQuitarTormentas;
        private Label labelTormenta;
        private Button buttonInformeCambios;
        internal Button buttonRadar;
        private Button buttonSecuencia;
        private Timer timerRadar;
        private Button buttonEmergencia;
    }
}
namespace SimulatorForms
{
    partial class EstadisticasForm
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
            this.dataGridViewEstadisticas = new System.Windows.Forms.DataGridView();
            this.labelGrafico = new System.Windows.Forms.Label();
            this.panelGrafico = new System.Windows.Forms.Panel();
            this.buttonConflictos = new System.Windows.Forms.Button();
            this.buttonCambios = new System.Windows.Forms.Button();
            this.buttonCO2 = new System.Windows.Forms.Button();
            this.buttonBorrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEstadisticas)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewEstadisticas
            // 
            this.dataGridViewEstadisticas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEstadisticas.Location = new System.Drawing.Point(29, 155);
            this.dataGridViewEstadisticas.Name = "dataGridViewEstadisticas";
            this.dataGridViewEstadisticas.RowHeadersWidth = 82;
            this.dataGridViewEstadisticas.RowTemplate.Height = 33;
            this.dataGridViewEstadisticas.Size = new System.Drawing.Size(380, 380);
            this.dataGridViewEstadisticas.TabIndex = 0;
            // 
            // labelGrafico
            // 
            this.labelGrafico.AutoSize = true;
            this.labelGrafico.Location = new System.Drawing.Point(836, 82);
            this.labelGrafico.Name = "labelGrafico";
            this.labelGrafico.Size = new System.Drawing.Size(81, 25);
            this.labelGrafico.TabIndex = 1;
            this.labelGrafico.Text = "Grafico";
            // 
            // panelGrafico
            // 
            this.panelGrafico.Location = new System.Drawing.Point(649, 155);
            this.panelGrafico.Name = "panelGrafico";
            this.panelGrafico.Size = new System.Drawing.Size(460, 340);
            this.panelGrafico.TabIndex = 2;
            this.panelGrafico.Paint += new System.Windows.Forms.PaintEventHandler(this.panelGrafico_Paint);
            // 
            // buttonConflictos
            // 
            this.buttonConflictos.Location = new System.Drawing.Point(125, 643);
            this.buttonConflictos.Name = "buttonConflictos";
            this.buttonConflictos.Size = new System.Drawing.Size(147, 42);
            this.buttonConflictos.TabIndex = 3;
            this.buttonConflictos.Text = "Conflictos";
            this.buttonConflictos.UseVisualStyleBackColor = true;
            this.buttonConflictos.Click += new System.EventHandler(this.buttonConflictos_Click);
            // 
            // buttonCambios
            // 
            this.buttonCambios.Location = new System.Drawing.Point(370, 643);
            this.buttonCambios.Name = "buttonCambios";
            this.buttonCambios.Size = new System.Drawing.Size(130, 42);
            this.buttonCambios.TabIndex = 4;
            this.buttonCambios.Text = "Cambios";
            this.buttonCambios.UseVisualStyleBackColor = true;
            this.buttonCambios.Click += new System.EventHandler(this.buttonCambios_Click);
            // 
            // buttonCO2
            // 
            this.buttonCO2.Location = new System.Drawing.Point(623, 643);
            this.buttonCO2.Name = "buttonCO2";
            this.buttonCO2.Size = new System.Drawing.Size(127, 42);
            this.buttonCO2.TabIndex = 5;
            this.buttonCO2.Text = "CO2";
            this.buttonCO2.UseVisualStyleBackColor = true;
            this.buttonCO2.Click += new System.EventHandler(this.buttonCO2_Click);
            // 
            // buttonBorrar
            // 
            this.buttonBorrar.Location = new System.Drawing.Point(877, 644);
            this.buttonBorrar.Name = "buttonBorrar";
            this.buttonBorrar.Size = new System.Drawing.Size(122, 40);
            this.buttonBorrar.TabIndex = 6;
            this.buttonBorrar.Text = "Borrar";
            this.buttonBorrar.UseVisualStyleBackColor = true;
            this.buttonBorrar.Click += new System.EventHandler(this.buttonBorrar_Click);
            // 
            // EstadisticasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1218, 794);
            this.Controls.Add(this.buttonBorrar);
            this.Controls.Add(this.buttonCO2);
            this.Controls.Add(this.buttonCambios);
            this.Controls.Add(this.buttonConflictos);
            this.Controls.Add(this.panelGrafico);
            this.Controls.Add(this.labelGrafico);
            this.Controls.Add(this.dataGridViewEstadisticas);
            this.Name = "EstadisticasForm";
            this.Text = "EstadisticasForm";
            this.Load += new System.EventHandler(this.EstadisticasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEstadisticas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewEstadisticas;
        private System.Windows.Forms.Label labelGrafico;
        private System.Windows.Forms.Panel panelGrafico;
        private System.Windows.Forms.Button buttonConflictos;
        private System.Windows.Forms.Button buttonCambios;
        private System.Windows.Forms.Button buttonCO2;
        private System.Windows.Forms.Button buttonBorrar;
    }
}
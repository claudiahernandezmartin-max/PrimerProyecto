namespace SimulatorForms
{
    partial class ReproductorForm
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
            this.panelReproductor = new System.Windows.Forms.PictureBox();
            this.labelCiclo = new System.Windows.Forms.Label();
            this.labelConflicto = new System.Windows.Forms.Label();
            this.buttonInicio = new System.Windows.Forms.Button();
            this.buttonAtras = new System.Windows.Forms.Button();
            this.buttonPlay = new System.Windows.Forms.Button();
            this.buttonAdelante = new System.Windows.Forms.Button();
            this.timerReproductor = new System.Windows.Forms.Timer(this.components);
            this.buttonVelocidad = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panelReproductor
            // 
            this.panelReproductor.Location = new System.Drawing.Point(20, 12);
            this.panelReproductor.Name = "panelReproductor";
            this.panelReproductor.Size = new System.Drawing.Size(688, 567);
            this.panelReproductor.TabIndex = 0;
            this.panelReproductor.Paint += new System.Windows.Forms.PaintEventHandler(this.panelReproductor_Paint);
            // 
            // labelCiclo
            // 
            this.labelCiclo.AutoSize = true;
            this.labelCiclo.Location = new System.Drawing.Point(730, 20);
            this.labelCiclo.Name = "labelCiclo";
            this.labelCiclo.Size = new System.Drawing.Size(44, 16);
            this.labelCiclo.TabIndex = 1;
            this.labelCiclo.Text = "label1";
            // 
            // labelConflicto
            // 
            this.labelConflicto.AutoSize = true;
            this.labelConflicto.Location = new System.Drawing.Point(730, 56);
            this.labelConflicto.Name = "labelConflicto";
            this.labelConflicto.Size = new System.Drawing.Size(44, 16);
            this.labelConflicto.TabIndex = 2;
            this.labelConflicto.Text = "label1";
            // 
            // buttonInicio
            // 
            this.buttonInicio.Location = new System.Drawing.Point(730, 110);
            this.buttonInicio.Name = "buttonInicio";
            this.buttonInicio.Size = new System.Drawing.Size(135, 48);
            this.buttonInicio.TabIndex = 3;
            this.buttonInicio.Text = "button1";
            this.buttonInicio.UseVisualStyleBackColor = true;
            this.buttonInicio.Click += new System.EventHandler(this.buttonInicio_Click);
            // 
            // buttonAtras
            // 
            this.buttonAtras.Location = new System.Drawing.Point(875, 110);
            this.buttonAtras.Name = "buttonAtras";
            this.buttonAtras.Size = new System.Drawing.Size(135, 48);
            this.buttonAtras.TabIndex = 0;
            this.buttonAtras.Text = "button1";
            this.buttonAtras.UseVisualStyleBackColor = true;
            this.buttonAtras.Click += new System.EventHandler(this.buttonAtras_Click);
            // 
            // buttonPlay
            // 
            this.buttonPlay.Location = new System.Drawing.Point(730, 168);
            this.buttonPlay.Name = "buttonPlay";
            this.buttonPlay.Size = new System.Drawing.Size(135, 48);
            this.buttonPlay.TabIndex = 1;
            this.buttonPlay.Text = "button1";
            this.buttonPlay.UseVisualStyleBackColor = true;
            this.buttonPlay.Click += new System.EventHandler(this.buttonPlay_Click);
            // 
            // buttonAdelante
            // 
            this.buttonAdelante.Location = new System.Drawing.Point(875, 168);
            this.buttonAdelante.Name = "buttonAdelante";
            this.buttonAdelante.Size = new System.Drawing.Size(135, 48);
            this.buttonAdelante.TabIndex = 2;
            this.buttonAdelante.Text = "button1";
            this.buttonAdelante.UseVisualStyleBackColor = true;
            this.buttonAdelante.Click += new System.EventHandler(this.buttonAdelante_Click);
            // 
            // timerReproductor
            // 
            this.timerReproductor.Tick += new System.EventHandler(this.timerReproductor_Tick);
            // 
            // buttonVelocidad
            // 
            this.buttonVelocidad.Location = new System.Drawing.Point(730, 226);
            this.buttonVelocidad.Name = "buttonVelocidad";
            this.buttonVelocidad.Size = new System.Drawing.Size(280, 48);
            this.buttonVelocidad.TabIndex = 4;
            this.buttonVelocidad.Text = "button1";
            this.buttonVelocidad.UseVisualStyleBackColor = true;
            this.buttonVelocidad.Click += new System.EventHandler(this.buttonVelocidad_Click);
            // 
            // ReproductorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 591);
            this.Controls.Add(this.buttonAdelante);
            this.Controls.Add(this.buttonVelocidad);
            this.Controls.Add(this.buttonPlay);
            this.Controls.Add(this.buttonInicio);
            this.Controls.Add(this.buttonAtras);
            this.Controls.Add(this.labelConflicto);
            this.Controls.Add(this.labelCiclo);
            this.Controls.Add(this.panelReproductor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "ReproductorForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox panelReproductor;
        private System.Windows.Forms.Label labelCiclo;
        private System.Windows.Forms.Label labelConflicto;
        private System.Windows.Forms.Button buttonAdelante;
        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Button buttonAtras;
        private System.Windows.Forms.Button buttonInicio;
        private System.Windows.Forms.Timer timerReproductor;
        private System.Windows.Forms.Button buttonVelocidad;
    }
}
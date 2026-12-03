namespace SimulatorForms
{
    partial class DistanceForm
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
            this.dataGridViewDistancias = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDistancias)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewDistancias
            // 
            this.dataGridViewDistancias.AllowUserToAddRows = false;
            this.dataGridViewDistancias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDistancias.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewDistancias.Name = "dataGridViewDistancias";
            this.dataGridViewDistancias.ReadOnly = true;
            this.dataGridViewDistancias.RowHeadersWidth = 51;
            this.dataGridViewDistancias.RowTemplate.Height = 24;
            this.dataGridViewDistancias.Size = new System.Drawing.Size(360, 250);
            this.dataGridViewDistancias.TabIndex = 0;
            // 
            // DistanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(402, 263);
            this.Controls.Add(this.dataGridViewDistancias);
            this.Name = "DistanceForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDistancias)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewDistancias;
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    // Reproductor de la caja negra: enseña la simulación grabada ciclo a ciclo, con la estela de cada avión
    public partial class ReproductorForm : Form
    {
        Grabacion grabacion;        // la caja negra que se está viendo
        int fotoActual = 0;         // foto (ciclo) que se enseña ahora
        int velocidad = 1;          // 1, 2 o 4: cuántas veces más rápido va
        int milisegundosBase = 300; // lo que tarda cada foto a velocidad 1
        Estilo estilo = new Estilo();

        // Recibe la grabación ya cargada, que tiene al menos una foto
        public ReproductorForm(Grabacion grabacion)
        {
            InitializeComponent();
            this.grabacion = grabacion;
            AplicarEstilo();
            ActualizarPantalla();
        }

        // Aspecto de la ventana: cabecera, botones con icono y etiquetas con los colores del programa
        private void AplicarEstilo()
        {
            estilo.PonerDialogo(this, "Caja negra");
            this.ClientSize = new Size(1040, 599);
            panelReproductor.BackColor = Color.White;

            buttonInicio.Text = "Inicio";
            buttonAtras.Text = "Atrás";
            buttonPlay.Text = "Reproducir";
            buttonAdelante.Text = "Adelante";
            buttonVelocidad.Text = "Velocidad ×1";
            estilo.PonerBotonConIcono(buttonInicio, "restart", false);
            estilo.PonerBotonConIcono(buttonAtras, "atras", false);
            estilo.PonerBotonConIcono(buttonPlay, "play", true);
            estilo.PonerBotonConIcono(buttonAdelante, "mover", false);
            estilo.PonerBotonSecundario(buttonVelocidad);

            estilo.PonerEtiqueta(labelCiclo);
            labelCiclo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            estilo.PonerEtiqueta(labelConflicto);
            labelConflicto.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            labelConflicto.ForeColor = Color.Red;
            labelConflicto.Visible = false;

            estilo.PonerCabecera(this, "Caja negra", "Repite la simulación grabada", true);
        }

        // Pone al día lo que se ve: el texto del ciclo, el aviso de conflicto, los botones y el dibujo
        private void ActualizarPantalla()
        {
            int ultima = grabacion.GetNumFotos() - 1;
            labelCiclo.Text = "Ciclo " + fotoActual + " de " + ultima;
            labelConflicto.Visible = grabacion.HabiaConflicto(fotoActual);

            // No se puede ir más atrás de la primera foto ni más adelante de la última
            buttonInicio.Enabled = fotoActual > 0;
            buttonAtras.Enabled = fotoActual > 0;
            buttonAdelante.Enabled = fotoActual < ultima;

            panelReproductor.Invalidate();
        }

        // Dibuja la foto actual: la estela de cada avión hasta ahora, el avión con su identificador y el borde rojo si había conflicto
        private void panelReproductor_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            estilo.DibujarCuadricula(g, panelReproductor.Width, panelReproductor.Height, 50);

            // Borde del panel: rojo y más grueso si en esta foto había conflicto
            Pen borde = new Pen(Color.LightSteelBlue, 1);
            if (grabacion.HabiaConflicto(fotoActual) == true)
            {
                borde = new Pen(Color.Red, 4);
            }
            g.DrawRectangle(borde, 2, 2, panelReproductor.Width - 5, panelReproductor.Height - 5);

            int v = 0;
            while (v < grabacion.GetNumVuelos())
            {
                Color color = estilo.GetColorAvion(v);

                // Estela: una línea entre cada par de fotos seguidas, hasta la foto actual
                Pen lapiz = new Pen(color, 2);
                int f = 1;
                while (f <= fotoActual)
                {
                    Position a = grabacion.GetPosicion(f - 1, v);
                    Position b = grabacion.GetPosicion(f, v);
                    if (a != null && b != null)
                    {
                        g.DrawLine(lapiz, (float)a.GetX(), (float)a.GetY(), (float)b.GetX(), (float)b.GetY());
                    }
                    f++;
                }

                // El avión en su posición de la foto actual, con su identificador y su nivel de vuelo
                Position actual = grabacion.GetPosicion(fotoActual, v);
                if (actual != null)
                {
                    float x = (float)actual.GetX();
                    float y = (float)actual.GetY();
                    estilo.DibujarAvion(g, x, y, 0.12f, Angulo(v), color);
                    string texto = grabacion.GetId(v) + "\nFL" + grabacion.GetNivel(fotoActual, v);
                    g.DrawString(texto, estilo.GetFuenteNormal(), new SolidBrush(color), x + 12, y + 8);
                }
                v++;
            }
        }

        // Devuelve el ángulo en grados hacia donde va el vuelo v, mirando su último movimiento
        // (si todavía no se ha movido, mira su primer movimiento más adelante)
        private float Angulo(int v)
        {
            float angulo = 0;
            bool encontrado = false;

            // Primero hacia atrás desde la foto actual
            int f = fotoActual;
            while (f >= 1 && encontrado == false)
            {
                Position a = grabacion.GetPosicion(f - 1, v);
                Position b = grabacion.GetPosicion(f, v);
                if (a != null && b != null && (a.GetX() != b.GetX() || a.GetY() != b.GetY()))
                {
                    angulo = (float)(Math.Atan2(b.GetY() - a.GetY(), b.GetX() - a.GetX()) * 180 / Math.PI);
                    encontrado = true;
                }
                f--;
            }

            // Si no se había movido, hacia delante
            f = fotoActual + 1;
            while (f < grabacion.GetNumFotos() && encontrado == false)
            {
                Position a = grabacion.GetPosicion(f - 1, v);
                Position b = grabacion.GetPosicion(f, v);
                if (a != null && b != null && (a.GetX() != b.GetX() || a.GetY() != b.GetY()))
                {
                    angulo = (float)(Math.Atan2(b.GetY() - a.GetY(), b.GetX() - a.GetX()) * 180 / Math.PI);
                    encontrado = true;
                }
                f++;
            }
            return angulo;
        }

        // Para la reproducción automática y vuelve a poner el botón en Reproducir
        private void Pausar()
        {
            timerReproductor.Stop();
            buttonPlay.Text = "Reproducir";
            estilo.PonerBotonConIcono(buttonPlay, "play", true);
        }

        // Empieza la reproducción automática (si estaba en la última foto, vuelve a empezar desde el principio)
        private void Reproducir()
        {
            if (fotoActual >= grabacion.GetNumFotos() - 1)
            {
                fotoActual = 0;
            }
            timerReproductor.Interval = milisegundosBase / velocidad;
            timerReproductor.Start();
            buttonPlay.Text = "Pausa";
            estilo.PonerBotonConIcono(buttonPlay, "stop", true);
            ActualizarPantalla();
        }

        // Botón Inicio: va a la primera foto
        private void buttonInicio_Click(object sender, EventArgs e)
        {
            Pausar();
            fotoActual = 0;
            ActualizarPantalla();
        }

        // Botón Atrás: va a la foto anterior (si no es ya la primera)
        private void buttonAtras_Click(object sender, EventArgs e)
        {
            Pausar();
            if (fotoActual > 0)
            {
                fotoActual--;
            }
            ActualizarPantalla();
        }

        // Botón Reproducir o Pausa: según esté parado o reproduciendo
        private void buttonPlay_Click(object sender, EventArgs e)
        {
            if (timerReproductor.Enabled == true)
            {
                Pausar();
            }
            else
            {
                Reproducir();
            }
        }

        // Botón Adelante: va a la foto siguiente (si no es ya la última)
        private void buttonAdelante_Click(object sender, EventArgs e)
        {
            Pausar();
            if (fotoActual < grabacion.GetNumFotos() - 1)
            {
                fotoActual++;
            }
            ActualizarPantalla();
        }

        // Botón Velocidad: pasa de x1 a x2, de x2 a x4 y de x4 otra vez a x1
        private void buttonVelocidad_Click(object sender, EventArgs e)
        {
            if (velocidad == 1)
            {
                velocidad = 2;
            }
            else if (velocidad == 2)
            {
                velocidad = 4;
            }
            else
            {
                velocidad = 1;
            }
            buttonVelocidad.Text = "Velocidad ×" + velocidad;
            timerReproductor.Interval = milisegundosBase / velocidad;
        }

        // Cada tic del reloj pasa a la foto siguiente y, al llegar a la última, se para
        private void timerReproductor_Tick(object sender, EventArgs e)
        {
            if (fotoActual < grabacion.GetNumFotos() - 1)
            {
                fotoActual++;
                ActualizarPantalla();
            }
            if (fotoActual >= grabacion.GetNumFotos() - 1)
            {
                Pausar();
            }
        }
    }
}
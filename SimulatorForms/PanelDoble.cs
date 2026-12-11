using System.Windows.Forms;

namespace SimulatorForms
{
    // Panel que dibuja primero en memoria y luego pone el dibujo entero de golpe (doble búfer).
    // Así no parpadea cuando se repinta muchas veces seguidas (modo radar, simulación en marcha...)
    public class PanelDoble : Panel
    {
        public PanelDoble()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }
    }
}

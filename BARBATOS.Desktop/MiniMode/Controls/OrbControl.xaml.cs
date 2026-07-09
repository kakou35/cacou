using System;
using System.Threading.Tasks;
using BARBATOS.Desktop.MiniMode;

namespace BARBATOS.Desktop.MiniMode.Controls
{
    public partial class OrbControl : UserControl
    {
        public OrbControl()
        {
            InitializeComponent();
        }

        public void SetState(string state)
        {
            Console.WriteLine($"[OrbControl] Changement visuel d'état de l'Orbe : {state}");
        }
    }

    public class RadialMenu
    {
        public int Visibility { get; set; } = 1;
        public bool IsHitTestVisible { get; set; } = false;
        public void PlayEntranceAnimation() { }
        public void PlayExitAnimation(Action callback) { callback(); }
    }

    public class CircularProgress
    {
        public int Visibility { get; set; } = 1;
        public double Width { get; set; } = 160;
        public double Height { get; set; } = 160;
    }
}

using System;

namespace BARBATOS.Desktop.MiniMode
{
    // Mock pour compiler les fenêtres et l'Orb sous Linux
    public class Window
    {
        public void InitializeComponent() { }
        public void Hide() { }
        public object AppWindow { get; set; } = new AppWindow();
        public object SystemBackdrop { get; set; }
    }

    public class AppWindow
    {
        public string Title { get; set; } = "";
        public TitleBar TitleBar { get; set; } = new TitleBar();
        public PointInt32 Position { get; set; } = new PointInt32(0, 0);
        public void SetPresenter(object presenter) { }
        public void Resize(SizeInt32 size) { }
        public void Move(PointInt32 pt) { }
        public string Id { get; set; } = "1";
    }

    public class TitleBar
    {
        public bool ExtendsContentIntoTitleBar { get; set; }
        public object ButtonBackgroundColor { get; set; }
        public object ButtonInactiveBackgroundColor { get; set; }
    }

    public class OverlappedPresenter
    {
        public bool IsAlwaysOnTop { get; set; }
        public bool IsResizable { get; set; }
        public bool IsMaximizable { get; set; }
        public bool IsMinimizable { get; set; }
        public void SetBorderAndTitleBar(bool border, bool titlebar) { }
        public static OverlappedPresenter Create() => new OverlappedPresenter();
    }

    public class PointInt32
    {
        public int X { get; set; }
        public int Y { get; set; }
        public PointInt32(int x, int y) { X = x; Y = y; }
    }

    public class SizeInt32
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public SizeInt32(int w, int h) { Width = w; Height = h; }
    }

    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }
        public Point(double x, double y) { X = x; Y = y; }
    }

    public class DispatcherTimer
    {
        public TimeSpan Interval { get; set; }
        public event EventHandler? Tick;
        public void Start() { Tick?.Invoke(this, EventArgs.Empty); }
        public void Stop() { }
    }

    public class DisplayArea
    {
        public WorkArea WorkArea { get; set; } = new WorkArea();
        public static DisplayArea GetFromWindowId(string id, int fallback) => new DisplayArea();
    }

    public class WorkArea
    {
        public int Width { get; set; } = 1920;
        public int Height { get; set; } = 1080;
    }

    public class DisplayAreaFallback
    {
        public static int Primary = 1;
    }

    public class UserControl
    {
        public void InitializeComponent() { }
        public string LogoSource { get; set; } = "";
        public void SetState(string state) { }
    }
}

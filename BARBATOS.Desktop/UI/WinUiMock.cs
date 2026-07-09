namespace BARBATOS.Desktop.UI
{
    // Mock pour compiler sous Linux / Plateforme générique .NET 8 sans Windows SDK / WinUI 3
    public class Page
    {
        public void InitializeComponent() { }
        public object InputChat { get; set; } = new TextBox();
        public object TxtChatLogs { get; set; } = new TextBlock();
        public object TxtPrinterEnder { get; set; } = new TextBlock();
        public object TxtPrinterFlsun { get; set; } = new TextBlock();
        public object ProgressEnder { get; set; } = new ProgressBar();
    }

    public class TextBox { public string Text { get; set; } = ""; public string PlaceholderText { get; set; } = ""; }
    public class TextBlock { public string Text { get; set; } = ""; }
    public class ProgressBar { public double Value { get; set; } = 0; }
    public class RoutedEventArgs { }
    public class KeyRoutedEventArgs { public int Key { get; set; } }
}

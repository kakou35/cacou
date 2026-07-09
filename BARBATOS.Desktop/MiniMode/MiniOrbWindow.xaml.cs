using System;
using BARBATOS.Desktop.MiniMode.Controls;

namespace BARBATOS.Desktop.MiniMode;

public sealed partial class MiniOrbWindow : Window
{
    private AppWindow _appWindow;
    private OverlappedPresenter _presenter;
    private bool _isDragging = false;
    private Point _dragStart;
    private Point _windowStart;
    private DispatcherTimer _hoverTimer;

    // Définir des contrôles mocks requis par le XAML
    public OrbControl Orb { get; set; } = new OrbControl();
    public RadialMenu RadialMenu { get; set; } = new RadialMenu();
    public CircularProgress PrintProgress { get; set; } = new CircularProgress();
    public UI.TextBlock StateLabel { get; set; } = new UI.TextBlock();

    public MiniOrbWindow()
    {
        SetupWindow();
        SetupHoverTimer();
        SubscribeToCoreEvents();
    }

    private void SetupWindow()
    {
        _appWindow = (AppWindow)this.AppWindow;
        _appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
        _appWindow.TitleBar.ButtonBackgroundColor = "Transparent";
        _appWindow.TitleBar.ButtonInactiveBackgroundColor = "Transparent";

        _presenter = OverlappedPresenter.Create();
        _presenter.IsAlwaysOnTop = true;
        _presenter.IsResizable = false;
        _presenter.IsMaximizable = false;
        _presenter.IsMinimizable = false;
        _presenter.SetBorderAndTitleBar(false, false);
        _appWindow.SetPresenter(_presenter);

        _appWindow.Resize(new SizeInt32(320, 320));
        _appWindow.Move(new PointInt32(1920 - 340, 1080 - 340));

        this.SystemBackdrop = null;
    }

    private void SetupHoverTimer()
    {
        _hoverTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        _hoverTimer.Tick += (s, e) => { ShowRadialMenu(); _hoverTimer.Stop(); };
    }

    // Interactions simulées
    public void Orb_PointerPressed(object sender, object e) { _isDragging = true; _dragStart = new Point(0, 0); _windowStart = new Point(_appWindow.Position.X, _appWindow.Position.Y); }
    public void Orb_PointerMoved(object sender, object e) { if(_isDragging){ _appWindow.Move(new PointInt32((int)(_windowStart.X + 10), (int)(_windowStart.Y + 10))); }}
    public void Orb_PointerReleased(object sender, object e) { _isDragging = false; SavePosition(); }
    public void Orb_Tapped(object sender, object e) { App.VoiceManager?.ToggleListening(); }
    public void Orb_DoubleTapped(object sender, object e) { RestoreMainWindow(); }
    public void Orb_PointerEntered(object sender, object e) { _hoverTimer.Start(); }
    public void Orb_PointerExited(object sender, object e) { _hoverTimer.Stop(); HideRadialMenu(); }

    private void ShowRadialMenu() { RadialMenu.Visibility = 1; RadialMenu.IsHitTestVisible = true; RadialMenu.PlayEntranceAnimation(); }
    private void HideRadialMenu() { RadialMenu.PlayExitAnimation(() => { RadialMenu.Visibility = 0; RadialMenu.IsHitTestVisible = false; }); }

    private void RestoreMainWindow() { this.Hide(); }
    private void SavePosition() { Console.WriteLine($"[MiniOrbWindow] Position sauvegardée: {_appWindow.Position.X}, {_appWindow.Position.Y}"); }

    private void SubscribeToCoreEvents()
    {
        App.EventBus?.Subscribe("VoiceStateChanged", OnVoiceStateChanged);
        App.EventBus?.Subscribe("PrintProgress", OnPrintProgress);
        App.EventBus?.Subscribe("SystemError", OnSystemError);
    }

    private void OnVoiceStateChanged(object data)
    {
        var state = data.ToString();
        Orb.SetState(state ?? "Idle");
        StateLabel.Text = state switch { "Listening" => "ÉCOUTE...", "Speaking" => "BARBATOS", "Thinking" => "Analyse...", _ => "" };
    }

    private void OnPrintProgress(object data) { }
    private void OnSystemError(object data) { Orb.SetState("Error"); }
}

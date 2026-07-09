using System;
#if WINDOWS
using Microsoft.UI.Xaml;
#endif

namespace BARBATOS.Desktop
{
    /// <summary>
    /// Vrai point d'entrée d'application WinUI 3 d'arrière-plan sous Windows.
    /// </summary>
    public partial class App_Real
    {
#if WINDOWS
        protected void OnLaunched(LaunchActivatedEventArgs args)
        {
            var m_window = new Microsoft.UI.Xaml.Window();
            m_window.Title = "BARBATOS HUD";
            m_window.Activate();
        }
#endif
    }
}

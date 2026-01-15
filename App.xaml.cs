using FlipTap.Services;

namespace FlipTap
{
    public partial class App : Application
    {
        public App(ISettingsService settingsService)
        {
            InitializeComponent();

            // Aplica o tema salvo nas preferências
            settingsService.ApplyTheme();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
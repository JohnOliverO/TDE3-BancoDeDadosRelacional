using Microsoft.Extensions.DependencyInjection;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
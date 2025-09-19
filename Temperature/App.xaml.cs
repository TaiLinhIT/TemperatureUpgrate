using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Temperature.Services.Interface;
using Temperature.Services.Services;
using Temperature.View;

namespace Temperature
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost _host;
        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Register your services here
                    // dang ky view model
                    services.AddSingleton<ViewModel.MainVM>();
                    // dang ky view
                    services.AddSingleton<MainView>();
                    // dang ky services
                    services.AddSingleton<ISerialPortService, SerialPortService>();
                    services.AddSingleton<ICRCService, CRCService>();
                })
                .Build();
        }
        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();
            var mainView = _host.Services.GetRequiredService<MainView>();
            var mainVM = _host.Services.GetRequiredService<ViewModel.MainVM>();
            mainView.DataContext = mainVM;
            mainView.Show();

            base.OnStartup(e);


        }
        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }

}

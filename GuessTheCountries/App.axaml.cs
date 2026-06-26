using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GuessTheCountries.Services;
using GuessTheCountries.ViewModels;
using GuessTheCountries.Views;

namespace GuessTheCountries;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var navigation = new NavigationService();
            var countriesService = new CountriesService();
            var storage = new JsonResultStorage();

            var mainVm = new MainViewModel(navigation, countriesService, storage);
            mainVm.Initialize();

            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}

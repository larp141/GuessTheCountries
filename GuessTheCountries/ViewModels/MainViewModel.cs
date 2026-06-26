using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuessTheCountries.Services;
using System.Threading.Tasks;

namespace GuessTheCountries.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly NavigationService _navigation;
    private readonly CountriesService _countriesService;
    private readonly IResultStorage _storage;

    private ResultsViewModel? _resultsViewModel;
    private GameViewModel? _gameViewModel;

    [ObservableProperty]
    private object? _currentView;

    [ObservableProperty]
    private bool _isOnGameScreen;

    [ObservableProperty]
    private bool _isOnResultsScreen;

    public MainViewModel(
        NavigationService navigation,
        CountriesService countriesService,
        IResultStorage storage)
    {
        _navigation = navigation;
        _countriesService = countriesService;
        _storage = storage;

        _navigation.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(NavigationService.CurrentView))
            {
                CurrentView = _navigation.CurrentView;
                IsOnGameScreen = CurrentView is GameViewModel;
                IsOnResultsScreen = CurrentView is ResultsViewModel;
            }
        };
    }

    public void Initialize()
    {
        _resultsViewModel = new ResultsViewModel(_storage, _navigation);
        _resultsViewModel.LoadResults();

        StartNewGame();
    }

    [RelayCommand]
    private void NavigateToGame()
    {
        StartNewGame();
    }

    [RelayCommand]
    private void NavigateToResults()
    {
        if (_resultsViewModel == null) return;
        _resultsViewModel.LoadResults();
        _navigation.NavigateTo(_resultsViewModel);
    }

    private void StartNewGame()
    {
        _gameViewModel?.Dispose();
        _gameViewModel = new GameViewModel(_countriesService, _storage, _navigation, _resultsViewModel!);
        _navigation.NavigateTo(_gameViewModel);
    }
}

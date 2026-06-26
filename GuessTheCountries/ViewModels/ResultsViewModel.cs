using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuessTheCountries.Models;
using GuessTheCountries.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace GuessTheCountries.ViewModels;

public partial class ResultsViewModel : ObservableObject
{
    private readonly IResultStorage _storage;
    private readonly NavigationService _navigation;

    [ObservableProperty]
    private GameResult? _selectedResult;

    [ObservableProperty]
    private DetailViewModel? _detailViewModel;

    [ObservableProperty]
    private bool _showDetail;

    public ObservableCollection<GameResult> Results { get; } = [];

    public ResultsViewModel(IResultStorage storage, NavigationService navigation)
    {
        _storage = storage;
        _navigation = navigation;
    }

    public void LoadResults()
    {
        var results = _storage.Load();
        Results.Clear();
        foreach (var r in results.OrderByDescending(r => r.CompletedAt))
            Results.Add(r);
    }

    [RelayCommand]
    private void OpenDetail(GameResult? result)
    {
        if (result == null) return;
        DetailViewModel = new DetailViewModel(result, this);
        ShowDetail = true;
    }

    [RelayCommand]
    public void BackToList()
    {
        ShowDetail = false;
        DetailViewModel = null;
        SelectedResult = null;
    }

    [RelayCommand]
    private void NavigateToGame()
    {
        _navigation.NavigateTo(_navigation.CurrentView!);
    }

    partial void OnSelectedResultChanged(GameResult? value)
    {
        if (value != null)
            OpenDetail(value);
    }
}

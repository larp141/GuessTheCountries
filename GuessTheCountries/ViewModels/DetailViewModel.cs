using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuessTheCountries.Models;
using System.Collections.ObjectModel;

namespace GuessTheCountries.ViewModels;

public partial class DetailViewModel : ObservableObject
{
    private readonly ResultsViewModel _resultsViewModel;

    public GameResult Result { get; }

    public string ScoreDisplay => $"{Result.GuessedCount} / {Result.TotalCount}";
    public string PercentDisplay => $"{Result.SuccessPercent}%";
    public string TimeDisplay => $"{(int)Result.TimeSpent.TotalMinutes:D2}:{Result.TimeSpent.Seconds:D2}";

    public ObservableCollection<string> GuessedCountries { get; }
    public ObservableCollection<string> MissedCountries { get; }

    public DetailViewModel(GameResult result, ResultsViewModel resultsViewModel)
    {
        Result = result;
        _resultsViewModel = resultsViewModel;
        GuessedCountries = new ObservableCollection<string>(result.GuessedCountries);
        MissedCountries = new ObservableCollection<string>(result.MissedCountries);
    }

    [RelayCommand]
    private void BackToResults()
    {
        _resultsViewModel.BackToList();
    }
}

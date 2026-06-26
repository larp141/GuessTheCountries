using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuessTheCountries.Models;
using GuessTheCountries.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Timers;

namespace GuessTheCountries.ViewModels;

public partial class GameViewModel : ObservableObject
{
    private readonly CountriesService _countriesService;
    private readonly IResultStorage _storage;
    private readonly NavigationService _navigation;
    private readonly ResultsViewModel _resultsViewModel;

    private Timer? _timer;
    private DateTime _startTime;
    private TimeSpan _elapsedBeforePause = TimeSpan.Zero;
    private bool _isPaused;

    private static readonly TimeSpan GameDuration = TimeSpan.FromMinutes(10);

    [ObservableProperty]
    private string _inputText = string.Empty;

    [ObservableProperty]
    private string _timerDisplay = "10:00";

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private bool _isFinished;

    [ObservableProperty]
    private string _pauseButtonText = "Пауза";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<string> GuessedCountries { get; } = [];

    public int GuessedCount => GuessedCountries.Count;
    public int TotalCount => _countriesService.TotalCount;
    public string CounterDisplay => $"{GuessedCount} / {TotalCount}";

    public GameViewModel(
        CountriesService countriesService,
        IResultStorage storage,
        NavigationService navigation,
        ResultsViewModel resultsViewModel)
    {
        _countriesService = countriesService;
        _storage = storage;
        _navigation = navigation;
        _resultsViewModel = resultsViewModel;
        StartGame();
        TogglePause();
    }

    private void StartGame()
    {
        GuessedCountries.Clear();
        IsRunning = true;
        IsFinished = false;
        InputText = string.Empty;
        StatusMessage = string.Empty;
        _elapsedBeforePause = TimeSpan.Zero;
        _isPaused = false;
        PauseButtonText = "Пауза";
        _startTime = DateTime.Now;

        _timer?.Dispose();
        _timer = new Timer(200);
        _timer.Elapsed += OnTimerTick;
        _timer.Start();

        UpdateTimer();
        OnPropertyChanged(nameof(CounterDisplay));
        OnPropertyChanged(nameof(GuessedCount));
    }

    private void OnTimerTick(object? sender, ElapsedEventArgs e)
    {
        if (_isPaused) return;

        var elapsed = _elapsedBeforePause + (DateTime.Now - _startTime);
        var remaining = GameDuration - elapsed;

        if (remaining <= TimeSpan.Zero)
        {
            _timer?.Stop();
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                TimerDisplay = "00:00";
                FinishGame();
            });
        }
        else
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                TimerDisplay = $"{(int)remaining.TotalMinutes:D2}:{remaining.Seconds:D2}";
            });
        }
    }

    private void UpdateTimer()
    {
        var elapsed = _elapsedBeforePause;
        var remaining = GameDuration - elapsed;
        TimerDisplay = $"{(int)remaining.TotalMinutes:D2}:{remaining.Seconds:D2}";
    }

    [RelayCommand]
    private void SubmitCountry()
    {
        if (!IsRunning || IsFinished || _isPaused) return;
        if (string.IsNullOrWhiteSpace(InputText)) return;

        var input = InputText.Trim();
        InputText = string.Empty;

        if (_countriesService.TryMatch(input, out var canonical) && canonical != null)
        {
            if (!GuessedCountries.Contains(canonical))
            {
                GuessedCountries.Add(canonical);
                OnPropertyChanged(nameof(GuessedCount));
                OnPropertyChanged(nameof(CounterDisplay));
                StatusMessage = $"✓ {canonical}";

                if (GuessedCount == TotalCount)
                    FinishGame();
            }
            else
            {
                StatusMessage = $"Уже угадано: {canonical}";
            }
        }
        else
        {
            StatusMessage = $"Не найдено: {input}";
        }
    }

    [RelayCommand]
    private void TogglePause()
    {
        if (!IsRunning || IsFinished) return;

        if (_isPaused)
        {
            _startTime = DateTime.Now;
            _isPaused = false;
            PauseButtonText = "Пауза";
        }
        else
        {
            _elapsedBeforePause += DateTime.Now - _startTime;
            _isPaused = true;
            PauseButtonText = "Продолжить";
        }
    }

    [RelayCommand]
    private void SubmitEarly()
    {
        if (!IsRunning || IsFinished) return;
        _timer?.Stop();
        FinishGame();
    }

    private void FinishGame()
    {
        if (IsFinished) return;

        IsRunning = false;
        IsFinished = true;
        _timer?.Stop();

        var elapsed = _isPaused
            ? _elapsedBeforePause
            : _elapsedBeforePause + (DateTime.Now - _startTime);
        if (elapsed > GameDuration) elapsed = GameDuration;

        var guessed = GuessedCountries.ToList();
        var missed = _countriesService.AllCountries
            .Where(c => !guessed.Contains(c))
            .ToList();

        var result = new GameResult
        {
            CompletedAt = DateTime.Now,
            GuessedCount = guessed.Count,
            TotalCount = TotalCount,
            GuessedCountries = guessed,
            MissedCountries = missed,
            TimeSpent = elapsed
        };

        SaveAndNavigate(result);
    }

    private void SaveAndNavigate(GameResult result)
    {
        var results = _storage.Load();
        results.Add(result);
        _storage.Save(results);

        _resultsViewModel.LoadResults();
        _navigation.NavigateTo(_resultsViewModel);
    }

    [RelayCommand]
    private void NavigateToResults()
    {
        _navigation.NavigateTo(_resultsViewModel);
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}

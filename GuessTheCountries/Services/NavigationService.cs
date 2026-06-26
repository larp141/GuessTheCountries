using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace GuessTheCountries.Services;

public class NavigationService : ObservableObject
{
    private object? _currentView;

    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public void NavigateTo(object viewModel)
    {
        CurrentView = viewModel;
    }
}

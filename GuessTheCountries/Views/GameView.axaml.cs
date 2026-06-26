using Avalonia.Controls;
using Avalonia.Input;
using GuessTheCountries.ViewModels;

namespace GuessTheCountries.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();

        var input = this.FindControl<TextBox>("CountryInput");
        if (input != null)
        {
            input.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter && DataContext is GameViewModel vm)
                {
                    vm.SubmitCountryCommand.Execute(null);
                    input.Focus();
                }
            };

            // Auto-focus input when view loads
            this.AttachedToVisualTree += (s, e) => input.Focus();
        }
    }
}

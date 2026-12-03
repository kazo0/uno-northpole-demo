using NorthPole.Models;
using Uno.Extensions.Validation;

namespace NorthPole.Views;

public sealed partial class LetterPage : Page
{
    public LetterPage()
    {
        this.InitializeComponent();
        NavigationCacheMode = NavigationCacheMode.Required;
        NewLetter();
    }

    private void OnLiveToggled(object sender, RoutedEventArgs e) => NewLetter();

    // The validator is the one UseValidation registered (App.xaml.cs).
    private void NewLetter()
        => DataContext = new LetterViewModel(App.Host.Services.GetRequiredService<IValidator>(), LiveSwitch.IsOn);
}

using NorthPole.Models;

namespace NorthPole.Views;

public sealed partial class SleighPage : Page
{
    public SleighPage()
    {
        this.InitializeComponent();
        NavigationCacheMode = NavigationCacheMode.Required;
        DataContext = new SleighViewModel();
    }

    // Takes the FeedViews out of the visual tree and back: the same unload and load a cached page goes through.
    private void OnAttachedToggled(object sender, RoutedEventArgs e)
    {
        var attached = AttachedSwitch.IsOn;
        if (attached == Host.Children.Contains(FeedPanel))
        {
            return;
        }

        if (attached)
        {
            Host.Children.Add(FeedPanel);
        }
        else
        {
            Host.Children.Remove(FeedPanel);
        }

        DetachedNote.Visibility = attached ? Visibility.Collapsed : Visibility.Visible;
    }
}

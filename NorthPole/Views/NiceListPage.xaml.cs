using NorthPole.Models;

namespace NorthPole.Views;

public sealed partial class NiceListPage : Page
{
    public NiceListPage()
    {
        this.InitializeComponent();
        NavigationCacheMode = NavigationCacheMode.Required;
        DataContext = new NiceListViewModel(NiceListModel.Gifts, 2);
    }

    // A new view model is a new feed: both FeedViews go back to their first load, keeping the panel's settings.
    private void OnStartOver(object sender, RoutedEventArgs e)
    {
        var current = (NiceListViewModel)DataContext;
        DataContext = new NiceListViewModel(current.Outcome, current.DelaySeconds);
    }
}

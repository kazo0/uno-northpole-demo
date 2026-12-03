using Microsoft.Extensions.Configuration;
using NorthPole.Models;
#if DEBUG
using Uno.HotTesting.Reactive;
#endif

namespace NorthPole.Views;

public sealed partial class WorkshopPage : Page
{
    private readonly WorkshopViewModel _live = new(App.Host.Services.GetRequiredService<NorthPoleApi>());
    private readonly bool _ready;
#if DEBUG
    private WorkshopViewModel? _mocked;
#endif

    public WorkshopPage()
    {
        this.InitializeComponent();
        NavigationCacheMode = NavigationCacheMode.Required;
        DataContext = _live;
        AddressText.Text = ApiAddress;
        _ready = true;
    }

    /// <summary>The address the service discovery resolves "api" to, and whether Aspire injected it.</summary>
    public static string ApiAddress
    {
        get
        {
            var injected = Environment.GetEnvironmentVariable("services__api__http__0") is { Length: > 0 };
            var address = App.Host.Services.GetRequiredService<IConfiguration>()["services:api:http:0"];
            return $"{address}\n({(injected ? "injected by the Aspire AppHost" : "the app's fallback: no AppHost injected one")})";
        }
    }

    // Index 0 is the live view model; the others are the states of WorkshopPreviewData, in its order.
    private void OnSourceChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready)
        {
            return;
        }

#if DEBUG
        if (SourceRadios.SelectedIndex > 0)
        {
            var mock = WorkshopPreviewData.Mock(WorkshopPreviewData.States[SourceRadios.SelectedIndex - 1]);
            if (_mocked is null)
            {
                _mocked = WorkshopViewModelMock.Create(mock);
            }
            else
            {
                _mocked.SetMock(mock);
            }

            DataContext = _mocked;
            return;
        }
#endif
        // Release builds have no mocks: every choice is the live API there.
        DataContext = _live;
    }
}

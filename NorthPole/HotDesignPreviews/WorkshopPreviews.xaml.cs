using NorthPole.Models;
using Uno.HotTesting.Reactive;
using Uno.UI.HotDesign;

namespace NorthPole.Views;

public sealed partial class WorkshopPreviews : PreviewGroup
{
    public WorkshopPreviews() => this.InitializeComponent();
}

/// <summary>The mocked states of the Workshop page, for the previews and for the page's own Debug state picker.</summary>
public static class WorkshopPreviewData
{
    private static readonly ToyOrder[] Orders =
    [
        new(1, "Rocking horse", "Bushy Evergreen", "🐴", 100),
        new(2, "Music box", "Sugarplum Mary", "🎶", 60),
        new(3, "Kite", "Wunorse Openslae", "🪁", 25),
    ];

    /// <summary>The states <see cref="Mock"/> knows, in the order the page lists them.</summary>
    public static readonly string[] States = ["Loaded", "Loading", "Empty", "Error", "Refreshing"];

    public static WorkshopModelMock Mock(string state) => new()
    {
        // Orders is the only required member: Summary is derived, so it follows.
        Orders = state switch
        {
            "Loading" => ListFeedMock.Loading<ToyOrder>(),
            "Empty" => ListFeedMock.Empty<ToyOrder>(),
            "Error" => ListFeedMock.Error<ToyOrder>(new InvalidOperationException("A mocked blizzard: no service was called.")),
            "Refreshing" => ListFeedMock.Refreshing(Orders),
            _ => ListFeedMock.Value(Orders),
        },
    };

    public static WorkshopViewModel Loaded => WorkshopViewModelMock.Create(Mock("Loaded"));

    public static WorkshopViewModel Loading => WorkshopViewModelMock.Create(Mock("Loading"));

    public static WorkshopViewModel Empty => WorkshopViewModelMock.Create(Mock("Empty"));

    public static WorkshopViewModel Error => WorkshopViewModelMock.Create(Mock("Error"));
}

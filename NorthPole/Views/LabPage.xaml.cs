using System.Globalization;
using Microsoft.UI.Xaml.Controls.Primitives;
using NorthPole.Models;
using Uno.Toolkit.UI;
using Windows.UI;

namespace NorthPole.Views;

public sealed partial class LabPage : Page
{
    // Background and shimmer highlight of each palette; null uses the SkeletonView theme resources.
    private static readonly (Color Background, Color Shimmer)?[] Palettes =
    [
        null,
        (Color.FromArgb(0x55, 0xE5, 0x39, 0x35), Color.FromArgb(0xCC, 0xFF, 0xFF, 0xFF)),
        (Color.FromArgb(0x66, 0x2E, 0x7D, 0x32), Color.FromArgb(0x99, 0xB9, 0xF6, 0xCA)),
        (Color.FromArgb(0x55, 0xF5, 0xBF, 0x48), Color.FromArgb(0xCC, 0xFF, 0xF8, 0xE1)),
    ];

    private readonly bool _ready;

    public LabPage()
    {
        this.InitializeComponent();
        NavigationCacheMode = NavigationCacheMode.Required;
        DataContext = new LabViewModel();
        _ready = true;
        Apply();
    }

    private void OnToggled(object sender, RoutedEventArgs e) => Apply();

    private void OnValueChanged(object sender, RangeBaseValueChangedEventArgs e) => Apply();

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => Apply();

    private void Apply()
    {
        if (!_ready)
        {
            return; // the controls raise their events while the page is still being built
        }

        var loading = LoadingSwitch.IsOn;
        var palette = Palettes[Math.Max(0, PaletteCombo.SelectedIndex)];
        var rows = (int)RowsSlider.Value;

        GiftSkeleton.IsLoading = RawSkeleton.IsLoading = TunedSkeleton.IsLoading = loading;
        Skeleton.SetPlaceholderCount(ElvesList, rows);

        foreach (var skeleton in (SkeletonView[])[GiftSkeleton, RawSkeleton, TunedSkeleton, ElvesSkeleton, ElvesPresenter])
        {
            skeleton.EnableShimmer = ShimmerSwitch.IsOn;
            skeleton.ShimmerDuration = TimeSpan.FromSeconds(DurationSlider.Value);
            skeleton.PlaceholderCornerRadius = new CornerRadius(RadiusSlider.Value);

            if (palette is { } colors)
            {
                skeleton.SkeletonBackground = new SolidColorBrush(colors.Background);
                skeleton.ShimmerBrush = new LinearGradientBrush
                {
                    StartPoint = new(0, 0.5),
                    EndPoint = new(1, 0.5),
                    GradientStops =
                    {
                        new GradientStop { Offset = 0, Color = colors.Shimmer with { A = 0 } },
                        new GradientStop { Offset = 0.5, Color = colors.Shimmer },
                        new GradientStop { Offset = 1, Color = colors.Shimmer with { A = 0 } },
                    },
                };
            }
            else
            {
                skeleton.ClearValue(SkeletonView.SkeletonBackgroundProperty);
                skeleton.ClearValue(SkeletonView.ShimmerBrushProperty);
            }
        }

        var brushes = palette is null ? "" : "\n  SkeletonBackground=\"...\"\n  ShimmerBrush=\"...\"";
        Snippet.Text = string.Create(CultureInfo.InvariantCulture, $"""
            <utu:SkeletonView
              IsLoading="{loading}"
              EnableShimmer="{ShimmerSwitch.IsOn}"
              ShimmerDuration="0:0:{DurationSlider.Value:0.0}"
              PlaceholderCornerRadius="{RadiusSlider.Value:0}"{brushes}>
             <ListView
              utu:Skeleton.PlaceholderCount="{rows}" />
            </utu:SkeletonView>
            """);
    }
}

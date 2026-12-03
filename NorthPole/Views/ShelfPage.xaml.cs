using System.Globalization;
using Microsoft.UI.Xaml.Controls.Primitives;
using Uno.Toolkit.UI;

namespace NorthPole.Views;

public sealed partial class ShelfPage : Page
{
    private static readonly (string Emoji, string Name)[] Gifts =
    [
        ("🛷", "Sleigh"), ("🚂", "Train set"), ("🔭", "Telescope"), ("🧸", "Teddy bear"),
        ("⛸", "Ice skates"), ("🎨", "Watercolors"), ("🧪", "Chemistry kit"), ("🎁", "Surprise"),
    ];

    private readonly bool _ready;

    public ShelfPage()
    {
        this.InitializeComponent();
        NavigationCacheMode = NavigationCacheMode.Required;

        foreach (var gift in Gifts)
        {
            Shelf.Children.Add(new Border
            {
                // Minimums, not sizes: Grow and AlignItems=Stretch can still enlarge a gift.
                MinWidth = 140,
                MinHeight = 120,
                Padding = new Thickness(8),
                CornerRadius = new CornerRadius(10),
                Background = (Brush)Application.Current.Resources["PrimaryContainerBrush"],
                Child = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Children =
                    {
                        new TextBlock { Text = gift.Emoji, FontSize = 32, HorizontalAlignment = HorizontalAlignment.Center },
                        new TextBlock { Text = gift.Name, HorizontalAlignment = HorizontalAlignment.Center },
                    },
                },
            });
        }

        Fill(DirectionCombo, FlexDirection.Row);
        Fill(WrapCombo, FlexWrap.Wrap);
        Fill(JustifyCombo, FlexJustify.FlexStart);
        Fill(AlignItemsCombo, FlexAlign.FlexStart);
        // Stretch: the rows share the height of the shelf, which gives AlignItems room to act.
        Fill(AlignContentCombo, FlexAlign.Stretch);
        _ready = true;
        Apply();
    }

    private static void Fill<T>(ComboBox combo, T selected) where T : struct, Enum
    {
        combo.ItemsSource = Enum.GetValues<T>();
        combo.SelectedItem = selected;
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

        ShelfFrame.MaxWidth = WidthSlider.Value;
        Shelf.Direction = (FlexDirection)DirectionCombo.SelectedItem;
        Shelf.Wrap = (FlexWrap)WrapCombo.SelectedItem;
        Shelf.JustifyContent = (FlexJustify)JustifyCombo.SelectedItem;
        Shelf.AlignItems = (FlexAlign)AlignItemsCombo.SelectedItem;
        Shelf.AlignContent = (FlexAlign)AlignContentCombo.SelectedItem;
        Shelf.ColumnGap = ColumnGapSlider.Value;
        Shelf.RowGap = RowGapSlider.Value;
        // The last gift: on a narrowed shelf it sits on a partly empty row, where growing shows.
        FlexPanel.SetGrow(Shelf.Children[^1], GrowSwitch.IsOn ? 1 : 0);

        Snippet.Text = string.Create(CultureInfo.InvariantCulture, $"""
            <utu:FlexPanel
              Direction="{Shelf.Direction}"
              Wrap="{Shelf.Wrap}"
              JustifyContent="{Shelf.JustifyContent}"
              AlignItems="{Shelf.AlignItems}"
              AlignContent="{Shelf.AlignContent}"
              ColumnGap="{Shelf.ColumnGap:0}"
              RowGap="{Shelf.RowGap:0}">
             ...
             <Border utu:FlexPanel.Grow="{(GrowSwitch.IsOn ? 1 : 0)}" />
            </utu:FlexPanel>
            """);
    }
}

using Microsoft.UI;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using NorthPole.Views;
using Uno.Toolkit.UI;

namespace NorthPole;

public sealed partial class MainPage : Page
{
    private static readonly Type[] Pages = [typeof(LabPage), typeof(NiceListPage), typeof(SleighPage), typeof(ShelfPage), typeof(LetterPage), typeof(WorkshopPage)];

    private static readonly Windows.UI.Color DaySnow = Windows.UI.Color.FromArgb(0xFF, 0x7C, 0x9C, 0xC4);

    private readonly SolidColorBrush _snowBrush = new(Colors.White) { Opacity = 0.55 };

    public MainPage()
    {
        this.InitializeComponent();
        Loaded += (_, _) =>
        {
            ContentFrame.Navigate(Pages[0]);
            StartSnow();
        };
    }

    private void OnTabChanged(TabBar sender, TabBarSelectionChangedEventArgs args)
    {
        if (IsLoaded && Tabs.SelectedIndex >= 0)
        {
            ContentFrame.Navigate(Pages[Tabs.SelectedIndex]);
        }
    }

    private void OnSnowToggled(object sender, RoutedEventArgs e)
        => Snow.Visibility = SnowSwitch.IsOn ? Visibility.Visible : Visibility.Collapsed;

    private void OnNightToggled(object sender, RoutedEventArgs e)
    {
        SystemThemeHelper.SetApplicationTheme(XamlRoot, NightSwitch.IsOn ? ElementTheme.Dark : ElementTheme.Light);
        _snowBrush.Color = NightSwitch.IsOn ? Colors.White : DaySnow; // white flakes vanish on the day background
    }

    private void StartSnow()
    {
        // ponytail: flakes are laid out once for a 2560x1440 area; follow SizeChanged if the window can get bigger.
        const double width = 2560, height = 1440;
        var random = new Random(25);

        // Three layers falling at their own speed: 3 running animations, where one per flake (120) made frames skip.
        foreach (var speed in (double[])[40, 60, 85])
        {
            var fall = new TranslateTransform();
            var layer = new Canvas { RenderTransform = fall };
            for (var i = 0; i < 40; i++)
            {
                var size = 2 + random.NextDouble() * 5;
                var left = random.NextDouble() * width;
                var top = random.NextDouble() * height;

                // Each flake twice, one window height apart: once the layer has moved down by that height it looks
                // exactly as it did at the start, so the repeat is seamless.
                foreach (var copyTop in (double[])[top, top - height])
                {
                    var flake = new Ellipse { Width = size, Height = size, Fill = _snowBrush };
                    Canvas.SetLeft(flake, left);
                    Canvas.SetTop(flake, copyTop);
                    layer.Children.Add(flake);
                }
            }

            Snow.Children.Add(layer);

            var animation = new DoubleAnimation
            {
                From = 0,
                To = height,
                Duration = TimeSpan.FromSeconds(height / speed),
                RepeatBehavior = RepeatBehavior.Forever,
            };
            Storyboard.SetTarget(animation, fall);
            Storyboard.SetTargetProperty(animation, nameof(TranslateTransform.Y));
            new Storyboard { Children = { animation } }.Begin();
        }
    }
}

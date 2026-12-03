using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using Microsoft.UI.Xaml.Media.Imaging;
using NorthPole.Models;
using NorthPole.Views;
using SkiaSharp;
using Uno.Extensions.Reactive.UI;
using Uno.Toolkit.UI;

namespace NorthPole;

// The app's self-check: set NORTHPOLE_TOUR=<folder> and it drives every scenario of the demo, saves a screenshot of
// each step and a tour.log with what the FeedViews showed, then exits.
public sealed partial class MainPage
{
    public async Task RunTourAsync(string folder)
    {
        Directory.CreateDirectory(folder);
        var log = new List<string>();
        try
        {
            await Task.Delay(1500);

            // How smooth the snow is: the time between rendered frames while nothing else happens.
            var gaps = new List<double>();
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var lastFrame = 0d;
            void OnFrame(object? sender, object e)
            {
                var now = clock.Elapsed.TotalMilliseconds;
                gaps.Add(now - lastFrame);
                lastFrame = now;
            }
            CompositionTarget.Rendering += OnFrame;
            await Task.Delay(10000);
            CompositionTarget.Rendering -= OnFrame;
            log.Add($"Snow, 10 s: {gaps.Count} frames, longest gap {gaps.Max():0} ms, gaps over 50 ms: {gaps.Count(g => g > 50)}");

            await Shot("01-lab-loading");
            Find<ToggleSwitch>("LoadingSwitch").IsOn = false;
            await Shot("02-lab-loaded", 500);

            var loadElves = Find<Button>("LoadElvesButton").Command;
            Find<ScrollViewer>("LabScroll").ChangeView(null, double.MaxValue, null, disableAnimation: true);
            loadElves.Execute(null);
            await Shot("03-lab-elves-first-load", 900);
            await Shot("04-lab-elves-loaded", 2500);
            loadElves.Execute(null);
            await Shot("05-lab-elves-refresh", 900);
            await Task.Delay(2200);
            Find<Button>("ClearElvesButton").Command.Execute(null);
            Find<Slider>("RowsSlider").Value = 6;
            await Task.Delay(400);
            loadElves.Execute(null);
            await Task.Delay(900);
            Find<ScrollViewer>("LabScroll").ChangeView(null, double.MaxValue, null, disableAnimation: true);
            await Shot("05b-lab-six-placeholder-rows", 300);
            await Task.Delay(2200);
            Find<ComboBox>("PaletteCombo").SelectedIndex = 1;
            Find<Slider>("RadiusSlider").Value = 16;
            Find<ToggleSwitch>("LoadingSwitch").IsOn = true;
            Find<ScrollViewer>("LabScroll").ChangeView(null, 0, null, disableAnimation: true);
            await Shot("06-lab-candy-cane", 500);

            Tabs.SelectedIndex = 1;
            await Shot("07-nice-first-load", 1000);
            await Shot("08-nice-loaded", 2000);
            var niceList = (NiceListViewModel)CurrentPage.DataContext;
            niceList.Reload.Execute(null);
            await Shot("09-nice-refresh", 1000);
            await Task.Delay(2000);
            niceList.Outcome = NiceListModel.Blizzard;
            await Task.Delay(200);
            niceList.Reload.Execute(null);
            await Shot("10-nice-error", 3200);
            var retry = Descendants(Find<FeedView>("SkeletonFeed")).OfType<Button>().FirstOrDefault(b => b.Content is "Retry");
            log.Add($"Retry button in the ErrorTemplate has a command: {retry?.Command is not null}");
            niceList.Outcome = NiceListModel.Nothing;
            await Task.Delay(200);
            niceList.Reload.Execute(null);
            await Shot("11-nice-empty", 3200);

            niceList.Outcome = NiceListModel.Gifts;
            await Task.Delay(200);
            new Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(Find<Button>("StartOverButton")).Invoke();
            await Shot("11b-nice-start-over", 1000);
            await Task.Delay(1500);

            Tabs.SelectedIndex = 2;
            await Shot("12-sleigh-loaded", 2500);
            var sleighPage = CurrentPage;
            log.Add($"Sleigh, first visit: {Texts("StatusFeed")} | {Texts("ManifestFeed")}");
            ((SleighViewModel)sleighPage.DataContext).DeliverLater.Execute(null);
            Tabs.SelectedIndex = 0; // unloads the cached page's FeedViews; the gift is delivered meanwhile
            await Task.Delay(3600);
            Tabs.SelectedIndex = 2;
            await Shot("13-sleigh-back", 150);
            log.Add($"Sleigh, back after a delivery made while away: {Texts("StatusFeed")} | {Texts("ManifestFeed")}");
            Find<FeedView>("ManifestFeed").Refresh.Execute(null);
            await Shot("14-sleigh-refresh-after-return", 800);
            await Task.Delay(1500);
            log.Add($"Sleigh, after Refresh on the reloaded FeedView: {Texts("StatusFeed")} | {Texts("ManifestFeed")}");

            Find<ToggleSwitch>("AttachedSwitch").IsOn = false;
            await Task.Delay(300);
            ((SleighViewModel)sleighPage.DataContext).Deliver.Execute(null);
            await Shot("14b-sleigh-detached", 500);
            Find<ToggleSwitch>("AttachedSwitch").IsOn = true;
            await Task.Delay(400);
            log.Add($"Sleigh, re-attached after a delivery made while detached: {Texts("StatusFeed")} | {Texts("ManifestFeed")}");

            Tabs.SelectedIndex = 3;
            await Shot("16-shelf-wide", 700);
            var shelf = Find<FlexPanel>("Shelf");
            var lastGift = shelf.Children[^1];
            double LastGiftTop() => lastGift.TransformToVisual(shelf).TransformPoint(default).Y;
            var wideTop = LastGiftTop();
            Find<Slider>("WidthSlider").Value = 520;
            await Shot("17-shelf-narrow", 500);
            log.Add($"Shelf: the last gift is at y={wideTop:0} on the wide shelf and y={LastGiftTop():0} on the narrow one (wrapped lower: {LastGiftTop() > wideTop})");
            var narrowWidth = ((FrameworkElement)lastGift).ActualWidth;
            Find<ToggleSwitch>("GrowSwitch").IsOn = true;
            await Task.Delay(400);
            log.Add($"Shelf: the last gift is {narrowWidth:0} wide, and {((FrameworkElement)lastGift).ActualWidth:0} with Grow=1");
            var startTop = LastGiftTop();
            Find<ComboBox>("AlignItemsCombo").SelectedItem = FlexAlign.Center;
            await Shot("18-shelf-grow-and-center", 500);
            log.Add($"Shelf: the last gift is at y={startTop:0} with AlignItems=FlexStart and y={LastGiftTop():0} with Center");

            Tabs.SelectedIndex = 4;
            await Task.Delay(500);
            string LetterErrors() => $"name [{Texts("NameErrors")}] age [{Texts("AgeErrors")}] wish [{Texts("WishErrors")}] summary shown: {Find<TextBlock>("Summary").Visibility == Visibility.Visible} receipt [{Find<TextBlock>("Receipt").Text}]";
            log.Add($"Letter, opened: {LetterErrors()}");
            var send = Find<Button>("SendButton").Command;
            send.Execute(null);
            await Shot("19-letter-send-empty", 800);
            log.Add($"Letter, Send on the empty letter: {LetterErrors()}");
            Find<TextBox>("NameBox").Text = "Mila";
            Find<TextBox>("AgeBox").Text = "40";
            Find<TextBox>("WishBox").Text = "A pony";
            await Task.Delay(300);
            send.Execute(null);
            await Shot("20-letter-age-rule", 800);
            log.Add($"Letter, age 40: {LetterErrors()}");
            Find<TextBox>("AgeBox").Text = "6";
            await Task.Delay(300);
            send.Execute(null);
            await Shot("21-letter-server-refusal", 1800);
            log.Add($"Letter, valid letter asking for a pony: {LetterErrors()}");
            Find<TextBox>("WishBox").Text = "A telescope";
            await Task.Delay(300);
            send.Execute(null);
            await Shot("22-letter-sent", 1800);
            log.Add($"Letter, valid letter: {LetterErrors()}");
            Find<ToggleSwitch>("LiveSwitch").IsOn = true;
            await Shot("23-letter-live", 800);
            log.Add($"Letter, new letter validated while typing, nothing sent: {LetterErrors()}");
            Find<TextBox>("NameBox").Text = "Noah";
            await Task.Delay(600);
            log.Add($"Letter, after typing a name: {LetterErrors()}");

            Tabs.SelectedIndex = 5;
            await Task.Delay(300);
            log.Add($"Workshop, address of the API: {WorkshopPage.ApiAddress.ReplaceLineEndings(" ")}; telemetry endpoint from Aspire: {Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") ?? "none"}");
            // The live API is only expected under the AppHost; a standalone tour checks the page through its mocks.
            if (Environment.GetEnvironmentVariable("services__api__http__0") is { Length: > 0 })
            {
                await Shot("24-workshop-live", 5000);
                log.Add($"Workshop, live: {Find<TextBlock>("SummaryText").Text} | {Texts("OrdersFeed")}");
                Find<Button>("RefreshButton").Command.Execute(null);
                await Shot("24b-workshop-live-refreshed", 4000);
                log.Add($"Workshop, live after Refresh: {Find<TextBlock>("SummaryText").Text}; progress {string.Join(" ", Descendants(Find<FeedView>("OrdersFeed")).OfType<ProgressBar>().Select(p => p.Value))}");
            }
            else
            {
                // No API: the live feed fails after its one retry.
                var waited = System.Diagnostics.Stopwatch.StartNew();
                while (waited.Elapsed < TimeSpan.FromSeconds(60) && !Texts("OrdersFeed").Contains("does not answer"))
                {
                    await Task.Delay(250);
                }
                await Shot("24-workshop-live-no-api", 300);
                log.Add($"Workshop, live without the API, {waited.Elapsed.TotalSeconds:0} s after opening the tab: {Texts("OrdersFeed")}");
            }

            var source = Find<RadioButtons>("SourceRadios");
            for (var state = 1; state < source.Items.Count; state++)
            {
                source.SelectedIndex = state;
                await Shot($"25-workshop-{state}-{((string)source.Items[state]).Replace("Mock: ", "mock-")}", 900);
                log.Add($"Workshop, {source.Items[state]}: {Find<TextBlock>("SummaryText").Text} | {Texts("OrdersFeed")}");
            }

            NightSwitch.IsOn = false;
            await Shot("26-workshop-light", 600);
        }
        catch (Exception e)
        {
            log.Add($"TOUR FAILED: {e}");
        }

        await File.WriteAllLinesAsync(Path.Combine(folder, "tour.log"), log);
        Application.Current.Exit();

        async Task Shot(string name, int delay = 0)
        {
            await Task.Delay(delay);
            var bitmap = new RenderTargetBitmap();
            await bitmap.RenderAsync(this);
            var pixels = (await bitmap.GetPixelsAsync()).ToArray();
            using var image = SKImage.FromPixelCopy(new SKImageInfo(bitmap.PixelWidth, bitmap.PixelHeight, SKColorType.Bgra8888, SKAlphaType.Premul), pixels);
            using var png = image.Encode(SKEncodedImageFormat.Png, 100);
            await File.WriteAllBytesAsync(Path.Combine(folder, name + ".png"), png.ToArray());
        }
    }

    private Page CurrentPage => (Page)ContentFrame.Content;

    private T Find<T>(string name) where T : class
        => CurrentPage.FindName(name) as T ?? throw new InvalidOperationException($"No {typeof(T).Name} named {name} on {CurrentPage.GetType().Name}.");

    // The visible texts under a named element of the current page.
    private string Texts(string feedViewName)
        => string.Join(" ", Descendants(Find<FrameworkElement>(feedViewName)).OfType<TextBlock>().Where(t => t.ActualWidth > 0).Select(t => t.Text));

    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            yield return child;
            foreach (var descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }
}

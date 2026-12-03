using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Uno.Extensions.Reactive;
using Uno.Extensions.Reactive.Commands;
using Uno.Extensions.Validation;
using IValidator = Uno.Extensions.Validation.IValidator;
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;

namespace NorthPole.Models;

// Records with an Id get key equality generated, which MVUX lists use to track items.
public partial record Elf(int Id, string Name, string Job, string Emoji);

public partial record Wish(int Id, string Child, string Gift, string Emoji);

public record SleighStatus(int Delivered, string LastStop);

public record ManifestInfo(int Load, string At);

/// <summary>Skeleton Lab: MVUX commands are <c>ILoadable</c>, so they can drive a SkeletonView or LoadingView directly.</summary>
public partial record LabModel
{
    private static readonly IImmutableList<Elf> Crew =
    [
        new(1, "Alabaster Snowball", "Keeper of the Nice List", "📜"),
        new(2, "Bushy Evergreen", "Toy machine engineer", "🔧"),
        new(3, "Pepper Minstix", "Workshop security", "🔒"),
        new(4, "Sugarplum Mary", "Head of sweet treats", "🍬"),
        new(5, "Wunorse Openslae", "Sleigh mechanic", "🛷"),
    ];

    public IListState<Elf> Elves => ListState<Elf>.Empty(this);

    public async ValueTask LoadElves(CancellationToken ct)
    {
        await Task.Delay(TimeSpan.FromSeconds(2.5), ct);
        await Elves.UpdateAsync(_ => Crew, ct);
    }

    public async ValueTask ClearElves(CancellationToken ct)
        => await Elves.UpdateAsync(_ => ImmutableList<Elf>.Empty, ct);
}

/// <summary>Nice List: one list feed whose delay and outcome are picked on screen, shown by two FeedViews.</summary>
public partial record NiceListModel(int InitialOutcome, double InitialDelay)
{
    public const int Gifts = 0, Nothing = 1, Blizzard = 2;

    private static readonly (string Child, string Gift, string Emoji)[] Letters =
    [
        ("Mila, 6", "Wooden train set", "🚂"),
        ("Noah, 8", "Telescope", "🔭"),
        ("Aiko, 5", "Teddy bear", "🧸"),
        ("Lucas, 9", "Ice skates", "⛸"),
        ("Zoé, 7", "Watercolor box", "🎨"),
        ("Omar, 10", "Chemistry kit", "🧪"),
    ];

    private readonly Signal _reload = new();
    private int _loads;

    public IState<int> Outcome => State.Value(this, () => InitialOutcome);

    public IState<double> DelaySeconds => State.Value(this, () => InitialDelay);

    public IListFeed<Wish> Wishes => ListFeed.Async(LoadWishes, _reload);

    public void Reload() => _reload.Raise();

    private async ValueTask<IImmutableList<Wish>> LoadWishes(CancellationToken ct)
    {
        var load = Interlocked.Increment(ref _loads);
        await Task.Delay(TimeSpan.FromSeconds(await DelaySeconds), ct);

        return await Outcome switch
        {
            Nothing => ImmutableList<Wish>.Empty,
            Blizzard => throw new InvalidOperationException("A blizzard knocked out the North Pole server."),
            // One more letter arrives on each load (up to all of them), so a refresh visibly changes the list.
            _ => Letters.Take(Math.Min(Letters.Length, 3 + load)).Select((l, i) => new Wish(i, l.Child, l.Gift, l.Emoji)).ToImmutableList(),
        };
    }
}

/// <summary>Sleigh: a state that changes while its page is away, and a feed that counts its loads.</summary>
public partial record SleighModel
{
    private static readonly string[] Stops = ["Reykjavik", "Montréal", "Lisbon", "Nairobi", "Tokyo", "Sydney", "Lima"];

    // Long enough to switch tabs (or detach the views) before the value changes.
    private static readonly TimeSpan LaterDelay = TimeSpan.FromSeconds(3);

    private readonly Signal _reload = new();
    private int _loads;

    public IState<SleighStatus> Status => State.Value(this, () => new SleighStatus(0, "North Pole"));

    public IFeed<ManifestInfo> Manifest => Feed.Async(async ct =>
    {
        await Task.Delay(TimeSpan.FromSeconds(1.5), ct);
        return new ManifestInfo(Interlocked.Increment(ref _loads), DateTime.Now.ToString("T"));
    }, _reload);

    public async ValueTask Deliver(CancellationToken ct)
        => await Status.UpdateAsync(Next, ct);

    public async ValueTask DeliverLater(CancellationToken ct)
    {
        await Task.Delay(LaterDelay, ct);
        await Status.UpdateAsync(Next, ct);
    }

    private static SleighStatus Next(SleighStatus? status)
    {
        var delivered = (status?.Delivered ?? 0) + 1;
        return new(delivered, Stops[(delivered - 1) % Stops.Length]);
    }
}

public partial record ToyOrder(int Id, string Toy, string Elf, string Emoji, int Percent);

[JsonSerializable(typeof(ToyOrder[]))]
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
internal sealed partial class ApiJson : JsonSerializerContext;

/// <summary>Client of NorthPole.Api. Its HttpClient resolves the logical address "api" with Aspire service discovery (App.xaml.cs).</summary>
public class NorthPoleApi(HttpClient http)
{
    public async ValueTask<IImmutableList<ToyOrder>> GetOrders(CancellationToken ct)
        => (await http.GetFromJsonAsync("orders", ApiJson.Default.ToyOrderArray, ct) ?? []).ToImmutableList();
}

/// <summary>Workshop: a list fed by a service. Its constructor parameter is what makes the MVUX mock generator emit WorkshopModelMock.</summary>
public partial record WorkshopModel(NorthPoleApi Api)
{
    // A lambda, not a method group: a mock is created over a null service, which a method group would dereference at once.
    public IListFeed<ToyOrder> Orders => ListFeed.Async(async ct => await Api.GetOrders(ct));

    // Derived: with a mock it is computed over the mocked Orders.
    public IFeed<string> Summary => Orders.AsFeed().Select(orders => $"{orders.Count(o => o.Percent == 100)} of {orders.Count} toys ready for the sleigh");
}

public partial record Letter(string Name = "", string Age = "", string Wish = "");

public class LetterValidator : AbstractValidator<Letter>
{
    public LetterValidator()
    {
        RuleFor(l => l.Name).NotEmpty().WithMessage("Santa needs your name.")
            .MaximumLength(30).WithMessage("Up to 30 characters.");
        RuleFor(l => l.Age).Must(age => int.TryParse(age, out var years) && years is >= 1 and <= 12).WithMessage("A number from 1 to 12.");
        RuleFor(l => l.Wish).NotEmpty().WithMessage("What would you like?")
            .MaximumLength(40).WithMessage("Up to 40 characters: the elves read fast.");
    }
}

/// <summary>Letter to Santa: a draft validated by the IValidator that UseValidation registers.</summary>
/// <param name="Live">True validates the draft on each change; false only when Send is pressed.</param>
public partial record LetterModel(IValidator Validator, bool Live)
{
    public IState<Letter> Draft => Live ? DraftState.Validate(Validator) : DraftState;

    private IState<Letter> DraftState => State.Value(this, () => new Letter());

    public IState<string> Receipt => State.Value(this, () => "");

    // .Validation runs before Then: an invalid draft skips it, and its errors land on the draft.
    public IAsyncCommand Send => Command.Create(b => b
        .Given(Draft)
        .Validation(Validator)
        .Then(SendLetter), nameof(Send));

    private async ValueTask SendLetter(Letter letter, CancellationToken ct)
    {
        await Task.Delay(TimeSpan.FromSeconds(1), ct);

        // What a server refusal looks like: an error the validator knows nothing about, set on a field.
        if (letter.Wish.Contains("pony", StringComparison.OrdinalIgnoreCase))
        {
            await Draft.SetValidationAsync([new ValidationResult("The North Pole replied: the stable is full, no ponies this year.", [nameof(Letter.Wish)])], ct);
            await Receipt.SetAsync("", ct);
            return;
        }

        await Receipt.SetAsync($"📬 Letter from {letter.Name} ({letter.Age}) filed: {letter.Wish}.", ct);
    }
}

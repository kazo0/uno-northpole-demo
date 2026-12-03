// The North Pole API: the toy orders the Workshop tab of the app shows.
var builder = WebApplication.CreateBuilder(args);

// The WebAssembly head calls from another origin. Any origin is fine for a local demo API with no credentials.
builder.Services.AddCors(cors => cors.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

(string Toy, string Elf, string Emoji)[] toys =
[
    ("Wooden train set", "Bushy Evergreen", "🚂"),
    ("Telescope", "Wunorse Openslae", "🔭"),
    ("Teddy bear", "Sugarplum Mary", "🧸"),
    ("Ice skates", "Pepper Minstix", "⛸"),
    ("Watercolor box", "Alabaster Snowball", "🎨"),
];
var calls = 0;

app.MapGet("/orders", async (CancellationToken ct) =>
{
    // Slow enough for the skeleton to show; each call moves every order forward, so a refresh is visible.
    await Task.Delay(TimeSpan.FromSeconds(1.5), ct);
    var call = Interlocked.Increment(ref calls);
    return toys.Select((toy, i) => new ToyOrder(i + 1, toy.Toy, toy.Elf, toy.Emoji, Math.Min(100, (i + 1) * 10 + call * 15)));
});

app.Run();

record ToyOrder(int Id, string Toy, string Elf, string Emoji, int Percent);

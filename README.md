# North Pole Workshop

A Christmas-themed Uno Platform 7.0 app (Desktop, WebAssembly, Android, iOS) (Simple theme, with a red, green and gold palette override) that demos the Toolkit `SkeletonView` on its own and as the
presenter of MVUX's `FeedView` (`SkeletonFeedViewStyle`), then the Toolkit `FlexPanel`, MVUX validation, MVUX mocks and
an Aspire AppHost that runs the app with its API.

## What it builds against

| Piece | Version | Where it comes from |
|---|---|---|
| Uno.Sdk.Private | 7.0.29 | `global.json` (the version the uno.extensions checkout pins) |
| Uno Toolkit / Themes | 11.0.1 / 9.0.1 | NuGet, set in `NorthPole.csproj` |
| Uno.Extensions (MVUX, FeedView, Validation, Aspire, HotTesting mocks) | source | project references to `X:\src\uno.extensions\src` |
| Aspire | 13.6.5 | `Aspire.AppHost.Sdk` in `NorthPole.AppHost` |

The extensions are built from source so the app runs the FeedView fixes of
[unoplatform/uno.extensions#3329](https://github.com/unoplatform/uno.extensions/pull/3329), which is not merged yet.
**Keep that checkout on `dev/sb/feedview-reload-subscription`** (or on `main` once the PR merges). To point at another
checkout, pass `-p:UnoExtensionsSrc=<path>\src\`.

## Run

```bash
dotnet run --project NorthPole/NorthPole.csproj -f net10.0-desktop
dotnet run --project NorthPole/NorthPole.csproj -f net10.0-browserwasm   # http://localhost:5000
dotnet build -t:Run NorthPole/NorthPole.csproj -f net10.0-android        # running emulator or device
```

With the API, under Aspire (tab 6):

```bash
dotnet run --project NorthPole.AppHost    # dashboard: the login URL it prints (http://localhost:15080)
```

The AppHost starts `NorthPole.Api` on port 5080 and the desktop head, and gives the head the API address and the
dashboard's telemetry endpoint. The WebAssembly head is started from the dashboard. Without the AppHost, tab 6 shows
its error state unless `dotnet run --project NorthPole.Api --urls http://localhost:5080` is running.

iOS (`net10.0-ios`) compiles on Windows; running it needs a paired Mac.

`Directory.Build.rsp` turns off the Android, iOS and Windows targets of the referenced extension projects for
command-line builds. Visual Studio does not read it and restores those targets too.

## Self-check

```bash
NORTHPOLE_TOUR=/some/folder dotnet run --project NorthPole/NorthPole.csproj -f net10.0-desktop
```

The app drives every scenario below, saves a screenshot per step and a `tour.log`, then exits
(`NorthPole/MainPage.Tour.cs`). In the log, the delivered count must be 1 and the manifest at load `#1` on return,
then `#2` after the refresh, then 2 gifts after the detach and re-attach.

The same log covers the new tabs: the last gift wraps to a lower row when the shelf narrows; the letter shows the
validator's errors on Send, then the server's refusal, then the receipt; each mock state of the Workshop shows its
summary and rows. Set the same variable on `dotnet run --project NorthPole.AppHost` and the desktop head runs the tour
against the live API: the log then says the address was injected by the AppHost and lists the API's five orders.

Run against uno.extensions `main` (`231d8507f`, before the PR) the same tour logs `#1` after the refresh: the
reloaded FeedView's Refresh does nothing. The other lines are identical there.

## Demo script

**1 · Skeleton Lab** (Toolkit only)

1. Card A is loading. Flip **IsLoading** off and on: the placeholders sit exactly where the content is. There is no
   skeleton markup in the page.
2. Play with **EnableShimmer**, **ShimmerDuration**, **PlaceholderCornerRadius** and the palette. The "What you would
   write" box shows the XAML for the current settings.
3. Card B: same content twice. Left is what you get for free; right adds `Skeleton.Ignore` on the label and
   `Skeleton.Shape` on the avatar and the tags.
4. Card C: press **Call the elves**. The list is empty, so it gets `Skeleton.PlaceholderCount` rows built from its own
   `ItemTemplate` (move the slider first to change how many; it drives the left list only). Press it again: now the skeleton mirrors the real rows.
   The loading state comes from the MVUX command itself (`Source="{Binding LoadElves}"`), no flag.
   The right column is the same list in a `LoadingView` with a `SkeletonPresenter`.

**2 · Nice List** (FeedView)

1. Left is the default FeedView (progress ring), right is `Style="{StaticResource SkeletonFeedViewStyle}"`. Same feed,
   same `ValueTemplate`.
2. **Refresh both**: the skeleton covers the rows already there. One more letter arrives per load.
3. Pick **Nothing** then refresh: `NoneTemplate`. Pick **A blizzard** then refresh: `ErrorTemplate`, with a Retry that
   calls the FeedView's own `Refresh`. In the skeleton style the error is a banner over the last data and fades after
   10 seconds.
4. **Start over** replays the first load, with the 4 placeholder rows set in XAML. Raise **Load time** to hold a
   state on screen while you talk.

**3 · Sleigh** (the fixes of #3329)

1. Press **Deliver in 3 s**, switch to another tab, wait, come back.
2. The count already shows the delivery, there is no skeleton flash, and the manifest still says load `#1`.
3. Press **Refresh the manifest**: it loads `#2`. Without the fix this button does nothing after coming back.
4. The **FeedViews in the visual tree** switch does the same unload and load without leaving the page.

**4 · Gift Shelf** (Toolkit `FlexPanel`)

1. Drag **Shelf width** down: the gifts wrap onto more rows. Set **Wrap** to `NoWrap`: they stay on one line.
2. **JustifyContent** `SpaceBetween` or `Center`, then **AlignContent** to move the rows as a block.
3. With the shelf narrowed, turn on **Grow**: the last gift takes the free space of its row. **AlignItems** moves the
   gifts within their row (the rows share the shelf's height because AlignContent starts on `Stretch`). The box at the
   bottom shows the XAML.

**5 · Letter** (MVUX validation)

1. Press **Send** on the empty letter: every rule of the FluentValidation validator shows under its field.
2. Name, age 40, a wish: only the age rule is left. Fix it.
3. Wish for a pony and send: the letter is valid, and the "server" refuses it with an error on the field.
4. **Validate while typing** starts a new letter that is validated on each change.

**6 · Workshop** (Aspire, MVUX mocks) — run from the AppHost

1. The panel shows where `api` resolved to and that the AppHost injected it. The app only knows `https+http://api`.
2. **Refresh the orders** moves them forward. In the dashboard, stop `api` and refresh: the error state, after one
   retry (about 10 seconds). Start it again and refresh.
3. Pick the **Mock** states: the same page, real view model and model, no service. The summary line is a derived feed
   and follows the mocked orders. `HotDesignPreviews/WorkshopPreviews.xaml` declares the same states as Hot Design
   previews.

To show the "before", build with `-p:UnoExtensionsSrc=<a checkout of uno.extensions main>\src\` and repeat: step 3
stays on `#1`. Steps 1 and 2 look the same there, because the old subscription was never released and kept feeding the
view (see the PR description).

## Known limits

- The WebAssembly head gets no address from the AppHost in this uno.extensions checkout (`WithClientEnvironment` is
  not in it), so it uses the app's fallback, `http://localhost:5080`, which is the port the AppHost gives the API.
- Not checked: the app's traces in the Aspire dashboard (the endpoint reaches the app, the dashboard was not opened),
  the WebAssembly head started from the dashboard, and the Hot Design previews (they compile; not opened in Hot Design).
- Mocks exist in Debug builds only: in Release the Mock choices of tab 6 show the live API.


`Skeleton.PlaceholderCount` changed at run time is picked up by a `SkeletonView` list, but not by a `SkeletonPresenter`
(including the FeedView's first-load skeleton) once it has built its rows; observed on Toolkit 11.0.1, cause not
investigated. The app therefore sets it in XAML for those.

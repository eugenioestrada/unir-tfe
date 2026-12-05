using GameTribunal.Web.UI.Tests.Infrastructure;

namespace GameTribunal.Web.UI.Tests;

/// <summary>Checks functional layout on mobile, tablet, desktop, and TV.</summary>
[Collection(TestServerFixture.CollectionName)]
public class ResponsiveDesignTests(TestServerFixture serverFixture) : PlaywrightTest(serverFixture)
{
    private ILocator CreateButton => Page.GetByRole(AriaRole.Button, new() { Name = "Crear Sala" });
    private ILocator RoomLayout => Page.GetByTestId("room-layout");
    private ILocator QrImage => Page.GetByRole(AriaRole.Img, new() { Name = "Código QR para unirse" });

    [Fact]
    public async Task MobilePortrait_ShouldLookAmazing()
    {
        await OpenLobbyAsync(375, 667);
        var title = Page.GetByRole(AriaRole.Heading, new() { Name = "Pandorium" });
        await Expect(title).ToBeVisibleAsync();
        // The compact lobby uses the 20px mobile heading token, above the subtitle and body.
        var fontSize = await FontSizeAsync(title);
        Assert.True(fontSize >= 20);
        Assert.True(fontSize > await FontSizeAsync(Page.Locator(".game-subtitle")));
        Assert.True((await CreateButton.BoundingBoxAsync())?.Height >= 48);
    }

    [Fact]
    public async Task MobileLandscape_ShouldOptimizeForSmallHeight()
    {
        await OpenLobbyAsync(667, 375);
        var title = Page.GetByRole(AriaRole.Heading, new() { Name = "Pandorium" });
        var fontSize = await FontSizeAsync(title);
        Assert.InRange(fontSize, 20, 48);
        var content = await Page.Locator(".game-container").BoundingBoxAsync();
        Assert.NotNull(content);
        Assert.InRange(content.Width, 1, 667);
    }

    [Fact]
    public async Task Tablet_ShouldProvideOptimalExperience()
    {
        await OpenLobbyAsync(768, 1024);
        Assert.True((await CreateButton.BoundingBoxAsync())?.Height >= 52);
        await CreateRoomAsync();
        await AssertRoomGridAsync(2);
    }

    [Fact]
    public async Task Desktop_ShouldShowFullGlory()
    {
        await OpenLobbyAsync(1920, 1080);
        await CreateRoomAsync();

        var content = Page.Locator(".game-container");
        await Expect(content).ToBeVisibleAsync();
        var contentSize = await content.BoundingBoxAsync();
        Assert.NotNull(contentSize);
        Assert.InRange(contentSize.Width, 1, 1600);
        await AssertRoomGridAsync(2);
        await Expect(QrImage).ToBeVisibleAsync();
        var qr = await QrImage.BoundingBoxAsync();
        Assert.NotNull(qr);
        Assert.True(qr.Width >= 150 && Math.Abs(qr.Width - qr.Height) <= 1);
    }

    [Fact]
    public async Task TV_ShouldProvide10FootUIExperience()
    {
        await OpenLobbyAsync(2560, 1440);
        Assert.True(await FontSizeAsync(Page.Locator("html")) >= 20);
        Assert.True((await CreateButton.BoundingBoxAsync())?.Height >= 72);
        await CreateRoomAsync();
        var roomCode = Page.Locator(".game-room-code");
        Assert.True(await FontSizeAsync(roomCode) >= 30);
        Assert.True(await FontSizeAsync(roomCode) > await FontSizeAsync(Page.Locator(".game-timeline-label").First));
    }

    [Fact]
    public async Task SmallScreens_ShouldNotOverflow()
    {
        await OpenLobbyAsync(320, 568);
        Assert.False(await HasHorizontalOverflowAsync());
        await CreateRoomAsync();
        await Expect(QrImage).ToBeVisibleAsync();
        Assert.False(await HasHorizontalOverflowAsync());
    }

    [Fact]
    public async Task Images_ShouldBeResponsive()
    {
        await OpenLobbyAsync(375, 667);
        await CreateRoomAsync();

        foreach (var (width, height) in new[] { (375, 667), (768, 1024), (1920, 1080) })
        {
            await Page.SetViewportSizeAsync(width, height);
            await Expect(QrImage).ToBeVisibleAsync();
            var image = await QrImage.BoundingBoxAsync();
            var card = await RoomLayout.Locator(".game-card-spotlight").BoundingBoxAsync();
            Assert.NotNull(image);
            Assert.NotNull(card);
            Assert.True(image.Width > 0 && image.X >= card.X - 1 && image.X + image.Width <= card.X + card.Width + 1);
            Assert.True(await QrImage.EvaluateAsync<bool>("el => el.complete && el.naturalWidth > 0"));
        }
    }

    [Fact]
    public async Task TouchTargets_ShouldMeetMinimumSize()
    {
        await OpenLobbyAsync(375, 667);
        var button = await CreateButton.BoundingBoxAsync();
        Assert.NotNull(button);
        Assert.True(button.Height >= 44 && button.Width >= 44);
    }

    [Fact]
    public async Task GridLayout_ShouldAdaptToBreakpoints()
    {
        await OpenLobbyAsync(375, 667);
        await CreateRoomAsync();

        foreach (var (width, height, columns) in new[] { (375, 667, 1), (768, 1024, 2), (1920, 1080, 2) })
        {
            await Page.SetViewportSizeAsync(width, height);
            await AssertRoomGridAsync(columns);
        }
    }

    private async Task OpenLobbyAsync(int width, int height)
    {
        await Page.SetViewportSizeAsync(width, height);
        await Page.GotoAsync("/");
        await Expect(CreateButton).ToBeEnabledAsync();
    }

    private async Task AssertRoomGridAsync(int columns)
    {
        await Expect(RoomLayout.Locator(":scope > .game-card")).ToHaveCountAsync(2);
        await Expect(RoomLayout).ToHaveCSSAsync("display", "grid");
        var template = await RoomLayout.EvaluateAsync<string>("el => getComputedStyle(el).gridTemplateColumns");
        Assert.Equal(columns, template.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length);
    }

    private Task<bool> HasHorizontalOverflowAsync() =>
        Page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > document.documentElement.clientWidth");

    private static Task<double> FontSizeAsync(ILocator element) =>
        element.EvaluateAsync<double>("el => parseFloat(getComputedStyle(el).fontSize)");
}

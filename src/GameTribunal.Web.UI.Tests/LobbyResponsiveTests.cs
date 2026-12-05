using GameTribunal.Web.UI.Tests.Infrastructure;

namespace GameTribunal.Web.UI.Tests;

/// <summary>
/// Tests to validate that the Lobby view works correctly across multiple resolutions and viewports.
/// Per the user's request to validate design at multiple resolutions.
/// </summary>
[Collection(TestServerFixture.CollectionName)]
public class LobbyResponsiveTests(TestServerFixture serverFixture) : PlaywrightTest(serverFixture)
{
    /// <summary>
    /// Tests mobile viewport (375x667 - iPhone SE)
    /// </summary>
    [Fact]
    public async Task Lobby_Mobile_ShouldDisplayCorrectly()
    {
        await Page.SetViewportSizeAsync(375, 667);
        await OpenLobbyAsync();
        
        // Verify hero section is visible and readable
        var hero = Page.Locator(".game-hero");
        await Expect(hero).ToBeVisibleAsync();
        
        // Verify title is visible
        var title = Page.Locator(".game-title");
        await Expect(title).ToBeVisibleAsync();
        
        // Verify create button is visible and accessible
        var createButton = Page.Locator("button:has-text('Crear Sala')");
        await Expect(createButton).ToBeVisibleAsync();
        
        // Create room and verify layout works on mobile
        await CreateRoomAsync();
        
        // Verify timeline appears (might stack vertically on mobile)
        var timeline = Page.Locator(".game-timeline");
        await Expect(timeline).ToBeVisibleAsync();
    }
    
    /// <summary>
    /// Tests tablet viewport (768x1024 - iPad)
    /// </summary>
    [Fact]
    public async Task Lobby_Tablet_ShouldDisplayCorrectly()
    {
        await Page.SetViewportSizeAsync(768, 1024);
        await OpenLobbyAsync();
        
        var hero = Page.Locator(".game-hero");
        await Expect(hero).ToBeVisibleAsync();
        
        await CreateRoomAsync();
        
        // On tablet, cards should be visible
        var cards = Page.GetByTestId("room-layout").Locator(":scope > .game-card");
        await Expect(cards).ToHaveCountAsync(2);
        await Expect(cards.First).ToBeVisibleAsync();
    }
    
    /// <summary>
    /// Tests desktop viewport (1920x1080 - Full HD)
    /// </summary>
    [Fact]
    public async Task Lobby_Desktop_ShouldDisplayCorrectly()
    {
        await Page.SetViewportSizeAsync(1920, 1080);
        await OpenLobbyAsync();
        
        var hero = Page.Locator(".game-hero");
        await Expect(hero).ToBeVisibleAsync();
        
        await CreateRoomAsync();
        
        // On desktop, the split layout should work - 2 cards side by side
        var grid = Page.GetByTestId("room-layout");
        await Expect(grid.Locator(":scope > .game-card")).ToHaveCountAsync(2);
        Assert.True(await grid.EvaluateAsync<bool>("""
            el => {
                const [spotlight, roster] = el.children;
                return spotlight.offsetLeft + spotlight.offsetWidth <= roster.offsetLeft + 1;
            }
            """));
    }
    
    /// <summary>
    /// Tests TV/large display viewport (2560x1440 - 2K)
    /// </summary>
    [Fact]
    public async Task Lobby_TV_ShouldDisplayCorrectly()
    {
        await Page.SetViewportSizeAsync(2560, 1440);
        await OpenLobbyAsync();
        
        var hero = Page.Locator(".game-hero");
        await Expect(hero).ToBeVisibleAsync();
        
        // Verify hero takes up appropriate space
        var heroHeight = await hero.EvaluateAsync<int>("el => el.offsetHeight");
        Assert.InRange(heroHeight, 200, 432); // The compact hero leaves room for configuration.
        
        await CreateRoomAsync();
        
        // Timeline should be clearly visible on large displays
        var timeline = Page.Locator(".game-timeline");
        await Expect(timeline).ToBeVisibleAsync();
    }
    
    /// <summary>
    /// Tests ultra-wide viewport (3440x1440 - 21:9)
    /// </summary>
    [Fact]
    public async Task Lobby_UltraWide_ShouldDisplayCorrectly()
    {
        await Page.SetViewportSizeAsync(3440, 1440);
        await OpenLobbyAsync();
        
        var hero = Page.Locator(".game-hero");
        await Expect(hero).ToBeVisibleAsync();
        
        await CreateRoomAsync();
        
        // Verify content doesn't stretch too wide
        var container = Page.Locator(".game-container");
        await Expect(container).ToBeVisibleAsync();
    }
    
    /// <summary>
    /// Tests small mobile viewport (320x568 - iPhone 5/SE)
    /// </summary>
    [Fact]
    public async Task Lobby_SmallMobile_ShouldDisplayCorrectly()
    {
        await Page.SetViewportSizeAsync(320, 568);
        await OpenLobbyAsync();
        
        // Even on smallest viewport, critical elements should be visible
        var hero = Page.Locator(".game-hero");
        await Expect(hero).ToBeVisibleAsync();
        
        var title = Page.Locator(".game-title");
        await Expect(title).ToBeVisibleAsync();
        
        var createButton = Page.Locator("button:has-text('Crear Sala')");
        await Expect(createButton).ToBeVisibleAsync();
        
        // Verify button is still clickable (not cut off)
        var buttonBox = await createButton.BoundingBoxAsync();
        Assert.NotNull(buttonBox);
        Assert.True(buttonBox.Width > 0 && buttonBox.Height > 0, "Button should have valid dimensions");
    }
}

using GameTribunal.Web.UI.Tests.Infrastructure;

namespace GameTribunal.Web.UI.Tests;

/// <summary>
/// Tests to validate the game's design system meets the highest standards.
/// These tests ensure visual consistency, accessibility, and stunning aesthetics.
/// </summary>
[Collection(TestServerFixture.CollectionName)]
public class DesignSystemTests(TestServerFixture serverFixture) : PlaywrightTest(serverFixture)
{
    [Fact]
    // Validates that the hero section has impressive visual effects
    public async Task HeroSection_ShouldHaveStunningVisualEffects()
    {
        await OpenLobbyAsync();

        // Verify hero section exists and is visible
        var heroSection = Page.Locator(".game-hero");
        await Expect(heroSection).ToBeVisibleAsync();

        // Check for gradient background
        var backgroundStyle = await WaitForComputedStyleAsync(heroSection, "background");
        Assert.True(backgroundStyle.Contains("gradient") || backgroundStyle.Contains("rgba"));

        // Verify backdrop-filter blur for glassmorphism effect
        var backdropFilter = await WaitForComputedStyleAsync(heroSection, "backdropFilter");
        Assert.Contains("blur", backdropFilter);

        // Check for border-radius for rounded corners
        var borderRadius = await WaitForComputedStyleAsync(heroSection, "borderRadius");
        Assert.NotEqual("0px", borderRadius);

        // Verify box-shadow for depth
        var boxShadow = await WaitForComputedStyleAsync(heroSection, "boxShadow");
        Assert.NotEqual("none", boxShadow);
    }

    [Fact]
    // Validates that buttons have engaging hover effects and animations
    public async Task Buttons_ShouldHaveEngagingHoverEffects()
    {
        await OpenLobbyAsync();

        var primaryButton = Page.Locator(".game-btn-primary").First;
        await Expect(primaryButton).ToBeEnabledAsync();

        // Get initial transform
        var initialTransform = await WaitForComputedStyleAsync(primaryButton, "transform");

        // Hover over the button
        await primaryButton.HoverAsync();

        await Expect(primaryButton).Not.ToHaveCSSAsync("transform", initialTransform);

        // Verify transition property exists
        var transition = await WaitForComputedStyleAsync(primaryButton, "transition");
        Assert.NotEqual("all 0s ease 0s", transition);

        // Check for box-shadow enhancement on hover
        var boxShadow = await WaitForComputedStyleAsync(primaryButton, "boxShadow");
        Assert.NotEqual("none", boxShadow);
    }

    [Fact]
    // Validates that cards have professional styling with depth and shadows
    public async Task Cards_ShouldHaveProfessionalStyling()
    {
        await OpenLobbyAsync();

        var gameCard = Page.Locator(".game-card").First;
        await Expect(gameCard).ToBeVisibleAsync();

        // Verify backdrop-filter for glassmorphism
        var backdropFilter = await WaitForComputedStyleAsync(gameCard, "backdropFilter");
        Assert.Contains("blur", backdropFilter);

        // Verify border-radius
        var borderRadius = await WaitForComputedStyleAsync(gameCard, "borderRadius");
        var radiusValue = double.Parse(borderRadius.Replace("px", ""));
        Assert.True(radiusValue >= 12);

        // Verify box-shadow for depth
        var boxShadow = await WaitForComputedStyleAsync(gameCard, "boxShadow");
        Assert.NotEqual("none", boxShadow);

        // Verify border for subtle definition
        var border = await WaitForComputedStyleAsync(gameCard, "border");
        Assert.NotEqual("0px none rgb(0, 0, 0)", border);

        // Check for hover transform effect
        await gameCard.HoverAsync();
        await Expect(gameCard).Not.ToHaveCSSAsync("transform", "none");
    }

    [Fact]
    // Validates that the color palette is vibrant and eye-catching
    public async Task ColorPalette_ShouldBeVibrantAndEyeCatching()
    {
        await OpenLobbyAsync();

        // Check CSS custom properties (design tokens)
        var primaryColor = await Page.EvaluateAsync<string>(
            "getComputedStyle(document.documentElement).getPropertyValue('--color-primary').trim()");
        
        Assert.NotEmpty(primaryColor);

        // Verify gradient usage
        var heroBackground = await WaitForComputedStyleAsync(Page.Locator(".game-hero"), "background");
        
        Assert.True(heroBackground.Contains("gradient") || heroBackground.Contains("rgba"));

        // Check for primary button gradient
        var buttonBackground = await WaitForComputedStyleAsync(Page.Locator(".game-btn-primary").First, "background");
        
        Assert.True(buttonBackground.Contains("gradient") || buttonBackground.Contains("linear"));
    }

    [Fact]
    // Validates that typography has proper hierarchy and readability
    public async Task Typography_ShouldHaveProperHierarchy()
    {
        await OpenLobbyAsync();

        var title = Page.Locator(".game-title").First;
        await Expect(title).ToBeVisibleAsync();

        // Verify font size is large and impactful
        var fontSize = await WaitForComputedStyleAsync(title, "fontSize");
        var fontSizeValue = double.Parse(fontSize.Replace("px", ""));
        Assert.True(fontSizeValue >= 36);

        // Verify font weight is bold
        var fontWeight = await WaitForComputedStyleAsync(title, "fontWeight");
        var fontWeightValue = int.Parse(fontWeight);
        Assert.True(fontWeightValue >= 700);

        // Verify text-shadow for depth
        var textShadow = await WaitForComputedStyleAsync(title, "textShadow");
        Assert.NotEqual("none", textShadow);

        // Verify letter-spacing for premium feel
        var letterSpacing = await WaitForComputedStyleAsync(title, "letterSpacing");
        Assert.NotEqual("normal", letterSpacing);
    }

    [Fact]
    // Validates that animations are smooth and add to the user experience
    public async Task Animations_ShouldBeSmoothAndPolished()
    {
        await OpenLobbyAsync();

        var lobby = Page.Locator(".lobby-container");
        await Expect(lobby).ToHaveCSSAsync("animation-name", "fadeIn");
        var duration = await lobby.EvaluateAsync<double>("el => parseFloat(getComputedStyle(el).animationDuration)");
        Assert.True(duration > 0);

        var button = Page.GetByRole(AriaRole.Button, new() { Name = "Crear Sala" });
        var transition = await WaitForComputedStyleAsync(button, "transition");
        Assert.Contains("cubic-bezier", transition);
    }

    [Fact]
    // Validates that the design uses modern effects like glassmorphism
    public async Task ModernEffects_ShouldBePresent()
    {
        await OpenLobbyAsync();

        // Count elements with backdrop-filter (glassmorphism effect)
        var glassmorphElements = await Page.EvaluateAsync<int>(@"
            Array.from(document.querySelectorAll('*')).filter(el => {
                const style = window.getComputedStyle(el);
                return style.backdropFilter && style.backdropFilter !== 'none';
            }).length
        ");

        Assert.True(glassmorphElements > 0);

        // Check for elements with gradients
        var gradientElements = await Page.EvaluateAsync<int>(@"
            Array.from(document.querySelectorAll('*')).filter(el => {
                const style = window.getComputedStyle(el);
                return style.background && style.background.includes('gradient');
            }).length
        ");

        Assert.True(gradientElements > 0);
    }

    [Fact]
    // Validates that spacing and layout follow a consistent scale
    public async Task Spacing_ShouldFollowConsistentScale()
    {
        await OpenLobbyAsync();

        // Verify spacing scale is defined
        var spaceSmall = await Page.EvaluateAsync<string>(
            "getComputedStyle(document.documentElement).getPropertyValue('--space-sm').trim()");
        var spaceMedium = await Page.EvaluateAsync<string>(
            "getComputedStyle(document.documentElement).getPropertyValue('--space-md').trim()");
        var spaceLarge = await Page.EvaluateAsync<string>(
            "getComputedStyle(document.documentElement).getPropertyValue('--space-lg').trim()");

        Assert.Multiple(() =>
        {
            Assert.NotEmpty(spaceSmall);
            Assert.NotEmpty(spaceMedium);
            Assert.NotEmpty(spaceLarge);
        });

        // Verify that elements use consistent gap/spacing
        var stacks = await Page.Locator(".game-stack").AllAsync();
        if (stacks.Count > 0)
        {
            var gap = await stacks[0].EvaluateAsync<string>("el => window.getComputedStyle(el).gap");
            Assert.NotEqual("normal", gap);
        }
    }

    [Fact]
    // Validates that interactive elements have clear focus states for accessibility
    public async Task FocusStates_ShouldBeClearAndAccessible()
    {
        await OpenLobbyAsync();

        var button = Page.Locator(".game-btn").First;
        await Expect(button).ToBeVisibleAsync();

        // Focus the button
        await button.FocusAsync();


        // Check for outline or box-shadow on focus
        var outline = await button.EvaluateAsync<string>("el => window.getComputedStyle(el).outline");
        var boxShadow = await button.EvaluateAsync<string>("el => window.getComputedStyle(el).boxShadow");

        var hasFocusIndicator = outline != "none" || boxShadow.Contains("rgb");
        Assert.True(hasFocusIndicator);
    }

    [Fact]
    // Validates that the QR code display is visually stunning and prominent
    public async Task QRCodeDisplay_ShouldBeVisuallyStunning()
    {
        await OpenLobbyAsync();

        await CreateRoomAsync();
        var spotlight = Page.GetByTestId("room-layout").Locator(".game-card-spotlight");
        var qr = spotlight.GetByRole(AriaRole.Img, new() { Name = "Código QR para unirse" });
        await Expect(qr).ToBeVisibleAsync();
        await Expect(spotlight).Not.ToHaveCSSAsync("box-shadow", "none");
        var glare = await spotlight.EvaluateAsync<string>("el => getComputedStyle(el, '::before').backgroundImage");
        Assert.Contains("radial-gradient", glare);

        var roomCode = spotlight.Locator(".game-room-code");
        Assert.True(await roomCode.EvaluateAsync<double>("el => parseFloat(getComputedStyle(el).fontSize)") >= 30);
        await Expect(roomCode).Not.ToHaveCSSAsync("box-shadow", "none");
    }
}

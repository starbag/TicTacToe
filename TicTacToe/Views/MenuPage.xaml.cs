using TicTacToe.Services;

namespace TicTacToe.Views;


public partial class MenuPage : ContentPage
{
    private string _currentTheme = "Frost";
    private bool _senderIsBusy;
    private bool _isChangingTheme;
    private bool _introPlayed;
    private bool _introSkipped;
    private readonly AudioService _audioService;

    public MenuPage(AudioService audioService)
    {
        InitializeComponent();

        _audioService = audioService;

        _currentTheme = Preferences.Get("MenuTheme", "Frost");

        ThemePicker.SelectedIndex = _currentTheme switch
        {
            "Miami" => 0,
            "Autumn" => 2,
            "Spring" => 3,
            _ => 1
        };

        ApplyTheme(_currentTheme);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_introPlayed)
        {
            _introPlayed = true;
            await PlayIntroAsync();
            return;
        }

        Opacity = 0;
        await this.FadeTo(1, 300, Easing.CubicOut);
    }


    private async Task PlayIntroAsync()
    {
        _introSkipped = false;

        await _audioService.PlayRandomAsync("Intro");

        IntroOverlay.IsVisible = true;
        IntroOverlay.Opacity = 1;

        IntroX.Opacity = 0;
        IntroO.Opacity = 0;
        IntroTitle.Opacity = 0;
        IntroSubtitle.Opacity = 0;
        IntroLine.Opacity = 0;
        SkipIntroButton.Opacity = 0;

        IntroX.TranslationX = -160;
        IntroO.TranslationX = 160;
        IntroX.Scale = 0.5;
        IntroO.Scale = 0.5;

        IntroTitle.TranslationY = 35;
        IntroTitle.Scale = 0.85;
        IntroSubtitle.TranslationY = 20;

        IntroGlowLeft.Scale = 0.5;
        IntroGlowRight.Scale = 0.5;
        IntroGlowCenter.Scale = 0.3;

        await SkipIntroButton.FadeTo(1, 500, Easing.CubicOut);

        if (_introSkipped) return;

        await Task.Delay(700);

        if (_introSkipped) return;

        await Task.WhenAll(
            IntroGlowLeft.ScaleTo(1.5, 1800, Easing.CubicOut),
            IntroGlowRight.ScaleTo(1.5, 1800, Easing.CubicOut),
            IntroGlowCenter.ScaleTo(1.8, 1800, Easing.CubicOut),
            IntroX.FadeTo(1, 1200, Easing.CubicOut),
            IntroX.TranslateTo(0, 0, 1200, Easing.CubicOut),
            IntroX.ScaleTo(1, 1200, Easing.CubicOut),
            IntroO.FadeTo(1, 1200, Easing.CubicOut),
            IntroO.TranslateTo(0, 0, 1200, Easing.CubicOut),
            IntroO.ScaleTo(1, 1200, Easing.CubicOut)
        );

        if (_introSkipped) return;

        await Task.Delay(700);

        if (_introSkipped) return;

        await Task.WhenAll(
            IntroTitle.FadeTo(1, 1000, Easing.CubicOut),
            IntroTitle.TranslateTo(0, 0, 1000, Easing.CubicOut),
            IntroTitle.ScaleTo(1, 1000, Easing.CubicOut),
            IntroLine.FadeTo(1, 900, Easing.CubicOut)
        );

        if (_introSkipped) return;

        await Task.Delay(700);

        if (_introSkipped) return;

        await Task.WhenAll(
            IntroSubtitle.FadeTo(1, 900, Easing.CubicOut),
            IntroSubtitle.TranslateTo(0, 0, 900, Easing.CubicOut)
        );

        if (_introSkipped) return;

        await Task.Delay(2200);

        if (_introSkipped) return;

        await FinishIntroAsync();
    }


    private async void OnSkipIntroClicked(object? sender, EventArgs e)
    {
        if (!IntroOverlay.IsVisible)
            return;

        _introSkipped = true;
        await FinishIntroAsync();
    }

    private async Task FinishIntroAsync()
    {
        await IntroOverlay.FadeTo(0, 350, Easing.CubicIn);
        IntroOverlay.IsVisible = false;
        IntroOverlay.Opacity = 1;

        Opacity = 0;
        await this.FadeTo(1, 350, Easing.CubicOut);
    }

    private async void OnEasyClicked(object? sender, EventArgs e)
    {
        await StartGameAsync("Easy");
    }

    private async void OnHardClicked(object? sender, EventArgs e)
    {
        await StartGameAsync("Hard");
    }

    private async void OnHardcoreClicked(object? sender, EventArgs e)
    {
        await StartGameAsync("Hardcore");
    }

    private async Task StartGameAsync(string difficulty)
    {
        if (_senderIsBusy)
            return;

        _senderIsBusy = true;

        try
        {
            await this.FadeTo(0, 180, Easing.CubicIn);

            var gamePage = new GamePage(difficulty, _audioService)
            {
                Opacity = 0
            };

            await Navigation.PushAsync(gamePage, false);
            await gamePage.FadeTo(1, 350, Easing.CubicOut);
        }
        catch
        {
            Opacity = 1;
            throw;
        }
        finally
        {
            _senderIsBusy = false;
        }
    }

    private async void OnDifficultyPointerEntered(object? sender, PointerEventArgs e)
    {
        if (sender is not Button button || button.Parent is not Border border)
            return;

        border.Stroke = GetAccentColor();
        border.Background = new SolidColorBrush(GetAccentColor().WithAlpha(0.22f));

        await Task.WhenAll(
            border.ScaleTo(1.025, 150, Easing.CubicOut),
            border.TranslateTo(0, -2, 150, Easing.CubicOut)
        );
    }

    private async void OnDifficultyPointerExited(object? sender, PointerEventArgs e)
    {
        if (sender is not Button button || button.Parent is not Border border)
            return;

        await Task.WhenAll(
            border.ScaleTo(1, 150, Easing.CubicOut),
            border.TranslateTo(0, 0, 150, Easing.CubicOut)
        );

        RestoreDifficultyBorder(border);
    }

    private void RestoreDifficultyBorder(Border border)
    {
        Color accent = GetAccentColor();

        if (border == EasyBorder)
        {
            border.Stroke = accent.WithAlpha(0.65f);
            border.Background = new SolidColorBrush(accent.WithAlpha(0.07f));
        }
        else if (border == HardBorder)
        {
            border.Stroke = accent.WithAlpha(0.8f);
            border.Background = new SolidColorBrush(accent.WithAlpha(0.09f));
        }
        else
        {
            border.Stroke = accent;
            border.Background = new SolidColorBrush(accent.WithAlpha(0.13f));
        }
    }

    private async void OnThemeChanged(object? sender, EventArgs e)
    {
        if (_isChangingTheme)
            return;

        string? selected = ThemePicker.SelectedItem?.ToString();

        if (string.IsNullOrWhiteSpace(selected))
            return;

        string theme = selected.Split(' ').Last();

        if (theme == _currentTheme)
            return;

        await ChangeThemeAsync(theme);
    }

    private async Task ChangeThemeAsync(string theme)
    {
        if (_isChangingTheme)
            return;

        _isChangingTheme = true;

        try
        {
            await BackgroundGrid.FadeTo(0.55, 120, Easing.CubicIn);

            _currentTheme = theme;
            Preferences.Set("MenuTheme", theme);

            ApplyTheme(theme);

            await BackgroundGrid.FadeTo(1, 250, Easing.CubicOut);
        }
        finally
        {
            _isChangingTheme = false;
        }
    }

    private void ApplyTheme(string theme)
    {
        Color backgroundStart;
        Color backgroundMiddle;
        Color backgroundEnd;
        Color glowLeft;
        Color glowRight;
        Color accent;
        Color title;
        Color subtitle;
        Color panelBackground;

        switch (theme)
        {
            case "Miami":
                backgroundStart = Color.FromArgb("#2B0712");
                backgroundMiddle = Color.FromArgb("#8F1D2C");
                backgroundEnd = Color.FromArgb("#E85D3F");
                glowLeft = Color.FromArgb("#FF4D4D");
                glowRight = Color.FromArgb("#FFB36B");
                accent = Color.FromArgb("#FF9A76");
                title = Color.FromArgb("#FFF1E8");
                subtitle = Color.FromArgb("#FFC0A8");
                panelBackground = Color.FromArgb("#28FF6B5F");
                break;

            case "Autumn":
                backgroundStart = Color.FromArgb("#1D100B");
                backgroundMiddle = Color.FromArgb("#45251A");
                backgroundEnd = Color.FromArgb("#17100D");
                glowLeft = Color.FromArgb("#C65D25");
                glowRight = Color.FromArgb("#E9A44A");
                accent = Color.FromArgb("#E6A15F");
                title = Color.FromArgb("#FFF0D8");
                subtitle = Color.FromArgb("#DDA36F");
                panelBackground = Color.FromArgb("#25D98A4B");
                break;

            case "Spring":
                backgroundStart = Color.FromArgb("#101D19");
                backgroundMiddle = Color.FromArgb("#203B32");
                backgroundEnd = Color.FromArgb("#18202D");
                glowLeft = Color.FromArgb("#8BCF9A");
                glowRight = Color.FromArgb("#E8A6C8");
                accent = Color.FromArgb("#A5D6A7");
                title = Color.FromArgb("#E9FFEC");
                subtitle = Color.FromArgb("#A9D7B5");
                panelBackground = Color.FromArgb("#25A5D6A7");
                break;

            default:
                backgroundStart = Color.FromArgb("#07111F");
                backgroundMiddle = Color.FromArgb("#10263D");
                backgroundEnd = Color.FromArgb("#080F1D");
                glowLeft = Color.FromArgb("#183F78");
                glowRight = Color.FromArgb("#267DA5");
                accent = Color.FromArgb("#8BE9FF");
                title = Color.FromArgb("#EAF8FF");
                subtitle = Color.FromArgb("#78A9C8");
                panelBackground = Color.FromArgb("#1BFFFFFF");
                break;
        }

        BackgroundGrid.Background = new LinearGradientBrush(
            new GradientStopCollection
            {
                new(backgroundStart, 0),
                new(backgroundMiddle, 0.5f),
                new(backgroundEnd, 1)
            },
            new Point(0, 0),
            new Point(1, 1));

        GlowLeft.Fill = new SolidColorBrush(glowLeft);
        GlowRight.Fill = new SolidColorBrush(glowRight);

        IntroGlowLeft.Fill = new SolidColorBrush(glowLeft);
        IntroGlowRight.Fill = new SolidColorBrush(glowRight);
        IntroGlowCenter.Fill = new SolidColorBrush(accent);

        IntroX.TextColor = accent;
        IntroO.TextColor = glowRight;
        IntroTitle.TextColor = title;
        IntroSubtitle.TextColor = subtitle;
        IntroLine.Color = accent;

        AccentLine.Color = accent;

        TitleLabel.TextColor = title;
        SubtitleLabel.TextColor = subtitle;

        EasyBorder.Stroke = accent.WithAlpha(0.65f);
        HardBorder.Stroke = accent.WithAlpha(0.8f);
        HardcoreBorder.Stroke = accent;

        EasyBorder.Background = new SolidColorBrush(panelBackground);
        HardBorder.Background = new SolidColorBrush(panelBackground);
        HardcoreBorder.Background = new SolidColorBrush(panelBackground);

        ThemeBorder.Stroke = accent.WithAlpha(0.7f);
        ThemeBorder.Background = new SolidColorBrush(accent.WithAlpha(0.08f));

        RestoreDifficultyBorder(EasyBorder);
        RestoreDifficultyBorder(HardBorder);
        RestoreDifficultyBorder(HardcoreBorder);
    }

    private Color GetAccentColor()
    {
        return _currentTheme switch
        {
            "Miami" => Color.FromArgb("#FF9A76"),
            "Autumn" => Color.FromArgb("#E6A15F"),
            "Spring" => Color.FromArgb("#A5D6A7"),
            _ => Color.FromArgb("#8BE9FF")
        };
    }
}

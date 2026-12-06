
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Layouts;
using TicTacToe.Services;
using TicTacToe.ViewModels;

namespace TicTacToe.Views;

public partial class GamePage : ContentPage
{
    private readonly GameViewModel _viewModel;
    private readonly AudioService _audioService;
    private readonly Button[] _buttons;
    private readonly Grid _effectLayer = new();
    private readonly AbsoluteLayout _particleLayer = new();
    private readonly Label _effectTitle = new();
    private readonly Label _effectSubtitle = new();
    private readonly Random _random = new();

    private ThemePalette _theme = Frost;
    private bool _resultEffectShown;

    private sealed record ThemePalette(
        Color BackgroundStart,
        Color BackgroundMiddle,
        Color BackgroundEnd,
        Color Glow,
        Color Accent,
        Color Text,
        Color SecondaryText,
        Color BoardBackground,
        Color EmptyCell,
        Color XColor,
        Color OColor,
        Color XBackground,
        Color OBackground,
        Color StatusBackground,
        Color Overlay,
        Color Victory,
        Color Defeat,
        Color Draw);

    private static readonly ThemePalette Frost = new(
        Color.FromArgb("#07111F"),
        Color.FromArgb("#10263D"),
        Color.FromArgb("#080F1D"),
        Color.FromArgb("#1B6C9C"),
        Color.FromArgb("#8BE9FF"),
        Color.FromArgb("#EAF8FF"),
        Color.FromArgb("#78BBD9"),
        Color.FromArgb("#20FFFFFF"),
        Color.FromArgb("#252B40"),
        Color.FromArgb("#8BE9FF"),
        Color.FromArgb("#F0A5E8"),
        Color.FromArgb("#253F5B"),
        Color.FromArgb("#422B4B"),
        Color.FromArgb("#1BFFFFFF"),
        Color.FromArgb("#E6081020"),
        Color.FromArgb("#FFE88A"),
        Color.FromArgb("#A9B8C8"),
        Color.FromArgb("#8BE9FF"));

    private static readonly ThemePalette Miami = new(
        Color.FromArgb("#2B0712"),
        Color.FromArgb("#8F1D2C"),
        Color.FromArgb("#E85D3F"),
        Color.FromArgb("#FF6B4A"),
        Color.FromArgb("#FF9A76"),
        Color.FromArgb("#FFF1E8"),
        Color.FromArgb("#F7B9A5"),
        Color.FromArgb("#38202A"),
        Color.FromArgb("#47232B"),
        Color.FromArgb("#FFD166"),
        Color.FromArgb("#FF8A80"),
        Color.FromArgb("#59402F"),
        Color.FromArgb("#54252D"),
        Color.FromArgb("#42202A"),
        Color.FromArgb("#E62B0712"),
        Color.FromArgb("#FFE29A"),
        Color.FromArgb("#E8A6A0"),
        Color.FromArgb("#FFB07C"));

    private static readonly ThemePalette Autumn = new(
        Color.FromArgb("#1D100B"),
        Color.FromArgb("#45251A"),
        Color.FromArgb("#17100D"),
        Color.FromArgb("#C65D25"),
        Color.FromArgb("#E6A15F"),
        Color.FromArgb("#FFF0D8"),
        Color.FromArgb("#DDA36F"),
        Color.FromArgb("#33251D"),
        Color.FromArgb("#38271F"),
        Color.FromArgb("#FFD08A"),
        Color.FromArgb("#E58A62"),
        Color.FromArgb("#4A3525"),
        Color.FromArgb("#4B2925"),
        Color.FromArgb("#302018"),
        Color.FromArgb("#E61D100B"),
        Color.FromArgb("#FFE08A"),
        Color.FromArgb("#C99A7B"),
        Color.FromArgb("#E6A15F"));

    private static readonly ThemePalette Spring = new(
        Color.FromArgb("#101D19"),
        Color.FromArgb("#203B32"),
        Color.FromArgb("#18202D"),
        Color.FromArgb("#8BCF9A"),
        Color.FromArgb("#A5D6A7"),
        Color.FromArgb("#E9FFEC"),
        Color.FromArgb("#A9D7B5"),
        Color.FromArgb("#203A32"),
        Color.FromArgb("#293B35"),
        Color.FromArgb("#B7E3B8"),
        Color.FromArgb("#E8A6C8"),
        Color.FromArgb("#294B3A"),
        Color.FromArgb("#493044"),
        Color.FromArgb("#24352D"),
        Color.FromArgb("#E6101D19"),
        Color.FromArgb("#F5D98B"),
        Color.FromArgb("#B6C9B9"),
        Color.FromArgb("#A5D6A7"));

    public GamePage(string difficulty, AudioService audioService)
    {
        InitializeComponent();

        _audioService = audioService;

        _viewModel = new GameViewModel(difficulty);

        BindingContext = _viewModel;
        DifficultyLabel.Text = $"{difficulty.ToUpperInvariant()} MODE";

        _buttons = new Button[]
        {
            Cell00, Cell01, Cell02,
            Cell10, Cell11, Cell12,
            Cell20, Cell21, Cell22
        };

        string selectedTheme = Preferences.Get("MenuTheme", "Frost");

        _theme = selectedTheme switch
        {
            "Miami" => Miami,
            "Autumn" => Autumn,
            "Spring" => Spring,
            _ => Frost
        };

        ApplyTheme();
        AddAmbientGlows();
        RootGrid.Children.Add(CreateEffectLayer());

        RefreshBoard();
    }

    private void ApplyTheme()
    {
        RootGrid.Background = new LinearGradientBrush(
            new GradientStopCollection
            {
            new(_theme.BackgroundStart, 0),
            new(_theme.BackgroundMiddle, 0.5f),
            new(_theme.BackgroundEnd, 1)
            },
            new Point(0, 0),
            new Point(1, 1));

        GameGlow.Fill = _theme.Glow;

        GameTitleLabel.TextColor = _theme.Text;
        DifficultyLabel.TextColor = _theme.SecondaryText;

        StatusBorder.Background = new SolidColorBrush(_theme.StatusBackground);
        StatusBorder.Stroke = _theme.Accent;
        StatusLabel.TextColor = _theme.Text;

        BoardBorder.Background = new SolidColorBrush(_theme.BoardBackground);
        BoardBorder.Stroke = _theme.Accent;

        PlayerXBorder.Background = new SolidColorBrush(_theme.XBackground);
        PlayerXBorder.Stroke = _theme.XColor;

        PlayerOBorder.Background = new SolidColorBrush(_theme.OBackground);
        PlayerOBorder.Stroke = _theme.OColor;

        NewGameButton.BackgroundColor = _theme.Accent.WithAlpha(0.35f);
        NewGameButton.BorderColor = _theme.Accent;
        NewGameButton.TextColor = _theme.Text;

        HistoryButton.BackgroundColor = _theme.StatusBackground;
        HistoryButton.BorderColor = _theme.Accent.WithAlpha(0.65f);
        HistoryButton.TextColor = _theme.SecondaryText;

        MainMenuButton.BackgroundColor = _theme.StatusBackground;
        MainMenuButton.BorderColor = _theme.Accent.WithAlpha(0.5f);
        MainMenuButton.TextColor = _theme.SecondaryText;

        foreach (Button button in _buttons)
        {
            button.BackgroundColor = _theme.EmptyCell;
            button.BorderColor = _theme.Accent.WithAlpha(0.55f);
            button.TextColor = _theme.SecondaryText;
        }
    }

    private async void OnCellClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || !button.IsEnabled)
            return;

        string[] coordinates = button.AutomationId.Split(',');

        int row = int.Parse(coordinates[0]);
        int col = int.Parse(coordinates[1]);

        if (!_viewModel.MakePlayerMove(row, col))
            return;

        HapticFeedback.Default.Perform(HapticFeedbackType.Click);

        await AnimateCellAsync(button);

        RefreshBoard();

        if (_viewModel.IsGameOver)
        {
            await FinishGameAsync();
            return;
        }

        if (_viewModel.IsThinking)
        {
            await _viewModel.MakeAIMoveAsync();

            RefreshBoard();

            if (_viewModel.IsGameOver)
                await FinishGameAsync();
            else
                HapticFeedback.Default.Perform(HapticFeedbackType.Click);
        }
    }

    private async Task AnimateCellAsync(Button button)
    {
        button.Scale = 0.65;
        button.Opacity = 0.4;

        await Task.WhenAll(
            button.ScaleTo(1, 220, Easing.SpringOut),
            button.FadeTo(1, 180)
        );
    }

    private async Task FinishGameAsync()
    {
        await _viewModel.SaveFinishedGameAsync();
        RefreshBoard();

        string category = _viewModel.Winner switch
        {
            'X' => "Victory",
            'O' => "Defeat",
            _ => "Draw"
        };

        await _audioService.PlayRandomAsync(category);

        await ShowResultEffectAsync();
    }

    private async void OnNewGameClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsThinking)
            return;

        HapticFeedback.Default.Perform(HapticFeedbackType.Click);

        await NewGameButton.ScaleTo(0.94, 70);
        await NewGameButton.ScaleTo(1, 120);

        _resultEffectShown = false;
        _viewModel.NewGame();

        await GameBoard.FadeTo(0.25, 100);

        RefreshBoard();

        foreach (Button button in _buttons)
        {
            button.Scale = 0.85;
            button.Opacity = 0.5;
        }

        await GameBoard.FadeTo(1, 180);

        List<Task> animations = new();

        foreach (Button button in _buttons)
        {
            animations.Add(Task.WhenAll(
                button.ScaleTo(1, 250, Easing.SpringOut),
                button.FadeTo(1, 220)
            ));
        }

        await Task.WhenAll(animations);
    }

    private async void OnHistoryClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsThinking)
            return;

        await Navigation.PushAsync(new HistoryPage());
    }

    private async void OnMainMenuClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsThinking)
            return;

        if (Navigation.NavigationStack.Count > 1)
            await Navigation.PopToRootAsync();
    }

    private void RefreshBoard()
    {
        if (_viewModel.IsThinking)
        {
            StatusLabel.Text = "AI THINKING";
        }
        else if (_viewModel.IsGameOver)
        {
            StatusLabel.Text = _viewModel.Winner switch
            {
                'X' => "YOU WON!",
                'O' => "AI WON!",
                _ => "IT'S A DRAW!"
            };
        }
        else
        {
            StatusLabel.Text = "YOUR TURN";
        }

        for (int i = 0; i < _buttons.Length; i++)
        {
            int row = i / 3;
            int col = i % 3;

            char cell = _viewModel.GetCell(row, col);
            Button button = _buttons[i];

            button.Text = cell == '\0' ? "" : cell.ToString();

            button.TextColor = cell switch
            {
                'X' => _theme.XColor,
                'O' => _theme.OColor,
                _ => _theme.SecondaryText
            };

            button.BackgroundColor = cell switch
            {
                'X' => _theme.XBackground,
                'O' => _theme.OBackground,
                _ => _theme.EmptyCell
            };

            button.BorderColor = cell switch
            {
                'X' => _theme.XColor,
                'O' => _theme.OColor,
                _ => _theme.Accent.WithAlpha(0.55f)
            };

            button.BorderWidth = 1;
            button.CornerRadius = 16;
            button.FontSize = 48;
            button.FontAttributes = FontAttributes.Bold;

            button.IsEnabled = cell == '\0'
                && !_viewModel.IsThinking
                && !_viewModel.IsGameOver;
        }

        NewGameButton.IsEnabled = !_viewModel.IsThinking;
    }

    private Grid CreateEffectLayer()
    {
        _effectLayer.BackgroundColor = _theme.Overlay;
        _effectLayer.IsVisible = false;
        _effectLayer.Opacity = 0;

        _particleLayer.InputTransparent = true;
        _particleLayer.HorizontalOptions = LayoutOptions.Fill;
        _particleLayer.VerticalOptions = LayoutOptions.Fill;

        _effectTitle.FontSize = 43;
        _effectTitle.FontAttributes = FontAttributes.Bold;
        _effectTitle.HorizontalOptions = LayoutOptions.Center;
        _effectTitle.VerticalOptions = LayoutOptions.Center;
        _effectTitle.HorizontalTextAlignment = TextAlignment.Center;
        _effectTitle.TextColor = _theme.Victory;
        _effectTitle.Margin = new Thickness(18, 0);

        _effectSubtitle.FontSize = 13;
        _effectSubtitle.CharacterSpacing = 3;
        _effectSubtitle.TextColor = _theme.Text;
        _effectSubtitle.HorizontalOptions = LayoutOptions.Center;
        _effectSubtitle.VerticalOptions = LayoutOptions.Center;
        _effectSubtitle.HorizontalTextAlignment = TextAlignment.Center;
        _effectSubtitle.Margin = new Thickness(20, 85, 20, 0);

        _effectLayer.Children.Add(_particleLayer);
        _effectLayer.Children.Add(_effectTitle);
        _effectLayer.Children.Add(_effectSubtitle);

        return _effectLayer;
    }

    private async Task ShowResultEffectAsync()
    {
        if (_resultEffectShown)
            return;

        _resultEffectShown = true;

        bool won = _viewModel.Winner == 'X';
        bool lost = _viewModel.Winner == 'O';

        string[] victoryMessages =
        {
            "VICTORY!",
            "LEGENDARY!",
            "UNSTOPPABLE!",
            "CHAMPION!"
        };

        string[] defeatMessages =
        {
            "DEFEAT...",
            "GAME OVER",
            "NOT THIS TIME..."
        };

        string[] victorySubtitles =
        {
            "YOU CONQUERED THE BOARD",
            "A PERFECT PERFORMANCE",
            "THE CROWN IS YOURS",
            "ABSOLUTE DOMINATION"
        };

        string[] defeatSubtitles =
        {
            "THE AI WAS STRONGER",
            "TIME TO TRY AGAIN",
            "YOUR REVENGE STARTS NOW"
        };

        string[] victoryEmojis =
        {
            "🎉", "🎊", "✨", "⭐", "🏆", "💎"
        };

        string[] defeatEmojis =
        {
            "💧", "💔", "🥀", "😢", "🌧️"
        };

        string[] drawEmojis =
        {
            "⭐", "✨", "⚡", "🌟"
        };

        _effectTitle.Text = won
            ? victoryMessages[_random.Next(victoryMessages.Length)]
            : lost
                ? defeatMessages[_random.Next(defeatMessages.Length)]
                : "DRAW!";

        _effectSubtitle.Text = won
            ? victorySubtitles[_random.Next(victorySubtitles.Length)]
            : lost
                ? defeatSubtitles[_random.Next(defeatSubtitles.Length)]
                : "NEITHER PLAYER BACKED DOWN";

        _effectTitle.TextColor = won
            ? _theme.Victory
            : lost
                ? _theme.Defeat
                : _theme.Draw;

        _effectSubtitle.TextColor = _theme.Text;

        _effectLayer.BackgroundColor = _theme.Overlay;
        _effectTitle.Scale = 0.2;
        _effectTitle.Rotation = _random.Next(-7, 8);
        _effectTitle.Opacity = 1;

        _effectSubtitle.Opacity = 0;
        _effectSubtitle.TranslationY = 20;

        _particleLayer.Children.Clear();
        _effectLayer.IsVisible = true;

        await Task.Delay(50);
        await _effectLayer.FadeTo(1, 250);

        await Task.WhenAll(
            _effectTitle.ScaleTo(1.15, 450, Easing.SpringOut),
            _effectSubtitle.FadeTo(1, 500),
            _effectSubtitle.TranslateTo(0, 0, 500, Easing.CubicOut)
        );

        await _effectTitle.ScaleTo(1, 160);

        int particleCount = won ? 55 : lost ? 30 : 35;

        string[] emojis = won
            ? victoryEmojis
            : lost
                ? defeatEmojis
                : drawEmojis;

        List<Task> animations = new();

        for (int i = 0; i < particleCount; i++)
        {
            Label particle = new()
            {
                Text = emojis[_random.Next(emojis.Length)],
                FontSize = _random.Next(18, 39),
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            double x = _random.Next(0, Math.Max(1, (int)_effectLayer.Width - 40));
            double y = _random.Next(-100, Math.Max(1, (int)_effectLayer.Height));

            AbsoluteLayout.SetLayoutBounds(
                particle,
                new Rect(x, y, 40, 40));

            AbsoluteLayout.SetLayoutFlags(
                particle,
                AbsoluteLayoutFlags.None);

            _particleLayer.Children.Add(particle);

            animations.Add(AnimateParticleAsync(particle));
        }

        await Task.WhenAll(animations);

        await Task.Delay(650);
        await _effectLayer.FadeTo(0, 450);

        _effectLayer.IsVisible = false;
        _particleLayer.Children.Clear();
    }

    private async Task AnimateParticleAsync(Label particle)
    {
        await Task.Delay(_random.Next(0, 650));

        double distance = _random.Next(250, 750);
        double rotation = _random.Next(-360, 361);
        uint duration = (uint)_random.Next(1300, 2700);

        await Task.WhenAll(
            particle.TranslateTo(0, distance, duration, Easing.CubicIn),
            particle.RotateTo(rotation, duration),
            particle.FadeTo(0, duration)
        );
    }

    private void AddAmbientGlows()
    {
        Ellipse[] glows =
        {
        new()
        {
            WidthRequest = 340,
            HeightRequest = 340,
            Fill = _theme.Glow.WithAlpha(0.13f),
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Start,
            Margin = new Thickness(-180, 120, 0, 0),
            InputTransparent = true
        },
        new()
        {
            WidthRequest = 300,
            HeightRequest = 300,
            Fill = _theme.Accent.WithAlpha(0.10f),
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.Center,
            Margin = new Thickness(0, 0, -170, 0),
            InputTransparent = true
        },
        new()
        {
            WidthRequest = 260,
            HeightRequest = 260,
            Fill = _theme.OColor.WithAlpha(0.09f),
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.End,
            Margin = new Thickness(-130, 0, 0, -130),
            InputTransparent = true
        },
        new()
        {
            WidthRequest = 220,
            HeightRequest = 220,
            Fill = _theme.XColor.WithAlpha(0.08f),
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.End,
            Margin = new Thickness(0, 0, -100, -100),
            InputTransparent = true
        }
    };

        foreach (Ellipse glow in glows)
            RootGrid.Children.Insert(RootGrid.Children.Count - 1, glow);
    }
}

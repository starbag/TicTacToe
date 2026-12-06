
using Microsoft.Maui.Devices;
using Microsoft.Maui.Layouts;
using TicTacToe.ViewModels;

namespace TicTacToe.Views;

public partial class GamePage : ContentPage
{
    private readonly GameViewModel _viewModel;
    private readonly Button[] _buttons;
    private readonly Grid _effectLayer = new();
    private readonly AbsoluteLayout _particleLayer = new();
    private readonly Label _effectTitle = new();
    private readonly Label _effectSubtitle = new();
    private readonly Random _random = new();

    private bool _resultEffectShown;

    public GamePage(string difficulty)
    {
        InitializeComponent();

        _viewModel = new GameViewModel(difficulty);
        BindingContext = _viewModel;

        _buttons = new Button[]
        {
            Cell00, Cell01, Cell02,
            Cell10, Cell11, Cell12,
            Cell20, Cell21, Cell22
        };

        RootGrid.Children.Add(CreateEffectLayer());

        RefreshBoard();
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

        await Navigation.PopToRootAsync();
    }

    private void RefreshBoard()
    {
        for (int i = 0; i < _buttons.Length; i++)
        {
            int row = i / 3;
            int col = i % 3;

            char cell = _viewModel.GetCell(row, col);
            Button button = _buttons[i];

            button.Text = cell == '\0' ? "" : cell.ToString();

            button.TextColor = cell switch
            {
                'X' => Color.FromArgb("#8BE9FF"),
                'O' => Color.FromArgb("#F0A5E8"),
                _ => Color.FromArgb("#94A3B8")
            };

            button.BackgroundColor = cell switch
            {
                'X' => Color.FromArgb("#253F5B"),
                'O' => Color.FromArgb("#422B4B"),
                _ => Color.FromArgb("#252FFFFFF")
            };

            button.BorderColor = cell switch
            {
                'X' => Color.FromArgb("#65C9F5"),
                'O' => Color.FromArgb("#D68BCB"),
                _ => Color.FromArgb("#558FC5E8")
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
        _effectLayer.BackgroundColor = Color.FromArgb("#E6081020");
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
        _effectTitle.TextColor = Colors.White;
        _effectTitle.Margin = new Thickness(18, 0);

        _effectSubtitle.FontSize = 13;
        _effectSubtitle.CharacterSpacing = 3;
        _effectSubtitle.TextColor = Color.FromArgb("#B9DDF0");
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
            "ICE COLD!",
            "CHAMPION!"
        };

        string[] defeatMessages =
        {
            "DEFEAT...",
            "GAME OVER",
            "FROZEN...",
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
            "THE COLD NEVER FORGIVES",
            "TIME TO TRY AGAIN",
            "YOUR REVENGE STARTS NOW"
        };

        string[] victoryEmojis =
        {
            "🎉", "🎊", "✨", "⭐", "🏆", "❄️", "💎"
        };

        string[] defeatEmojis =
        {
            "💧", "💔", "🥀", "😢", "🌧️", "❄️"
        };

        string[] drawEmojis =
        {
            "⭐", "✨", "⚡", "🌟", "❄️"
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
            ? Color.FromArgb("#FFE88A")
            : lost
                ? Color.FromArgb("#A9B8C8")
                : Color.FromArgb("#8BE9FF");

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
}

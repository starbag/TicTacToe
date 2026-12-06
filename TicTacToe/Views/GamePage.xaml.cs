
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
    private readonly Random _random = new();
    private bool _resultEffectShown;

    public GamePage()
    {
        InitializeComponent();

        _viewModel = new GameViewModel();
        BindingContext = _viewModel;

        _buttons = new Button[]
        {
            Cell00, Cell01, Cell02,
            Cell10, Cell11, Cell12,
            Cell20, Cell21, Cell22
        };

        var pageContent = Content;

        var root = new Grid();
        root.Children.Add(pageContent);
        root.Children.Add(CreateEffectLayer());

        Content = root;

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

        RefreshBoard();

        if (_viewModel.IsGameOver)
        {
            await _viewModel.SaveFinishedGameAsync();
            await ShowResultEffectAsync();
            return;
        }

        if (_viewModel.IsThinking)
        {
            await _viewModel.MakeAIMoveAsync();

            RefreshBoard();

            if (_viewModel.IsGameOver)
            {
                await _viewModel.SaveFinishedGameAsync();
                await ShowResultEffectAsync();
            }
        }
    }

    private async void OnNewGameClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsThinking)
            return;

        HapticFeedback.Default.Perform(HapticFeedbackType.Click);

        await NewGameButton.ScaleTo(0.95, 70);
        await NewGameButton.ScaleTo(1, 100);

        _resultEffectShown = false;
        _viewModel.NewGame();

        await GameBoard.FadeTo(0.3, 80);
        RefreshBoard();
        await GameBoard.FadeTo(1, 180);
    }

    private async void OnHistoryClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsThinking)
            return;

        await Navigation.PushAsync(new HistoryPage());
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
                'X' => Color.FromArgb("#60A5FA"),
                'O' => Color.FromArgb("#F472B6"),
                _ => Color.FromArgb("#94A3B8")
            };

            button.BackgroundColor = cell switch
            {
                'X' => Color.FromArgb("#172B49"),
                'O' => Color.FromArgb("#351D36"),
                _ => Color.FromArgb("#151E32")
            };

            button.BorderColor = Color.FromArgb("#293750");
            button.BorderWidth = 1;
            button.CornerRadius = 18;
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
        _effectLayer.InputTransparent = false;

        _particleLayer.InputTransparent = true;

        _effectTitle.FontSize = 42;
        _effectTitle.FontAttributes = FontAttributes.Bold;
        _effectTitle.HorizontalOptions = LayoutOptions.Center;
        _effectTitle.VerticalOptions = LayoutOptions.Center;
        _effectTitle.HorizontalTextAlignment = TextAlignment.Center;
        _effectTitle.VerticalTextAlignment = TextAlignment.Center;
        _effectTitle.Margin = new Thickness(20);

        _effectLayer.Children.Add(_particleLayer);
        _effectLayer.Children.Add(_effectTitle);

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
            "YOU ARE THE CHAMPION!"
        };

        string[] defeatMessages =
        {
            "DEFEAT...",
            "GAME OVER",
            "NOT THIS TIME...",
            "THE AI WINS..."
        };

        string[] victoryEmojis =
        {
            "🎉", "🎊", "✨", "⭐", "🏆", "🔥"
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

        _effectTitle.TextColor = won
            ? Color.FromArgb("#FACC15")
            : lost
                ? Color.FromArgb("#94A3B8")
                : Color.FromArgb("#60A5FA");

        _effectTitle.Scale = 0.3;
        _effectTitle.Rotation = _random.Next(-8, 9);
        _effectTitle.Opacity = 1;

        _particleLayer.Children.Clear();
        _effectLayer.IsVisible = true;

        await _effectLayer.FadeTo(1, 250);
        await _effectTitle.ScaleTo(1.2, 350, Easing.SpringOut);
        await _effectTitle.ScaleTo(1, 150);

        int particleCount = won ? 45 : lost ? 28 : 20;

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
                FontSize = _random.Next(20, 39),
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            double x = _random.Next(0, Math.Max(1, (int)Width - 40));
            double y = _random.Next(-100, Math.Max(1, (int)Height));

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

        await Task.Delay(500);
        await _effectLayer.FadeTo(0, 400);

        _effectLayer.IsVisible = false;
        _particleLayer.Children.Clear();
    }

    private async Task AnimateParticleAsync(Label particle)
    {
        await Task.Delay(_random.Next(0, 500));

        double distance = _random.Next(250, 750);
        double rotation = _random.Next(-360, 361);
        uint duration = (uint)_random.Next(1200, 2600);

        await Task.WhenAll(
            particle.TranslateTo(0, distance, duration, Easing.CubicIn),
            particle.RotateTo(rotation, duration),
            particle.FadeTo(0, duration)
        );
    }
}


using Microsoft.Maui.Devices;
using TicTacToe.ViewModels;
using TicTacToe.Views;

namespace TicTacToe.Views;

public partial class GamePage : ContentPage
{
    private readonly GameViewModel _viewModel;
    private readonly Button[] _buttons;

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
            return;
        }

        if (_viewModel.IsThinking)
        {
            await _viewModel.MakeAIMoveAsync();

            RefreshBoard();

            if (_viewModel.IsGameOver)
                await _viewModel.SaveFinishedGameAsync();
        }
    }

    private async void OnNewGameClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsThinking)
            return;

        HapticFeedback.Default.Perform(HapticFeedbackType.Click);

        await NewGameButton.ScaleTo(0.95, 70);
        await NewGameButton.ScaleTo(1, 100);

        _viewModel.NewGame();

        await GameBoard.FadeTo(0.3, 80);
        RefreshBoard();
        await GameBoard.FadeTo(1, 180);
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


    private async void OnHistoryClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsThinking)
            return;

        await Navigation.PushAsync(new HistoryPage());
    }

}

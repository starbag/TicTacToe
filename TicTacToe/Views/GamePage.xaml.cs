
using TicTacToe.ViewModels;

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
            GetButton(0, 0), GetButton(0, 1), GetButton(0, 2),
            GetButton(1, 0), GetButton(1, 1), GetButton(1, 2),
            GetButton(2, 0), GetButton(2, 1), GetButton(2, 2)
        };

        RefreshBoard();
    }

    private Button GetButton(int row, int col)
    {
        return this.FindByName<Button>($"Cell{row}{col}")!;
    }

    private void OnCellClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        string[] coordinates = button.AutomationId.Split(',');

        int row = int.Parse(coordinates[0]);
        int col = int.Parse(coordinates[1]);

        _viewModel.MakeMove(row, col);

        RefreshBoard();
    }

    private void OnNewGameClicked(object? sender, EventArgs e)
    {
        _viewModel.NewGame();
        RefreshBoard();
    }

    private void RefreshBoard()
    {
        for (int i = 0; i < _buttons.Length; i++)
        {
            int row = i / 3;
            int col = i % 3;

            char cell = _viewModel.GetCell(row, col);

            _buttons[i].Text = cell == '\0' ? "" : cell.ToString();
        }
    }
}

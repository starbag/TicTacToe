
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TicTacToe.Models;
using TicTacToe.Services;

namespace TicTacToe.ViewModels;

public class GameViewModel : INotifyPropertyChanged
{
    private readonly Game _game;
    private readonly AIService _aiService;

    private string _status = "Your turn (X)";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            OnPropertyChanged();
        }
    }

    public GameViewModel()
    {
        _game = new Game();
        _aiService = new AIService();
    }

    public void MakeMove(int row, int col)
    {
        if (!_game.MakeMove(row, col))
            return;

        if (_game.IsGameOver)
        {
            UpdateStatus();
            return;
        }

        var move = _aiService.GetBestMove(_game);

        _game.MakeMove(move.Row, move.Col);

        UpdateStatus();
    }

    public char GetCell(int row, int col)
    {
        return _game.Board[row, col];
    }

    public void NewGame()
    {
        _game.Reset();
        Status = "Your turn (X)";
        OnPropertyChanged(nameof(Status));
    }

    private void UpdateStatus()
    {
        if (_game.Winner != '\0')
            Status = $"{_game.Winner} wins!";
        else if (_game.IsGameOver)
            Status = "Draw!";
        else
            Status = "Your turn (X)";
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

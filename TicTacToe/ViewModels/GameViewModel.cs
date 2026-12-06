
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TicTacToe.Models;
using TicTacToe.Services;

namespace TicTacToe.ViewModels;

public class GameViewModel : INotifyPropertyChanged
{
    private readonly Game _game;
    private readonly AIService _aiService;
    private readonly DatabaseService _databaseService;
    private readonly string _difficulty;

    private string _status = "Your turn";
    private bool _isThinking;
    private int _moveCount;
    private bool _gameSaved;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Status
    {
        get => _status;
        private set
        {
            _status = value;
            OnPropertyChanged();
        }
    }

    public string Difficulty => _difficulty.ToUpperInvariant();

    public bool IsThinking
    {
        get => _isThinking;
        private set
        {
            _isThinking = value;
            OnPropertyChanged();
        }
    }

    public bool IsGameOver => _game.IsGameOver;

    public char Winner => _game.Winner;

    public GameViewModel(string difficulty)
    {
        _game = new Game();
        _aiService = new AIService();
        _databaseService = new DatabaseService();
        _difficulty = difficulty;
    }

    public bool MakePlayerMove(int row, int col)
    {
        if (IsThinking || _game.IsGameOver)
            return false;

        if (!_game.MakeMove(row, col))
            return false;

        _moveCount++;

        OnPropertyChanged(nameof(IsGameOver));
        OnPropertyChanged(nameof(Winner));

        if (_game.IsGameOver)
        {
            UpdateStatus();
            return true;
        }

        IsThinking = true;
        Status = "AI IS THINKING...";

        return true;
    }

    public async Task MakeAIMoveAsync()
    {
        if (!IsThinking || _game.IsGameOver)
            return;

        await Task.Delay(650);

        var move = _aiService.GetMove(_game, _difficulty);

        if (move.Row >= 0 && move.Col >= 0)
        {
            _game.MakeMove(move.Row, move.Col);
            _moveCount++;
        }

        IsThinking = false;

        OnPropertyChanged(nameof(IsGameOver));
        OnPropertyChanged(nameof(Winner));

        UpdateStatus();
    }

    public async Task SaveFinishedGameAsync()
    {
        if (!_game.IsGameOver || _gameSaved)
            return;

        string result = _game.Winner switch
        {
            'X' => "You won",
            'O' => "AI won",
            _ => "Draw"
        };

        var history = new GameHistory
        {
            Result = result,
            PlayedAt = DateTime.Now,
            Moves = _moveCount
        };

        await _databaseService.AddGameAsync(history);
        _gameSaved = true;
    }

    public Task<List<GameHistory>> GetHistoryAsync()
    {
        return _databaseService.GetGamesAsync();
    }

    public char GetCell(int row, int col)
    {
        return _game.Board[row, col];
    }

    public void NewGame()
    {
        _game.Reset();
        _moveCount = 0;
        _gameSaved = false;

        IsThinking = false;
        Status = "YOUR TURN";

        OnPropertyChanged(nameof(IsGameOver));
        OnPropertyChanged(nameof(Winner));
    }

    private void UpdateStatus()
    {
        if (_game.Winner == 'X')
            Status = "YOU ARE THE CHAMPION!";
        else if (_game.Winner == 'O')
            Status = "AI WINS!";
        else if (_game.IsGameOver)
            Status = "IT'S A DRAW!";
        else
            Status = "YOUR TURN";
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

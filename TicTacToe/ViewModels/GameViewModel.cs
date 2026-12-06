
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

    public GameViewModel()
    {
        _game = new Game();
        _aiService = new AIService();
        _databaseService = new DatabaseService();
    }

    public bool MakePlayerMove(int row, int col)
    {
        if (IsThinking || _game.IsGameOver)
            return false;

        if (!_game.MakeMove(row, col))
            return false;

        _moveCount++;

        OnPropertyChanged(nameof(IsGameOver));

        if (_game.IsGameOver)
        {
            UpdateStatus();
            return true;
        }

        IsThinking = true;
        Status = "AI is thinking...";

        return true;
    }

    public async Task MakeAIMoveAsync()
    {
        if (!IsThinking || _game.IsGameOver)
            return;

        await Task.Delay(550);

        var move = _aiService.GetBestMove(_game);

        if (move.Row >= 0 && move.Col >= 0)
        {
            _game.MakeMove(move.Row, move.Col);
            _moveCount++;
        }

        IsThinking = false;

        OnPropertyChanged(nameof(IsGameOver));
        UpdateStatus();
    }

    public async Task SaveFinishedGameAsync()
    {
        if (!_game.IsGameOver || _gameSaved)
            return;

        _gameSaved = true;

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
        Status = "Your turn";

        OnPropertyChanged(nameof(IsGameOver));
    }

    private void UpdateStatus()
    {
        if (_game.Winner == 'X')
            Status = "You win!";
        else if (_game.Winner == 'O')
            Status = "AI wins!";
        else if (_game.IsGameOver)
            Status = "It's a draw!";
        else
            Status = "Your turn";
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

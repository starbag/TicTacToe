
using SQLite;
using TicTacToe.Models;

namespace TicTacToe.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public DatabaseService()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "tic-tac-toe.db3");

        _database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitializeAsync()
    {
        await _database.CreateTableAsync<GameHistory>();
    }

    public async Task AddGameAsync(GameHistory game)
    {
        await InitializeAsync();
        await _database.InsertAsync(game);
    }

    public async Task<List<GameHistory>> GetGamesAsync()
    {
        await InitializeAsync();

        return await _database.Table<GameHistory>()
            .OrderByDescending(game => game.PlayedAt)
            .ToListAsync();
    }
}

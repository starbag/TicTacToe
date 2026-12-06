
using SQLite;

namespace TicTacToe.Models;

public class GameHistory
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Result { get; set; } = string.Empty;

    public DateTime PlayedAt { get; set; }

    public int Moves { get; set; }
}

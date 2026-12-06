
namespace TicTacToe.Models;

public class Game
{
    public char[,] Board { get; private set; }

    public char CurrentPlayer { get; private set; }

    public bool IsGameOver { get; private set; }

    public char Winner { get; private set; }

    public Game()
    {
        Board = new char[3, 3];
        CurrentPlayer = 'X';
        IsGameOver = false;
        Winner = '\0';
    }

    public bool MakeMove(int row, int col)
    {
        if (IsGameOver)
            return false;

        if (row < 0 || row >= 3 || col < 0 || col >= 3)
            return false;

        if (Board[row, col] != '\0')
            return false;

        Board[row, col] = CurrentPlayer;

        CheckGameState();

        if (!IsGameOver)
            CurrentPlayer = CurrentPlayer == 'X' ? 'O' : 'X';

        return true;
    }

    private void CheckGameState()
    {
        char winner = GetWinner();

        if (winner != '\0')
        {
            Winner = winner;
            IsGameOver = true;
        }
        else if (IsBoardFull())
        {
            IsGameOver = true;
        }
    }

    public char GetWinner()
    {
        for (int i = 0; i < 3; i++)
        {
            if (Board[i, 0] != '\0' &&
                Board[i, 0] == Board[i, 1] &&
                Board[i, 1] == Board[i, 2])
                return Board[i, 0];

            if (Board[0, i] != '\0' &&
                Board[0, i] == Board[1, i] &&
                Board[1, i] == Board[2, i])
                return Board[0, i];
        }

        if (Board[0, 0] != '\0' &&
            Board[0, 0] == Board[1, 1] &&
            Board[1, 1] == Board[2, 2])
            return Board[0, 0];

        if (Board[0, 2] != '\0' &&
            Board[0, 2] == Board[1, 1] &&
            Board[1, 1] == Board[2, 0])
            return Board[0, 2];

        return '\0';
    }

    public bool IsBoardFull()
    {
        foreach (char cell in Board)
        {
            if (cell == '\0')
                return false;
        }

        return true;
    }

    public void Reset()
    {
        Board = new char[3, 3];
        CurrentPlayer = 'X';
        IsGameOver = false;
        Winner = '\0';
    }
}

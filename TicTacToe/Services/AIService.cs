
using TicTacToe.Models;

namespace TicTacToe.Services;

public class AIService
{
    public (int Row, int Col) GetMove(Game game, string difficulty)
    {
        List<(int Row, int Col)> availableMoves = GetAvailableMoves(game.Board);

        if (availableMoves.Count == 0)
            return (-1, -1);

        if (difficulty == "Easy")
            return availableMoves[Random.Shared.Next(availableMoves.Count)];

        if (difficulty == "Hard" && Random.Shared.NextDouble() < 0.25)
            return availableMoves[Random.Shared.Next(availableMoves.Count)];

        return GetBestMove(game);
    }

    public (int Row, int Col) GetBestMove(Game game)
    {
        int bestScore = int.MinValue;
        (int Row, int Col) bestMove = (-1, -1);

        List<(int Row, int Col)> availableMoves = GetAvailableMoves(game.Board);

        foreach (var move in availableMoves)
        {
            game.Board[move.Row, move.Col] = 'O';

            int score = Minimax(game.Board, false, 0);

            game.Board[move.Row, move.Col] = '\0';

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }

    private int Minimax(char[,] board, bool isMaximizing, int depth)
    {
        char winner = GetWinner(board);

        if (winner == 'O')
            return 10 - depth;

        if (winner == 'X')
            return depth - 10;

        if (IsBoardFull(board))
            return 0;

        if (isMaximizing)
        {
            int bestScore = int.MinValue;

            foreach (var move in GetAvailableMoves(board))
            {
                board[move.Row, move.Col] = 'O';

                int score = Minimax(board, false, depth + 1);

                board[move.Row, move.Col] = '\0';

                bestScore = Math.Max(bestScore, score);
            }

            return bestScore;
        }
        else
        {
            int bestScore = int.MaxValue;

            foreach (var move in GetAvailableMoves(board))
            {
                board[move.Row, move.Col] = 'X';

                int score = Minimax(board, true, depth + 1);

                board[move.Row, move.Col] = '\0';

                bestScore = Math.Min(bestScore, score);
            }

            return bestScore;
        }
    }

    private List<(int Row, int Col)> GetAvailableMoves(char[,] board)
    {
        List<(int Row, int Col)> moves = new();

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                if (board[row, col] == '\0')
                    moves.Add((row, col));
            }
        }

        return moves;
    }

    private char GetWinner(char[,] board)
    {
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] != '\0' &&
                board[i, 0] == board[i, 1] &&
                board[i, 1] == board[i, 2])
                return board[i, 0];

            if (board[0, i] != '\0' &&
                board[0, i] == board[1, i] &&
                board[1, i] == board[2, i])
                return board[0, i];
        }

        if (board[0, 0] != '\0' &&
            board[0, 0] == board[1, 1] &&
            board[1, 1] == board[2, 2])
            return board[0, 0];

        if (board[0, 2] != '\0' &&
            board[0, 2] == board[1, 1] &&
            board[1, 1] == board[2, 0])
            return board[0, 2];

        return '\0';
    }

    private bool IsBoardFull(char[,] board)
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                if (board[row, col] == '\0')
                    return false;
            }
        }

        return true;
    }
}

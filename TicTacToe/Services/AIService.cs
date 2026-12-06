
using TicTacToe.Models;

namespace TicTacToe.Services;

public class AIService
{
    public (int Row, int Col) GetBestMove(Game game)
    {
        int bestScore = int.MinValue;
        int bestRow = -1;
        int bestCol = -1;

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                if (game.Board[row, col] == '\0')
                {
                    game.Board[row, col] = 'O';

                    int score = Minimax(game.Board, false, 0);

                    game.Board[row, col] = '\0';

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestRow = row;
                        bestCol = col;
                    }
                }
            }
        }

        return (bestRow, bestCol);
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

        int bestScore = isMaximizing
            ? int.MinValue
            : int.MaxValue;

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                if (board[row, col] == '\0')
                {
                    board[row, col] = isMaximizing ? 'O' : 'X';

                    int score = Minimax(board, !isMaximizing, depth + 1);

                    board[row, col] = '\0';

                    if (isMaximizing)
                        bestScore = Math.Max(bestScore, score);
                    else
                        bestScore = Math.Min(bestScore, score);
                }
            }
        }

        return bestScore;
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
        foreach (char cell in board)
        {
            if (cell == '\0')
                return false;
        }

        return true;
    }
}

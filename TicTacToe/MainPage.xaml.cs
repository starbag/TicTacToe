
namespace TicTacToe;

public partial class MainPage : ContentPage
{
    private char[,] board = new char[3, 3];
    private Button[,] buttons = new Button[3, 3];

    private bool gameOver = false;

    public MainPage()
    {
        InitializeComponent();
        CreateBoard();
        ResetGame();
    }

    private void CreateBoard()
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                int r = row;
                int c = col;

                Button button = new Button
                {
                    Text = "",
                    FontSize = 48,
                    FontAttributes = FontAttributes.Bold,
                    BackgroundColor = Color.FromArgb("#242A3A"),
                    TextColor = Colors.White,
                    CornerRadius = 12
                };

                button.Clicked += (s, e) => PlayerMove(r, c);

                buttons[row, col] = button;
                BoardGrid.Add(button, col, row);
            }
        }
    }

    private void PlayerMove(int row, int col)
    {
        if (gameOver || board[row, col] != '\0')
            return;

        board[row, col] = 'X';
        UpdateButton(row, col);

        if (CheckGameOver())
            return;

        StatusLabel.Text = "AI is thinking...";

        AIMove();
    }

    private void AIMove()
    {
        int bestScore = int.MinValue;
        int bestRow = -1;
        int bestCol = -1;

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                if (board[row, col] == '\0')
                {
                    board[row, col] = 'O';

                    int score = Minimax(false, 0);

                    board[row, col] = '\0';

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestRow = row;
                        bestCol = col;
                    }
                }
            }
        }

        if (bestRow != -1)
        {
            board[bestRow, bestCol] = 'O';
            UpdateButton(bestRow, bestCol);
        }

        CheckGameOver();

        if (!gameOver)
            StatusLabel.Text = "Your turn (X)";
    }

    private int Minimax(bool isMaximizing, int depth)
    {
        if (GetWinner() == 'O')
            return 10 - depth;

        if (GetWinner() == 'X')
            return depth - 10;

        if (IsBoardFull())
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
                    board[row, col] =
                        isMaximizing ? 'O' : 'X';

                    int score = Minimax(!isMaximizing, depth + 1);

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

    private char GetWinner()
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

    private bool IsBoardFull()
    {
        foreach (char cell in board)
        {
            if (cell == '\0')
                return false;
        }

        return true;
    }

    private bool CheckGameOver()
    {
        char winner = GetWinner();

        if (winner == 'X')
        {
            StatusLabel.Text = "You won!";
            gameOver = true;
            return true;
        }

        if (winner == 'O')
        {
            StatusLabel.Text = "AI wins!";
            gameOver = true;
            return true;
        }

        if (IsBoardFull())
        {
            StatusLabel.Text = "It's a draw!";
            gameOver = true;
            return true;
        }

        return false;
    }

    private void UpdateButton(int row, int col)
    {
        buttons[row, col].Text = board[row, col].ToString();

        buttons[row, col].TextColor =
            board[row, col] == 'X'
                ? Color.FromArgb("#65A7FF")
                : Color.FromArgb("#FFB45F");

        buttons[row, col].IsEnabled = false;
    }

    private void ResetGame()
    {
        board = new char[3, 3];
        gameOver = false;

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                buttons[row, col].Text = "";
                buttons[row, col].IsEnabled = true;
            }
        }

        StatusLabel.Text = "Your turn (X)";
    }

    private void OnNewGameClicked(object sender, EventArgs e)
    {
        ResetGame();
    }
}

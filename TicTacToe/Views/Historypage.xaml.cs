
using TicTacToe.Models;
using TicTacToe.Services;

namespace TicTacToe.Views;

public partial class HistoryPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public HistoryPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadHistoryAsync();
    }

    private async Task LoadHistoryAsync()
    {
        try
        {
            List<GameHistory> games = await _databaseService.GetGamesAsync();

            HistoryList.Children.Clear();
            EmptyLabel.IsVisible = games.Count == 0;

            foreach (GameHistory game in games)
            {
                Color resultColor = game.Result switch
                {
                    "You won" => Color.FromArgb("#60A5FA"),
                    "AI won" => Color.FromArgb("#F472B6"),
                    _ => Color.FromArgb("#FBBF24")
                };

                Border card = new Border
                {
                    BackgroundColor = Color.FromArgb("#151E32"),
                    Stroke = Color.FromArgb("#293750"),
                    StrokeThickness = 1,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                    {
                        CornerRadius = 14
                    },
                    Padding = 16,
                    Content = new VerticalStackLayout
                    {
                        Spacing = 8,
                        Children =
                        {
                            new Label
                            {
                                Text = game.Result,
                                FontSize = 20,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = resultColor
                            },
                            new Label
                            {
                                Text = game.PlayedAt.ToString("dd.MM.yyyy  HH:mm"),
                                FontSize = 13,
                                TextColor = Color.FromArgb("#94A3B8")
                            },
                            new Label
                            {
                                Text = $"Moves: {game.Moves}",
                                FontSize = 13,
                                TextColor = Color.FromArgb("#64748B")
                            }
                        }
                    }
                };

                HistoryList.Children.Add(card);
            }
        }
        catch (Exception)
        {
            EmptyLabel.Text = "Could not load game history.";
            EmptyLabel.IsVisible = true;
        }
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

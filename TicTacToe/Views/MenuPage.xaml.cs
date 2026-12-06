
namespace TicTacToe.Views;

public partial class MenuPage : ContentPage
{
    public MenuPage()
    {
        InitializeComponent();
    }

    private async void OnEasyClicked(object? sender, EventArgs e)
    {
        await StartGameAsync("Easy");
    }

    private async void OnHardClicked(object? sender, EventArgs e)
    {
        await StartGameAsync("Hard");
    }

    private async void OnHardcoreClicked(object? sender, EventArgs e)
    {
        await StartGameAsync("Hardcore");
    }

    private async Task StartGameAsync(string difficulty)
    {
        await Navigation.PushAsync(new GamePage(difficulty));
    }
}

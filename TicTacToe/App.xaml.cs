
using TicTacToe.Views;

namespace TicTacToe;

public partial class App : Application
{
    public App(MenuPage menuPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(menuPage);
    }
}

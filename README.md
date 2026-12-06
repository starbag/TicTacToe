# TicTacToe

A modern Tic-Tac-Toe game built with **C# and .NET MAUI**.

Experience the classic game with an AI opponent, multiple difficulty levels, customizable themes, animated interactions, and locally stored game history.

## Screenshots

### Introduction
![Introduction](./Screenshots/intro.png)

### Main Menu
![Main Menu](./Screenshots/menu.png)

### Gameplay
![Gameplay](./Screenshots/gameplay.png)

### Game Result
![Game Result](./Screenshots/result.png)

### Game History
![Game History](./Screenshots/history.png)


## Features

- **AI Opponent** – powered by the Minimax algorithm.
- **Three Difficulty Levels** – choose your preferred challenge.
- **Four Visual Themes** – customize the game's appearance.
- **Game History** – browse previously completed matches.
- **SQLite Database** – locally store game results.
- **Animated Interface** – smooth transitions, button animations, and interactive effects.
- **Cinematic Introduction** – animated intro when launching the application.
- **Responsive Layout** – interface designed to adapt to different window sizes.

## Technologies

- C#
- .NET MAUI
- XAML
- SQLite
- Minimax Algorithm

## Project Structure

```text
TicTacToe/
├── Models/
│   ├── Game.cs
│   └── GameHistory.cs
├── Services/
│   ├── AIService.cs
│   └── DatabaseService.cs
├── ViewModels/
│   └── GameViewModel.cs
├── Views/
│   ├── MenuPage.xaml
│   ├── MenuPage.xaml.cs
│   ├── GamePage.xaml
│   ├── GamePage.xaml.cs
│   ├── HistoryPage.xaml
│   └── HistoryPage.xaml.cs
├── Screenshots/
│   ├── intro.png
│   ├── menu.png
│   ├── gameplay.png
│   ├── result.png
│   └── history.png
├── README.md
└── LICENSE
```

## Getting Started

### Prerequisites

- Visual Studio 2022 or newer
- Compatible .NET SDK
- .NET MAUI workload

### Installation

1. Clone the repository:

```bash
git clone https://github.com/starbag/TicTacToe.git
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages.

4. Select your target platform and configuration.

5. Build and run the application.

### Or
[Download TicTacToe for Windows](https://github.com/starbag/TicTacToe/releases/latest)

## AI Implementation

The AI opponent uses the **Minimax algorithm** to evaluate possible game states and select moves that maximize its chances of winning while minimizing the player's chances.

## Data Storage

Game history is stored locally using SQLite.

Each completed match records:

- Game result
- Date and time
- Number of moves

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
# TicTacToe

A modern Tic-Tac-Toe game built with **C# and .NET MAUI**.

Experience the classic game with an AI opponent, multiple difficulty levels, customizable visual themes, animated interactions, and locally stored game history.

## Download

[**Download the latest version for Windows**](https://github.com/starbag/TicTacToe/releases/latest)

1. Download `TicTacToe-Windows-x64.zip`.
2. Extract the archive.
3. Run `TicTacToe.exe`.

**Platform:** Windows 10/11 (x64)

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
- **Three Difficulty Levels** – choose the level of challenge.
- **Four Visual Themes** – customize the appearance of the game.
- **Game History** – browse previously completed matches.
- **SQLite Database** – locally store completed game results.
- **Animated Interface** – smooth transitions, button animations, and interactive effects.
- **Cinematic Introduction** – animated intro when launching the application.
- **Responsive Layout** – interface designed to adapt to different window sizes.
- **Haptic Feedback** – tactile feedback on supported devices.

## Technologies

| Technology | Purpose                      |
| ---------- | ---------------------------- |
| C#         | Application logic            |
| .NET MAUI  | Application framework        |
| XAML       | User interface               |
| SQLite     | Local data storage           |
| Minimax    | AI decision-making algorithm |

## Architecture

The application follows the MVVM (Model-View-ViewModel) architectural pattern.

- **Models** – represent game data and core game logic.
- **Views** – define the user interface using XAML.
- **ViewModels** – connect application data with the user interface.
- **Services** – handle AI decision-making and database operations.

## AI Implementation – Minimax Algorithm

The AI opponent uses the **Minimax algorithm**, a decision-making algorithm commonly used in two-player games with alternating turns and opposing objectives.

Minimax explores possible future game states and evaluates the outcomes of available moves. Its goal is to select a move that gives the AI the best possible result, assuming that the human player also makes optimal decisions.

### How Minimax Works

The algorithm follows several steps:

1. **Generate possible moves** – examine all available empty cells on the board.
2. **Simulate moves** – temporarily place a symbol in a selected cell.
3. **Evaluate game states** – check whether a move leads to a win, loss, or draw.
4. **Explore future moves** – recursively examine the possible responses of both players.
5. **Choose the best move** – select the move with the highest score for the AI.

### Scoring System

A typical Minimax evaluation assigns scores to terminal game states:

| Outcome           | Score |
| ----------------- | ----: |
| AI wins           |   +10 |
| Draw              |     0 |
| Human player wins |   -10 |

The AI attempts to maximize the score, while the human player's simulated moves attempt to minimize it.

### Maximizing and Minimizing

The algorithm alternates between two types of turns:

- **Maximizing turn** – the AI chooses the move with the highest available score.
- **Minimizing turn** – the simulated human player chooses the move with the lowest available score.

This process continues until a terminal game state is reached.

### Why Minimax?

Tic-Tac-Toe has a relatively small number of possible game states, making it suitable for exhaustive search.

By evaluating possible outcomes, Minimax can find optimal moves and avoid decisions that lead to an unfavorable result when the algorithm is implemented with correct terminal-state evaluation.

## Data Storage

Game history is stored locally using SQLite.

Each completed match records:

- Game result
- Date and time
- Number of moves

The database is stored locally on the user's device.

## Getting Started

### Prerequisites

- Visual Studio 2022 or newer
- .NET 10 SDK
- .NET MAUI workload

### Installation

1. Clone the repository:

```bash
git clone https://github.com/starbag/TicTacToe.git
```

2. Open the solution in Visual Studio.
3. Restore the NuGet packages.
4. Select the Windows Machine target.
5. Build and run the application.

## Testing

Automated unit tests are planned to improve reliability and verify the application's core functionality.

### Planned Unit Tests

#### Game Logic

- [ ] Verify that a player can make a move in an empty cell.
- [ ] Verify that a player cannot occupy an already occupied cell.
- [ ] Verify that moves outside the board boundaries are rejected.
- [ ] Verify that the current player changes after a valid move.
- [ ] Verify that the game detects horizontal wins.
- [ ] Verify that the game detects vertical wins.
- [ ] Verify that the game detects diagonal wins.
- [ ] Verify that the game correctly identifies a draw.
- [ ] Verify that no additional moves are allowed after the game ends.
- [ ] Verify that resetting the game restores the initial board state.

#### AI Service

- [ ] Verify that the AI selects an available cell.
- [ ] Verify that the AI takes a winning move when one is available.
- [ ] Verify that the AI blocks an opponent's immediate winning move.
- [ ] Verify that the AI never selects an occupied cell.
- [ ] Verify that the AI handles a nearly completed game correctly.

#### Database Service

- [ ] Verify that completed games can be saved.
- [ ] Verify that saved games can be retrieved.
- [ ] Verify that game history is ordered by date.
- [ ] Verify that multiple game records are stored correctly.

## Roadmap & Future Improvements

Planned features and improvements for future releases:

### Gameplay

- [ ] **Player vs Player Mode** – add local multiplayer for two players on the same device.
- [ ] **Advanced AI** – improve the AI with optimized Minimax and Alpha-Beta Pruning.
- [ ] **Custom Board Sizes** – support larger boards, such as 4×4 and 5×5.
- [ ] **Custom Game Rules** – allow players to configure winning conditions.

### User Experience

- [ ] **Sound Effects** – add sound effects for moves, victories, defeats, and menu interactions.
- [ ] **Background Music** – introduce optional background music with volume controls.
- [ ] **Settings Page** – add dedicated settings for audio, animations, and gameplay preferences.
- [ ] **Accessibility Improvements** – improve keyboard navigation, contrast, and interface accessibility.

### Statistics & Data

- [ ] **Statistics Dashboard** – display wins, losses, draws, and overall win rate.
- [ ] **Game History Details** – allow users to inspect individual matches and their move sequences.
- [ ] **Data Management** – add options to clear, export, and back up game history.

### Technical Improvements

- [ ] **Unit Tests** – introduce automated tests for game logic, AI, and database operations.
- [ ] **Performance Optimization** – improve application startup time, responsiveness, and resource usage.
- [ ] **Localization** – add support for multiple languages.
- [ ] **Automated Releases** – configure GitHub Actions to build and publish Windows releases automatically.

Suggestions and contributions are welcome!

## License

This project is licensed under the **MIT License**.

You are free to use, modify, and distribute the software under the terms of the license.

See the [LICENSE](LICENSE) file for details.

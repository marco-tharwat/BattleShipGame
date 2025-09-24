# Console Battleship Game 🎮

A console-based Battleship game built in **C#**.  
The project is split into two parts:
- **BattleShipLibrary** → Contains the game logic and models.
- **BattleShip (Console App)** → Runs the game and handles user interaction.

## Features
- 5x5 grid-based gameplay
- Player vs Player
- Ship placement with validation
- Shooting with hit/miss detection
- Win condition checking when all ships are sunk
- Console output showing hits, misses, and the game grid

## Project Structure
- **GameLogic.cs**: Implements the rules (grid initialization, validation, shooting, win checking).
- **GridSpotModel.cs**, **PlayerInfoModel.cs**: Represent the grid and player information.
- **GridSpotStatus.cs**: Enum for grid states (Empty, Ship, Hit, Miss, Sunk).
- **Program.cs**: Console UI — manages player input, game flow, and grid display.

## How to Play
1. Run the console app.
2. Enter player names.
3. Each player places 5 ships by entering grid coordinates (e.g., `A1`, `C3`).
4. Players take turns guessing locations.
5. A hit is marked with `X`, a miss with `O`.
6. The game ends when one player’s ships are all sunk.

## Requirements
- .NET (any recent version that runs your console app)

## Example Console Output
Welcome to BattleShip  
Created by Marco  

Player1’s turn!  
Please enter your shot selection: B2  

B2 is a Hit!  
----------------------------------------------

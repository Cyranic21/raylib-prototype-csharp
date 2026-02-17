# Interactive prototype in C# – Raylib

This project is an interactive mini-game developed in C# using the Raylib library.  
The player controls a character who must catch moving rectangles to score points before time runs out.

## 🎮 Features
- Real-time player movement
- Collision management via `CheckCollisionRecs`
- Dynamic scoring system
- Built-in timer
- Sound effects (music + collision beep)
- Enemy objects with different speeds, colors, and values
- Object-oriented architecture (`Enemy` class)

## 🧩 Technologies used
- C#
- Raylib-cs
- Object-oriented programming
- Keyboard event management
- Real-time 2D rendering

## 🚀 Launching the project
1. Install .NET 8 or higher
2. Install Raylib-cs:
`dotnet add package Raylib-cs`
3. Launch the game:
`dotnet run`

## 📁 Project structure
- `Program.cs` — main game logic
- `Enemie` — class representing objects to catch
- `music.mp3` — background music
- `beep.mp3` — collision sound
- `2.png` — player texture

## 📜 License
Project licensed under MIT.

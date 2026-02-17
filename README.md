# Prototype interactif en C# – Raylib

Ce projet est un mini‑jeu interactif développé en C# avec la bibliothèque Raylib.  
Le joueur contrôle un personnage qui doit attraper des rectangles en mouvement pour marquer des points avant la fin du chrono.

## 🎮 Fonctionnalités
- Déplacement du joueur en temps réel
- Gestion des collisions via `CheckCollisionRecs`
- Système de score dynamique
- Chronomètre intégré
- Effets sonores (musique + bip de collision)
- Objets ennemis avec vitesses, couleurs et valeurs différentes
- Architecture orientée objet (classe `Enemie`)

## 🧩 Technologies utilisées
- C#
- Raylib-cs
- Programmation orientée objet
- Gestion d’événements clavier
- Rendu 2D temps réel

## 🚀 Lancer le projet
1. Installer .NET 8 ou supérieur  
2. Installer Raylib-cs :  
   `dotnet add package Raylib-cs`
3. Lancer le jeu :  
   `dotnet run`

## 📁 Structure du projet
- `Program.cs` — logique principale du jeu
- `Enemie` — classe représentant les objets à attraper
- `music.mp3` — musique de fond
- `beep.mp3` — son de collision
- `2.png` — texture du joueur

## 📜 Licence
Projet sous licence MIT.

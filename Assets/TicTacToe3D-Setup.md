# 3D Tic-Tac-Toe

## Run the game

1. Open `/Users/riddhimagupta/TicTacToe3D` with Unity Hub using the project's Unity version (Unity 6000.6.3f1).
2. In Unity, open `Assets/Scenes/SampleScene` (or another scene you want to use).
3. Wait for `TicTacToe3DGame.cs` to finish compiling, then press **Play**.
4. Click an empty square to place the current player's mark. The score panel in the upper-left tracks each player's wins, losses, and draws. The first player to win three rounds wins the match.
5. Use **Restart Round** to replay a round without clearing the score, **Next Round** after a round ends, or **New Match** after a player wins the match.

The script creates the camera, board, and status/restart controls when Play starts. No objects need to be added to the scene. The game uses the Input System already enabled in this project.

## What is included

- `TicTacToe3DGame.cs` creates the 3×3 board and handles turns, clicks, wins, draws, round scores, and match restart.
- The raised board, cells, X pieces, and ring-shaped O pieces are made from basic Unity 3D objects.

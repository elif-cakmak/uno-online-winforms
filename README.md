# UNO Online

A multiplayer card game built collaboratively for a Visual Programming course using C#, .NET 8, and Windows Forms. The project explores TCP communication, room management, and turn-based game logic.

## Academic project

We developed the project together on a shared computer. This repository preserves a snapshot of our group work. The initial import represents the whole team’s work, and the commit history does not track individual contributions.

## Structure

| Project | Responsibility |
| --- | --- |
| UNO.Client | Windows Forms interface for player profiles, the lobby, game rooms, and the game board |
| UNO.Server | TCP connections, player sessions, room management, and game messages |
| UNO.Shared | Card and player models, rules, turns, scoring, and timeouts |
| UNO.Test | Console demonstration of rebuilding the draw pile from discarded cards |

## Run locally on Windows

Install the .NET 8 SDK or a compatible SDK with the .NET 8 targeting packs and Windows Desktop Runtime. Open `UNO.Online.sln` in Visual Studio or run the following commands from the repository root.

```powershell
dotnet build UNO.Online.sln
dotnet run --project UNO.Server
```

Keep the server running. In a separate terminal, launch one client per player.

```powershell
dotnet run --project UNO.Client
```

The client connects to `127.0.0.1:5000` by default. The server listens on all network interfaces. Use a trusted local development environment and keep the port closed to the public internet.

## Check deck rebuilding

```powershell
dotnet run --project UNO.Test
```

The console prints the pile sizes and top card before and after rebuilding. With the supplied three-card example, two cards should return to the draw pile and the top card should remain on the discard pile. Press Enter to exit.

This is an unofficial educational project and is not affiliated with Mattel.

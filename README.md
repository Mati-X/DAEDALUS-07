# DAEDALUS-07

Real-time **ASCII action roguelite** na wielopoziomowych arenach (bez tur), zbudowany w C# na **SadConsole / MonoGame**. .

## Wymagania

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`net8.0`)

## Uruchamianie

```bash
# Zbudowanie całości
dotnet build

# Uruchomienie klienta gry
dotnet run --project src/DAEDALUS07.Client

# Uruchomienie edytora pokoi
dotnet run --project src/DAEDALUS07.Editor
```

## Struktura projektu

- `src/DAEDALUS07.Core` – niezależna od renderowania logika gry:
  - `Grid/` – siatka (`SubnetGrid`, `SubnetNode`, `PointLight`) z obsługą pięter (`Elevation`).
  - `Generation/` – generator lochów BSP (`BspDungeonGenerator`, `Room`) oraz system modułów 20×20 z rotacją NESW (`Templates/ModuleLibrary.cs`, `Templates/TemplateLibrary.cs`).
  - `Fov/` – pole widzenia i linia wzroku (`ShadowcastFov`).
  - `Entities/` – gracz, wrogowie, propy.
- `src/DAEDALUS07.Client` – warstwa gry i renderowania (SadConsole + MonoGame):
  - `Rendering/` – `SubnetRenderer`, system motywów (`Theme`, `Themes/default.json`).
  - `Input/` – sterowanie klawiaturą i padem + dash (`PlayerMovementController`).
  - `Camera/` – płynna kamera z podpikselowym przesuwem (`CameraController`).
  - `Effects/` – efekty wizualne (`GhostTrailEffect`, `RoomDecryptionEffect`).
- `src/DAEDALUS07.Editor` – Narzędzie do projektowania układów pokoi na żywo na podstawie pliku `preview_room.txt` w katalogu głównym.

## Praca w zespole (Git)

- Nie pushujemy bezpośrednio na `main` — każda nowa funkcja lub poprawka idzie na osobny branch (np. `feat/enemy-ai`, `fix/catwalk-collision`) i wraca przez **Pull Request**.
- Używamy **Conventional Commits**: `feat(...)`, `fix(...)`, `refactor(...)`, `chore(...)`.

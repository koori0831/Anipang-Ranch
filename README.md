# Anipang Ranch

Private Unity team project portfolio code archive.

The original game repository is private, so this repository contains the main gameplay and UI scripts I implemented for portfolio review. The code is organized by feature and may reference shared project systems such as `Bus<T>`, `PlayerInputSO`, `Animal`, `InventoryManagerSO`, `CurrencySO`, `PoolManagerSO`, LitMotion, Cinemachine, and Unity NavMesh.

## Project

- **Title**: Anipang Ranch
- **Genre**: 3D ranch management / animal collection simulation
- **Platform**: PC
- **Team**: 4 members, 3 programmers and 1 artist
- **Development period**: 2025.09.22 - 2025.11.02

## My Work

- Building placement, rotation, validation, construction animation, upgrade, delete, and search camera flow
- Building list and building selection UI, including resource requirement display and failure feedback
- Environment point system that rewards placed buildings and unlocks new buildings by environment level
- Ranch fence system for moving owned animals into and out of fenced areas
- Oriented bounds utility for rotated fence volumes
- Gacha system that selects animals by rarity, spawns them through an object pool, and registers them to the player animal list

## Code Map

### Building System

- `Source/BuildingSystem/BuildingManager.cs`
  - Opens/closes build UI from input events.
  - Checks required resources before preview creation.
  - Creates preview buildings, confirms placement, deletes buildings, upgrades buildings, and rebuilds NavMesh.
  - Unlocks buildable objects when environment score reaches configured thresholds.
- `Source/BuildingSystem/Building.cs`
  - Moves previews relative to camera direction.
  - Snaps preview to ground with raycasts.
  - Validates placement with rotated `OverlapBoxNonAlloc`.
  - Plays fill-based construction animation with LitMotion.
  - Upgrades built objects using `CurrencySO`.
- `Source/BuildingSystem/BuildingSO.cs`
  - ScriptableObject data for name, description, icon, environment points, required resources, prefab, and upgrade target.
- `Source/BuildingSystem/UI`
  - Building selection carousel, building list panel, icon requirement display, and list item actions.

### Environment Point System

- `Source/EnvPointSystem/EnvPointManager.cs`
  - Listens for `BuildingBuildedEvent`.
  - Adds environment points from built buildings.
  - Levels up when points exceed the required threshold.
  - Raises `EnvPointUpEvent` for building unlocks.
- `Source/EnvPointSystem/UI/EnvPointUI.cs`
  - Animates environment point slider and level text with LitMotion.

### Ranch Fence

- `Source/Ranch/Fence.cs`
  - Opens the fence UI through the shared interaction system.
  - Moves animals between the player list and fence list.
  - Limits the number of animals per fence.
  - Passes an `OrientedBounds` volume to animals so they can move inside rotated fence areas.
  - Returns all animals to the player list when the fence is destroyed.
- `Source/Ranch/UI`
  - Fence animal count and clickable animal icon UI.

### Gacha

- `Source/Gacha/GachaSystem.cs`
  - Rolls rarity by weighted probability.
  - Falls back safely if a rarity group is empty.
  - Spawns animals through `PoolManagerSO`.
  - Warps spawned animals to a valid NavMesh position near the player.
  - Registers obtained animals into the player's `AnimalList` and marks discovery/capture data.
- `Source/Gacha/GachaDataSO.cs`
  - ScriptableObject list of animal prefabs and rarity values.
- `Source/Gacha/UI`
  - Gacha button and result confirmation UI.

## Notes

This repository is not a standalone Unity project. It is a curated code sample extracted from a private Unity project so reviewers can inspect the main systems without exposing the full project, assets, or team repository history.

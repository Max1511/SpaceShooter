# Space Shooter on Unity Engine
This is a Unity project that can be used as a basis for creating a 2D space shooter.

## Scripts
- **Scripts/Common** - general scripts that can be used in other projects.
- **Scripts/Gameplay** - the scripts that are used directly in the gameplay.
- **Scripts/Infrastructure** - stores SingletonBase script (this folder is for various components that are used for programming patterns).

- **LevelBuilder.cs** - a script that launches the game's main components. It must be present in the level scene.
- **LevelController.cs** - level completion conditions (win and loss).
- **Player.cs** - here, the player is virtual. They control their spaceship and keep track of their *lives* and *points*.

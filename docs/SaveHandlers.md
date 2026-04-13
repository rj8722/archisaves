[Back to Home](./Home.md)

# Save Handlers
## Summary Overview
Placeholder for description

## Implementations
```mermaid
---
config:
    class:
        hideEmptyMembersBox: true
---
classDiagram
    namespace Core {
        class SaveHandlerAttribute {
            <<attribute>>
            + Name : string
            + OperatingSystem : OS
        }
        class GameSaveDefinitions {
            <<abstract>>
            + Versions : string[]
        }
        class BaseSaveHandler {
            <<abstract>>
            + Backup()*
            + Restore()*
        }
        class StandardFileSaveHandler {
            <<abstract>>
            # FileName : string*
            # GetSavePath()*
        }
        class StandardFolderSaveHandler {
            <<abstract>>
            # RegexFilter : string
            # ExtensionsFilter : string[]
            # TopLevelOnly : bool
            # CleanupBeforeRestore : bool
            # GetSavePath()*
        }
        class SmartGameInstallSaveHandler {
            <<abstract>>
            # SteamAppId : string
            # GogAppId : string
        }
        class SteamGameSaveHandler {
            <<abstract>>
        }
        class UplayGameSaveHandler {
            <<abstract>>
        }
        class WindowsRegistrySaveHandler {
            <<abstract>>
            # RegistryKey : string*
        }
    }
    namespace Games {
        class ExampleGame {
            - List~BaseSaveHandler~ Implementations
        }
    }

    BaseSaveHandler <|-- StandardFileSaveHandler : Inherits
    BaseSaveHandler <|-- StandardFolderSaveHandler : Inherits
    BaseSaveHandler <|-- WindowsRegistrySaveHandler : Inherits
    StandardFolderSaveHandler <|-- SmartGameInstallSaveHandler : Inherits
    StandardFolderSaveHandler <|-- SteamGameSaveHandler : Inherits
    StandardFolderSaveHandler <|-- UplayGameSaveHandler : Inherits
    ExampleGame "1" *.. "1..*" BaseSaveHandler : Contains
    GameSaveDefinitions <|-- ExampleGame : Inherits
    ExampleGame ..> SaveHandlerAttribute : Apply {Name="Example", OS=Windows}

    note for ExampleGame "Implementations is defined as nested class types
    and the list is retrieved via reflection."
```

### [BaseSaveHandler](../ArchiSaves.Core/Games/BaseSaveHandler.cs)
The `BaseSaveHandler` class acts as a foundation for handling save files from a wide range of games.
It provides a base structure with abstract backup and restore methods that derived classes must implement and offers utilities for backup, restore, and other common operations related to game saves.

#### Methods
- **Backup**: Abstract method that derived classes must implement to handle backup operations.
- **Restore**: Abstract method that derived classes must implement to handle restore operations.
- **CheckRequirements**: Method for checking if all necessary requirements are met before performing backup or restore operations. By default, this does nothing and derived classes should override if prerequisites are needed.

#### Utility Methods and Properties
- **UserDocuments**, **UserAppData**, **UserAppDataLocal**, **UserAppDataLocalLow**, **UserHome**: Paths to various user-specific folders.
- **SteamCloudFolder**, **SteamLocalFolder**: Generate paths to specific Steam cloud and local folders for a given game based on the Steam app ID and user configuration.
- **ZipFileSimple**: Zips an individual file.
- **ZipFolderSimple**: Zips a folder and its contents, optionally filtering files and controlling whether only top-level files are included.
- **UnzipFolderSimple**: Extracts all files from a specified directory.

### [StandardFileSaveHandler](../ArchiSaves.Core/Games/StandardFileSaveHandler.cs)
`StandardFileSaveHandler` provides a common implementation for handling a single game save file.

- **GetSavePath**: Subclasses must implement this abstract method to specify the folder path where save data is stored.
- **FileName**: Subclasses must provide the name of the save file to backup.

Examples:
##### [AngryVideoGameNerdAdventures.cs](../ArchiSaves.Games/Windows/AngryVideoGameNerdAdventures.cs)
```cs
[SaveHandler(Name = "Angry Video Game Nerd Adventures", OperatingSystem = OS.Windows)]
public class AngryVideoGameNerdAdventures : GameSaveDefinitions
{
    private class Retail : StandardFileSaveHandler
    {
        protected override string GetSavePath() => Path.Combine(UserAppData, "MMFApplications");
        protected override string FileName => "avgn.ini";
    }
}
```


### [StandardFolderSaveHandler](../ArchiSaves.Core/Games/StandardFolderSaveHandler.cs)
`StandardFolderSaveHandler` provides a common implementation for handling game saves in folders.

- **GetSavePath**: Subclasses must implement this abstract method to specify the folder path where save data is stored.

Examples:

### [SmartGameInstallSaveHandler](../ArchiSaves.Core/Games/SmartGameInstallSaveHandler.cs)
`SmartGameInstallSaveHandler` extends `StandardFolderSaveHandler` to handle games that store its save data in its installation directory.
It tries to automatically detect the game installation directory by checking Steam, GOG, or any other possible methods before falling back to asking the user for the game's installation directory.

Examples:

### [SteamGameSaveHandler](../ArchiSaves.Core/Games/SteamGameSaveHandler.cs)
`SteamGameSaveHandler` provides specific functionality for handling saves from games installed through Steam.
Ensures that a valid Steam installation is detected and that the user has linked their Steam account.

Examples:

### [UplayGameSaveHandler](../ArchiSaves.Core/Games/UplayGameSaveHandler.cs)
Placeholder for description

Examples:

### [WindowsRegistrySaveHandler](../ArchiSaves.Core/Games/WindowsRegistrySaveHandler.cs)
Placeholder for description

Examples:


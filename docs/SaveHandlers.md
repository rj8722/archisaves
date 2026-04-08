[Back to Home](./Home.md)

# Save Handlers
## Architectural Overview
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
Placeholder for description

Examples:

### [StandardFolderSaveHandler](../ArchiSaves.Core/Games/StandardFolderSaveHandler.cs)
Placeholder for description

Examples:

### [SmartGameInstallSaveHandler](../ArchiSaves.Core/Games/SmartGameInstallSaveHandler.cs)
Placeholder for description

Examples:

### [SteamGameSaveHandler](../ArchiSaves.Core/Games/SteamGameSaveHandler.cs)
Placeholder for description

Examples:

### [UplayGameSaveHandler](../ArchiSaves.Core/Games/UplayGameSaveHandler.cs)
Placeholder for description

Examples:

### [WindowsRegistrySaveHandler](../ArchiSaves.Core/Games/WindowsRegistrySaveHandler.cs)
Placeholder for description

Examples:


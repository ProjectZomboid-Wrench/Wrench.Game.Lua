# Wrench.Game.Lua

The `Wrench.Game.Lua` package: typed C# access to Project Zomboid's vanilla Lua for
[Wrench](https://github.com/ProjectZomboid-Wrench/Wrench) mods. It covers the Lua classes (`ISBaseTimedAction`,
`ISInventoryPane` and so on), their statics and tables, and helpers for the things mods most often do from Lua.

```csharp
using Zomboid.Lua;
using Zomboid.Lua.ContextMenus;

internal sealed class RoomLightsMenu : WorldMenuFiller
{
    public override void Fill(WorldMenu menu)
    {
        if (menu.Objects.FirstOrDefault()?.GetSquare() is { } square)
            menu.AddOption("Walk here", click => ISTimedActionQueue.Add(new ISWalkToTimedAction(click.Player, square)));
    }
}
```

## What's in it

| Folder | Contents |
|---|---|
| `Generated/` | Wrappers for vanilla's Lua classes and tables, one file per Lua folder (`client.Context.World.g.cs` and so on), under `Zomboid.Lua`. |
| `ContextMenus/` | Adding options to the world and inventory right-click menus: `WorldMenuFiller`, `InventoryMenuFiller`, `InventoryCommand`. |
| `TimedActions/` | Writing your own timed actions in C# (`TimedAction`) and queueing vanilla ones. |
| `Options/` | A mod's page in Mod Options: `ModOptions` with tick boxes, sliders, key binds, combo boxes, text entries, colour pickers, buttons and headings. |
| `Partials/` | Hand-written additions to generated classes. |
| `Runtime/` | `LuaObject`, `LuaClass`, `LuaStatic`, `LuaSequence`, `OneOf` and value conversions. |

Mod Options are declared as fields, in the order they should appear:

```csharp
internal sealed class Options() : ModOptions("UI_MyMod_Title")
{
    public static readonly TickBox Enabled = new("UI_MyMod_Enabled", true);
}
```

Reference the package with `ExcludeAssets="runtime"`. Wrench.Host provides it at runtime:

```xml
<PackageReference Include="Wrench.Game.Lua" Version="0.1.1" ExcludeAssets="runtime" />
```

## Building

You need the .NET SDK pinned in `global.json`, and `Wrench.Api` and `Wrench.Game.Java` already packed into
`../packages/` (see [Wrench.API](https://github.com/ProjectZomboid-Wrench/Wrench.API) and
[Wrench.Game.Java](https://github.com/ProjectZomboid-Wrench/Wrench.Game.Java)).

```sh
dotnet pack
```

The package goes to `../packages/`. Set `WrenchPackages`, `WrenchApiVersion` or `WrenchGameJavaVersion` to change
where packages come from or which versions to build against.

## Regenerating after a game update

```sh
dotnet run tools/GenerateLuaClasses.cs -- /path/to/pz-lua-stubdata /path/to/projectzomboid [../Wrench.Game.Java]
```

This rewrites `Generated/`, using three sources:

- **Types** come from [pz-lua-stubdata](https://github.com/PZ-Umbrella/pz-lua-stubdata) (CC BY 4.0). Corrections go
  in `tools/luaclasses/overlay.yml`.
- **Which classes and methods exist, and their parameter names**, come from the game's own `media/lua`, since the
  stub data can lag behind the game.
- **Java types** are resolved against a Wrench.Game.Java checkout. Regenerate that one first.

# Start Without Research

Start a RimWorld colony with **zero completed research projects**. Pick your usual scenario, then tick **Start without research** in the top-right corner of **Choose AI Storyteller**.

**RimWorld 1.7** · [Download ZIP](https://github.com/edubovit/StartWithoutResearch/archive/refs/heads/main.zip) · Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

![Choose AI Storyteller with Start without research checked in the top-right corner](docs/storyteller.png)

## Install

1. Extract the ZIP into `RimWorld/Mods/`. The folder should look like `Mods/StartWithoutResearch-main/About/About.xml`. The compiled mod is included.
2. In **Mods**, enable **Harmony** before **Core** and **Start Without Research** after Core and your expansions. Restart RimWorld.
3. Start a new game. The checkbox defaults to off. You can go back from world setup to change it; choosing a scenario afresh resets it.

## What changes?

The checkbox skips starting research and automatically applied techprints from your faction, scenario and ideoligion. You keep your starting pawns, gear, faction, tech level and research costs. **Lost Tribe** keeps its tribal childhoods and Natural meditation eligibility.

For example, in **Crashlanded**, Electricity becomes a project you can research from scratch:

![The Research tab in a new Crashlanded colony, with Electricity available for 1,600 research points](docs/research.png)

Bring someone who can research. **The Mechanitor** needs Electricity and Basic mechtech to build rechargers. **The Gravship** can still launch, but replacing parts and refining fuel will take research.

## Saves and compatibility

The option applies once, during colony creation. It adds no faction, scenario or saved component. Existing colonies keep their progress. Removing the mod can trigger RimWorld's usual mod-list warning, so keep a manual save before changing mods.

If you're switching from [No Starting Research](https://steamcommunity.com/sharedfiles/filedetails/?id=2007422044), choose a regular scenario for your new colony. Older **Basic Lost Tribe** and **Basic Crashlanded** saves still need that mod's custom factions.

Tested on RimWorld **1.7.5041** with Royalty, Ideology, Biotech and Odyssey. All seven regular scenarios started with zero completed projects when checked. Save tests covered reloading with and without the mod, including completed and partially researched projects.

## Build from source

With the .NET 10 SDK, a checkout in `RimWorld/Mods/` and Harmony in the same Steam library, run this from the repository root:

```sh
dotnet build Source -c Release
```

For other layouts, pass `-p:GameDir="path/to/RimWorld"` and `-p:HarmonyDll="path/to/0Harmony.dll"`. The [project](Source/StartWithoutResearch.csproj) writes the mod to `1.7/Assemblies/StartWithoutResearch.dll`. The [source](Source/StartWithoutResearch.cs) contains the checkbox and both startup patches.

---

An unofficial community mod by edubovit. RimWorld and the game artwork shown in the screenshots belong to Ludeon Studios.

## About Mod

Mod that shows a progress bar representing your characters encumberance in the inventory. Labeled tickmarks (text can be turned off) for breakpoints of overweight and walking drains stamina.

#### Always know your carry weight and how close you are to breakpoints
![](Screenshots/encumbrancebar.gif)

#### Updates dynamically with stims and level ups
![](Screenshots/encumbrancebar_stims.gif)

## Installation

[Releases are here](https://github.com/mpstark/SPT-PlayerEncumbranceBar/releases). Open zip file and drag `BepInEx` folder into root of your SPT install. This version needs SPT 5.0.

## Configuration

- **Display Breakpoint Text**: If text for each tick mark breakpoint should be displayed

## Building

Needs the .NET 10 SDK and an SPT 5.0 install that has been started once, so that BepInEx has generated `BepInEx\interop`.

```
dotnet build -c Release -p:TarkovDir="<SPT folder with EscapeFromTarkov.exe>"
```

Every build packs `PlayerEncumbranceBar.zip` next to the project file. Add `-p:DeployToGame=true` to also copy the mod into the SPT folder. Without `TarkovDir`, an `SPT 5` folder two levels up is used.

## License

Distributed under the MIT license. See [`LICENSE.txt`](LICENSE.txt) for more details.

## Acknowledgments

- [CJ](https://github.com/CJ-SPT) for letting me hack on [StashSearch](https://github.com/CJ-SPT/StashSearch) as my first SPT modding experience
- [DrakiaXYZ](https://github.com/DrakiaXYZ) for having multiple great mods to look at for examples
- [Arys](https://github.com/Nympfonic) for being awesome
- People in the SPT discord that gave opinions on various things

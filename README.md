# *Sigma Binary*

*The KSP mod that helps you create binary systems*


### Downloads
- [GitHub](https://github.com/Sigma88/Sigma-Binary/releases)
- [CurseForge](https://www.curseforge.com/kerbal/ksp-mods/sigma-binary) (Automatic install available)


### Other Links
- [ChangeLog](https://raw.githubusercontent.com/Sigma88/Sigma-Binary/master/Changelog.txt)
- [Source](https://github.com/Sigma88/Sigma-Binary/)


### Support
If you enjoy my mods, please consider supporting me with a small donation.

[![Donate Pounds](https://i.imgur.com/xBBQy19.png)][£][![Donate Euros](https://i.imgur.com/kKYb2lE.png)][€][![Donate Dollars](https://i.imgur.com/TT1Vymu.png)][$]

[£]: https://www.paypal.com/cgi-bin/webscr?cmd=_donations&business=65VBNHB39BTKG&item_name=Sigma-Binary&currency_code=GBP "Donate Pounds"
[€]: https://www.paypal.com/cgi-bin/webscr?cmd=_donations&business=65VBNHB39BTKG&item_name=Sigma-Binary&currency_code=EUR "Donate Euros"
[$]: https://www.paypal.com/cgi-bin/webscr?cmd=_donations&business=65VBNHB39BTKG&item_name=Sigma-Binary&currency_code=USD "Donate Dollars"


### How To Report A Bug

To report a bug or to ask for support, open an issue on [GitHub](https://github.com/Sigma88/Sigma-Binary/issues).


### How To Install

This mod can be installed and updated automatically using the [CurseForge App](https://curseforge.overwolf.com/).

The stock build supports KSP 1.12.5. The Retooled build supports KSP Retooled 1.13.0 on Unity 6.7. Both builds use [Kopernicus release-257](https://github.com/Kopernicus/Kopernicus/releases/tag/release-257).

For manual installation, use the build for your game version and copy its `GameData/SigmaBinary` folder into your KSP installation.

Keep one copy of `SigmaBinary.dll` in `GameData`. Before upgrading, remove the old Sigma Binary installation from `GameData/SigmaBinary` or, for older releases, `GameData/Sigma/Binary`.

To uninstall, remove `GameData/SigmaBinary`.

### Build from source

Use the .NET SDK 6.0 or later and the matching KSP installation with Kopernicus release-257.

```powershell
dotnet build "[Source]/SigmaBinary/SigmaBinary.csproj" -c Release -p:KspRuntime=Stock "-p:KspGamePath=C:/Games/KSP-1.12.5"
dotnet build "[Source]/SigmaBinary/SigmaBinary.csproj" -c Release -p:KspRuntime=Retooled "-p:KspGamePath=C:/Games/KSP-Retooled"
```

The staged `GameData` folders are under `[Source]/SigmaBinary/bin/Release/net48` for stock and `[Source]/SigmaBinary/bin/Release/netstandard2.1` for Retooled. For a non-Windows layout or a reference-only build, set `KspManagedPath` to the game's managed assembly directory and `KopernicusPluginsPath` to the release's `GameData/Kopernicus/Plugins` directory.


### License
All Rights Reserved

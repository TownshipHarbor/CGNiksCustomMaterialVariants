# CGNiksCustomMaterialVariants for Quest

CGNik's Custom Material Variants v7, built for the Quest client: 12 leathers, 8 canvases and 8 ropes in new colours.

Original: https://github.com/CG-Nik/CGNiksCustomMaterialVariants

## Install

Headset: put these in the headset's Mods folder, or take them from the Download board:

- `CGNiksCustomMaterialVariants.dll` (this build)
- `DyeingAPI.dll`, the Quest build of CGNik's DyeingAPI
- `MateriaLib-Quest.dll`, Circl's own Quest build of MateriaLib, from the v1.4.1 release of https://github.com/Circl-NoE/ATTMateriaLib
- `MaterialDistributionAPI.dll`, the Quest build. The mod runs without it, but it hides the ore side pouch's cloth cover the way the PC mod does

```
/sdcard/Android/data/com.Alta.ATownshipTale/files/MelonLoader/com.Alta.ATownshipTale/Mods/
```

Server: CGNik's own PC `CGNiksCustomMaterialVariants.dll` v7 with `DyeingAPI.dll` v8, `MaterialDistributionAPI.dll` v2, `CustomDistributionAPI.dll` v3 and Circl's `MateriaLib.dll`, as always. A Quest is never a server, so this build is the player side only.

## What the player's side does

The server picks each item's material and sends it as a number. This build puts the 28 materials in the game's material list under the same numbers, names, colours and stats as the PC mod, so a headset draws them. Without it a headset keeps drawing the item's old look.

| Leather | Canvas | Rope |
|---|---|---|
| 37301 Natural | 61791 Light Gray | 35211 White |
| 37302 Charcoal | 61792 Dark Gray | 35212 Light Gray |
| 37303 Mahogany | 61793 White | 35213 Dark Gray |
| 37304 Walnut | 61794 Light Brown | 35214 Black |
| 37305 Wyrm Stomach | 61795 Dark Brown | 35215 Light Brown |
| 37306 Wyrm Back | 61796 Black | 35216 Dark Brown |
| 37307 Crystal Wyrm Face | 61797 Pink | 35217 Pink |
| 37308 Crystal Wyrm Stomach | 61798 Dark Blue | 35218 Dark Blue |
| 37309 Crystal Wyrm Back | | |
| 37310 White | | |
| 37311 Pink | | |
| 37312 Dark Blue | | |

It also registers the mod's 12 dye recipes with DyeingAPI, as the PC mod does on a player's game.

## Differences from the PC DLL

| PC v7 | Quest build |
|---|---|
| Adds each material to a distribution (how often it turns up, by depth and wyrm biome) | Left out: only a server rolls a material, so CustomDistributionAPI is not needed on a headset |
| Takes plain Wyrm Face Leather out of the crystal wyrm's distribution | Left out, same reason |
| Copies a look with `Object.Instantiate<Material>` | Copies it with the plain `Object.Instantiate` and keeps it from `Resources.UnloadUnusedAssets` |
| | Logs one line per material once MateriaLib has listed them |

## Building

`build.ps1` builds `quest\CGNiksCustomMaterialVariants.Quest.csproj` into `build\`. Put LemonLoader's `net8` folder and its generated `Il2CppAssemblies` in `lemon\`, and Circl's `MateriaLib-Quest.dll` and the Quest build of `DyeingAPI.dll` in `lib\`.

## Credits

CGNiksCustomMaterialVariants is by CGNik, under the MIT licence. MateriaLib is by Circl. Quest port by Shadow.

This is an unofficial, fan made mod for A Township Tale. It is not affiliated with or endorsed by the owners or developers of A Township Tale.

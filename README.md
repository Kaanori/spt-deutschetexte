# DeutscheTexte (German texts for SPT)

**Proper German for SPT 5.0**, including all trader conversations, which SPT 5.0 only ships in English. Only useful if you play with the German game language.

> **Auf Deutsch:** Die Mod bringt deutsche Texte in SPT 5.0 – Gegenstände, Aufgaben, Menüs und sämtliche Händlergespräche, die es im Spiel sonst nur auf Englisch gibt. Komischer Satz gefunden? Bitte als [Issue](https://github.com/Kaanori/spt-deutschetexte/issues) oder als Kommentar auf der Forge-Seite melden, am besten mit Screenshot und der Stelle (Gegenstand, Aufgabe, Gespräch mit welchem Händler). Jede Meldung hilft – danke!

## What is translated

| Part | Amount | What it covers |
|---|---|---|
| 💬 **Trader conversations** | all 4,757 lines | In SPT 5.0 the German version is a copy of the English one. The mod replaces it with a real translation |
| 📜 **Quests** | 3,400 texts | Names, objectives and messages |
| 🎒 **Items, menus and more** | about 13,200 texts | Missing, outdated or badly translated texts of the game are filled in and corrected |
| 🧩 **Other mods** | about 2,000 texts | Content of other mods, see the list below |

Names of people, maps, factions and weapons stay English, as in the game's own German version. Rough language stays rough.

## Found a strange sentence? Please report it

With this many texts, something will still read oddly. Please open an [issue](https://github.com/Kaanori/spt-deutschetexte/issues) or leave a comment on the Forge page with the text as you saw it (a screenshot is perfect) and where it was (item, quest, conversation with which trader).

---

## How this mod was made (AI disclosure)

This mod was **programmed by Claude**, an AI assistant made by Anthropic.
**Kaan was the tester**: Kaan has no programming background, played with the mod
on SPT 5.0.0, reported what went wrong, and Claude fixed it. No human programmer
has reviewed the code. It is open source so anyone can check it — if you find a
bug, please open an [issue](https://github.com/Kaanori/spt-deutschetexte/issues).

## Requirements

- SPT 5.0.0 (server). This version does not run on SPT 4.1 - see the older releases for that.

## Installation

1. Download `DeutscheTexte-2.0.0.zip` from the [Releases](https://github.com/Kaanori/spt-deutschetexte/releases) page.
2. Extract it **into your SPT game folder** (the folder that contains `EscapeFromTarkov.exe`).
   The ZIP already has the right layout; the mod ends up in `SPT_Runtime/user/mods/DeutscheTexte/`.
   On Windows, make sure "Extract All" does not add an extra subfolder.
3. Restart the SPT server.

## Uninstall

Delete the mod's files from `SPT_Runtime/user/mods/DeutscheTexte/` (settings: `BepInEx/config/` for client mods) and restart the SPT server.

---

## Other mods whose content is translated

These texts were made for the SPT 4.1 versions of the mods. If a mod is not installed, or has no SPT 5.0 version, its texts are simply not used.

- **Weapons and gear:** Definitive Weapon Variants, WTT – Artem, WTT – Content Backport, WTT – Armory, Russian SF Pack, Epic's All In One, Leg Armor
- **Quests and maps:** Quest Backport, map backports by Manimal
- **Single items or quests of:** AK Resonant, Ref Friendly Quests, Gilded Key Storage, Hideout Backport, NATO Quartermaster, Load Ammo Anim, BlackDiv, Keymaster and CS Gas

Newer versions of these mods can contain texts that are missing here; those appear in English.

## Where the texts come from

The translations were made from the English originals with the help of an AI assistant (Claude). For texts that already had a German version in the game, that version was checked and corrected where it was wrong or unclear. Nothing was copied from other translation mods. The original texts belong to their authors.

## Add your own texts

The files are in `SPT_Runtime/user/mods/DeutscheTexte/`. An update replaces them, so keep a copy.

| File | Content | Key |
|---|---|---|
| `texte-ge.json` | Items, menus and more | SPT's own: template id plus field name |
| `aufgaben-ge.json` | The texts SPT 5.0 stores with each quest (names, objectives, messages, notes) | The quest's text ids |
| `gespraeche-ge.json` | Conversations | The id of the line |

```json
{
  "544fb25a4bdc2dfb738b4567 ShortName": "Verband"
}
```

## Why a mod and not a database edit

The files under `SPT_Data/database` are protected by checksums (`checks.dat`); if you change them, the server no longer starts. SPT also loads the language table only when it is needed, so the mod adds its texts at exactly that moment. The conversations are replaced in memory while the server starts. No game or server file is changed.

## Building from source

Needs the .NET 10 SDK and an SPT 5.0.0 installation (the server DLLs are referenced from there).

```bash
./build.sh             # Linux: build only
./build.sh --install   # build and copy into the game folder
```
```powershell
.\build.ps1            # Windows
.\build.ps1 -Install
```

The game folder is set in `Directory.Build.props` (Windows default `C:/SPT`)
or via the environment variable `SPT_DIR`.

## Support

Bugs and questions: [GitHub issues](https://github.com/Kaanori/spt-deutschetexte/issues).

## License

MIT — see [LICENSE](https://github.com/Kaanori/spt-deutschetexte/blob/main/LICENSE).

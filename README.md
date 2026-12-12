# PPG Translate

People Playground translation mod (BepInEx plugin). 11 languages: English, 简体中文, Español, Français, Português (Brasil), Русский, Deutsch, 日本語, Türkçe, 한국어, Polski.

- Language button in the main menu. The text changes on the spot, no restart.
- Menus, settings, item names and descriptions, map names and labels on items are translated.
- Works with the game's safe mode (BepInEx plugin, no Mod Enabler needed).
- Japanese, Korean and Chinese fonts are included.
- No internet access, no changes to game files or saves.

## Install

Download the x64 archive from Releases, copy everything into the game folder next to `People Playground.exe` and start the game. Full per-language guides are in the [`INSTALL/`](INSTALL/) folder.

## For developers

Harmony patches the text setters of `TMPro.TMP_Text` and `UnityEngine.UI.Text`. Lookup order: exact match, then trimmed and case-insensitive, then templates (`{0}` numbers, `{s}` and `{t}` text), then pieces between rich text tags. Results are cached; every two seconds the plugin also walks the visible UI. Text typed by players (displays, transmitters, input fields) is skipped.

Dictionaries live in `translations/<language>/`, one `English<TAB>translation` pair per line, files load in alphabetical order. Put your own fixes in `50_my.txt`. A new language is one line in `src/Langs.cs` plus a folder.

```
src/            plugin source
translations/   dictionaries
tests/          dictionary tests
tools/          build, fonts, flags, packaging
```

Build:

```
BEPINEX_CORE=/path/BepInEx/core UNITY_DLL=/path/UnityEngine.dll bash tools/build.sh
python3 tools/mkfonts.py . /usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc build/fonts
FLAGS_DIR=/path/flag-icons bash tools/mkflags.sh build/flags
```

## License

Code and dictionaries: MIT, see [LICENSE](LICENSE). Fonts: Noto Sans CJK, SIL Open Font License 1.1 ([fonts/OFL.txt](fonts/OFL.txt)). Flags: [flag-icons](https://github.com/lipis/flag-icons), MIT. Release archives include unmodified BepInEx 5.4.23.5 (LGPL-2.1) with its license in `LICENSES`.

People Playground belongs to Studio Minus. This project is not affiliated with them.

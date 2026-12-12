# PPG Translate

BepInEx-плагин для перевода People Playground. 11 языков: English, 简体中文, Español, Français, Português (Brasil), Русский, Deutsch, 日本語, Türkçe, 한국어, Polski.

- Кнопка выбора языка в главном меню. Текст меняется сразу, без перезапуска.
- Переведены меню, настройки, названия и описания предметов, названия карт, надписи на предметах.
- Работает в безопасном режиме игры (это BepInEx-плагин, Mod Enabler не нужен).
- В комплекте шрифты для японского, корейского и китайского.
- В интернет не лезет, файлы игры и сохранения не трогает.

## Установка

Скачайте x64-архив из Releases, распакуйте содержимое в папку игры рядом с `People Playground.exe`, запустите игру. Инструкции по языкам лежат в [`INSTALL/`](INSTALL/).

## Для разработчиков

Harmony патчит сеттеры текста `TMPro.TMP_Text` и `UnityEngine.UI.Text`. Порядок поиска: точное совпадение, затем обрезка пробелов и регистр, потом шаблоны (`{0}` для чисел, `{s}` и `{t}` для текста), затем куски между rich-text тегами. Результаты кэшируются; раз в две секунды плагин дополнительно проходит по видимому UI. Текст, который вводит игрок (дисплеи, передатчики, поля ввода), не переводится.

Словари лежат в `translations/<язык>/`: одна пара `English<TAB>перевод` на строку, файлы читаются по алфавиту. Свои правки кладите в `50_my.txt`. Новый язык — одна строка в `src/Langs.cs` плюс папка.

```
src/            исходники плагина
translations/   словари
tests/          тесты словарей
tools/          сборка, шрифты, флаги, упаковка
```

Сборка:

```
BEPINEX_CORE=/path/BepInEx/core UNITY_DLL=/path/UnityEngine.dll bash tools/build.sh
python3 tools/mkfonts.py . /usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc build/fonts
FLAGS_DIR=/path/flag-icons bash tools/mkflags.sh build/flags
```

## Лицензии

Код и словари: MIT ([LICENSE](LICENSE)). Шрифты: Noto Sans CJK, SIL Open Font License 1.1 ([fonts/OFL.txt](fonts/OFL.txt)). Флаги: [flag-icons](https://github.com/lipis/flag-icons), MIT. В релизных архивах лежит немодифицированный BepInEx 5.4.23.5 (LGPL-2.1) со своей лицензией в `LICENSES`.

People Playground принадлежит Studio Minus. Этот проект с ними не связан.

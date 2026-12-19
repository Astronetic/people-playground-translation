# PPG Translate

BepInEx-плагин, который переводит People Playground. Доступно 11 языков: English, 简体中文, Español, Français, Português (Brasil), Русский, Deutsch, 日本語, Türkçe, 한국어, Polski.

В главном меню появляется кнопка выбора языка. Переключил язык, а текст поменялся сразу, без перезапуска. Переводит меню, настройки, названия и описания предметов, карты, надписи на предметах. В безопасном режиме игры работает, Mod Enabler не нужен. Для японского, корейского и китайского в комплекте лежат шрифты. В интернет не лезет и к файлам игры или сохранениям не прикасается.

## Установка

Берёте x64-архив из Releases и распаковываете его содержимое в папку игры рядом с `People Playground.exe`. Инструкции по языкам лежат в [`INSTALL/`](INSTALL/).

## Для разработчиков

Harmony патчит сеттеры текста `TMPro.TMP_Text` и `UnityEngine.UI.Text`. Перевод ищется в таком порядке: точное совпадение, потом обрезка пробелов и регистр, потом шаблоны (`{0}` для чисел, `{s}` и `{t}` для текста), потом куски между rich-text тегами. Результаты кэшируются. Раз в две секунды плагин ещё раз проходит по видимому UI на случай пропусков, но текст, который вводит игрок (дисплеи, передатчики, поля ввода), не трогает.

Словари лежат в `translations/<язык>/`: одна пара `English<TAB>перевод` на строку, файлы читаются по алфавиту. Свои правки можно класть в `50_my.txt`. Новый язык добавляется одной строкой в `src/Langs.cs` и папкой со словарём.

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

Взято за основу из [этого репозитория](https://github.com/teohanki/people-playground-translation).
P.S В этом репозитерии удалена просьба доната
## Лицензии

Код и словари: MIT ([LICENSE](LICENSE)). Шрифты: Noto Sans CJK, SIL Open Font License 1.1 ([fonts/OFL.txt](fonts/OFL.txt)). Флаги: [flag-icons](https://github.com/lipis/flag-icons), MIT. В релизных архивах лежит немодифицированный BepInEx 5.4.23.5 (LGPL-2.1) со своей лицензией в `LICENSES`.

People Playground принадлежит Studio Minus. Этот проект с ними не связан.

## Скриншоты

![Скриншот 1](screenshots/1.png)
![Скриншот 2](screenshots/2.png)

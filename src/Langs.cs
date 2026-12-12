using System;

namespace PPGTranslate
{
    public sealed class Lang
    {
        public string Code;
        public string Name;
        public string Font;
        public string[] System;
        public string Language;
        public string Back;

        public Lang(string code, string name, string font, string[] system, string language, string back)
        {
            Code = code;
            Name = name;
            Font = font;
            System = system;
            Language = language;
            Back = back;
        }
    }

    public static class Langs
    {
        public static readonly Lang English = new Lang("en", "English", null, new[] { "English" }, "language", "back");

        public static readonly Lang[] All =
        {
            English,
            new Lang("zh-Hans", "简体中文", "zh", new[] { "ChineseSimplified", "Chinese" }, "语言", "返回"),
            new Lang("es", "Español", null, new[] { "Spanish" }, "idioma", "atrás"),
            new Lang("fr", "Français", null, new[] { "French" }, "langue", "retour"),
            new Lang("pt-BR", "Português (Brasil)", null, new[] { "Portuguese" }, "idioma", "voltar"),
            new Lang("ru", "Русский", null, new[] { "Russian" }, "язык", "назад"),
            new Lang("de", "Deutsch", null, new[] { "German" }, "sprache", "zurück"),
            new Lang("ja", "日本語", "ja", new[] { "Japanese" }, "言語", "戻る"),
            new Lang("tr", "Türkçe", null, new[] { "Turkish" }, "dil", "geri"),
            new Lang("ko", "한국어", "ko", new[] { "Korean" }, "언어", "뒤로"),
            new Lang("pl", "Polski", null, new[] { "Polish" }, "język", "wstecz"),
        };

        public static Lang Find(string code)
        {
            if (string.IsNullOrEmpty(code)) return null;
            foreach (Lang l in All)
                if (string.Equals(l.Code, code.Trim(), StringComparison.OrdinalIgnoreCase)) return l;
            return null;
        }

        public static Lang FromSystem(string systemLanguage)
        {
            foreach (Lang l in All)
                foreach (string s in l.System)
                    if (s == systemLanguage) return l;
            return English;
        }
    }
}

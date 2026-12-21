using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace XytlxGlyphDeck {
    public sealed class StyleChoice {
        public string Family {get; private set;}
        public int Pixels {get; private set;}
        // Only a constrained, quoted local font name is inserted into the template.
        public static bool Allowed(string family) {
            return family != null && Regex.IsMatch(family, @"\A[\p{L}\p{M}\p{N} _().-]{1,90}\z")
                && family.Trim().Length == family.Length;
        }
        public StyleChoice(string family, int pixels) {
            if (!Allowed(family) || pixels < 11 || pixels > 16)
                throw new InvalidDataException("请从本机字体列表中选择字体，字号限 11 至 16 px。");
            Family = family;
            Pixels = pixels;
        }
        const string Selector = @".monaco-workbench .menubar .menubar-menu-title:not(.toolbar-toggle-more):not(.codicon),
.monaco-workbench .monaco-menu .action-label:not(.codicon),
.monaco-workbench .monaco-menu .keybinding,
.monaco-workbench .part.titlebar .window-title,
.monaco-workbench .part.sidebar .title-label h2,
.monaco-workbench .part.sidebar .pane-header .title,
.monaco-workbench .part.sidebar .monaco-list-row .monaco-icon-label .label-name,
.monaco-workbench .part.auxiliarybar .monaco-list-row .monaco-icon-label .label-name,
.monaco-workbench .part.editor .tabs-container .tab .tab-label a,
.monaco-workbench .part.editor .tabs-container .tab .tab-label .label-name,
.monaco-workbench .part.statusbar .statusbar-item .statusbar-item-label,
.monaco-workbench .quick-input-widget .monaco-list-row .label-name";
        public string Suffix() {
            return "\n/* XytlxGlyphDeck 1 " + Pixels.ToString(CultureInfo.InvariantCulture) + " " + Family + " */\n" +
                Selector.Replace("\r","") + " {\n  font-family: \"" + Family +
                "\", \"Segoe UI\", \"Microsoft YaHei UI\", sans-serif !important;\n  font-size: " +
                Pixels.ToString(CultureInfo.InvariantCulture) + "px !important;\n}\n";
        }
        public static StyleChoice Parse(byte[] file, int offset) {
            if(file.Length == offset) return null;
            string tail = Encoding.UTF8.GetString(file,offset,file.Length-offset);
            var match = Regex.Match(tail, @"\A\n/\* XytlxGlyphDeck 1 (1[1-6]) (.+?) \*/\n");
            if(match.Success) {
                var style = new StyleChoice(match.Groups[2].Value, int.Parse(match.Groups[1].Value,CultureInfo.InvariantCulture));
                if(style.Suffix() == tail) return style;
            }
            throw new InvalidDataException("发现未知样式，已保留当前文件。请在新文件夹用原版 ZIP 重建。");
        }
    }
}

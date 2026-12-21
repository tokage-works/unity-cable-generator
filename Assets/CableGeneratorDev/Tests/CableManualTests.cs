using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace TokageWorks
{
    /// <summary>
    /// 日本語と英語のマニュアルが、同じ形で、同じ画面の名前を使っていることを確かめる。
    /// 片方だけ直すと落ちるので、マニュアルを直すときは両方を直す（AGENTS.md）。
    /// </summary>
    public class CableManualTests
    {
        private static string ManualPath(string name) =>
            Path.Combine(Path.GetDirectoryName(Application.dataPath), "Packages/works.tokage.cable-generator/Manual", name);

        private static string Read(string name) => File.ReadAllText(ManualPath(name)).Replace("\r\n", "\n");

        /// <summary>見出しの深さ、部の区切り、HTML だけの図、折りたたみを、出てくる順に並べる（コードの中は見ない）</summary>
        private static List<string> Outline(string markdown)
        {
            var outline = new List<string>();
            bool fence = false;
            foreach (string line in markdown.Split('\n'))
            {
                if (line.StartsWith("```")) { fence = !fence; continue; }
                if (fence) continue;
                Match heading = Regex.Match(line, "^(#+) ");
                if (heading.Success) outline.Add("h" + heading.Groups[1].Value.Length);
                else if (line.StartsWith("<!-- part:")) outline.Add("part");
                else if (line.StartsWith("<!-- fig:")) outline.Add(line.Trim());
                else if (line.Trim() == "<details>") outline.Add("details");
            }
            return outline;
        }

        [Test]
        public void EnglishManual_HasTheSameOutlineAsJapanese()
        {
            List<string> ja = Outline(Read("CableGenerator_Manual.md"));
            List<string> en = Outline(Read("CableGenerator_Manual.en.md"));
            Assert.Greater(ja.Count, 50, "見出しが拾えていない");
            for (int i = 0; i < Mathf.Min(ja.Count, en.Count); i++)
                Assert.AreEqual(ja[i], en[i], $"{i + 1} 番目の見出し・図・折りたたみが違います（日本語 {ja.Count} 個、英語 {en.Count} 個）");
            Assert.AreEqual(ja.Count, en.Count, "見出し・図・折りたたみの数が違います");
        }

        [Test]
        public void EnglishManual_UsesTheEnglishNamesOfTheButtonsAndFields()
        {
            // 訳の表で、文脈なしで訳した 1 行の文（画面の名前）
            var english = new Dictionary<string, string>();
            string table = File.ReadAllText(Path.Combine(CableTextCatalog.EditorFolder(), "Text/en.tsv"));
            foreach (string raw in table.Split('\n'))
            {
                string[] cells = raw.TrimEnd('\r').Split('\t');
                if (cells.Length < 3 || cells[0].StartsWith("#") || cells[1].Length > 0 || cells[2].Trim().Length == 0) continue;
                if (cells[2].Contains("\\") || cells[2].Contains("{")) continue;
                english[cells[0]] = cells[2].Trim();
            }
            string ja = Read("CableGenerator_Manual.md");
            string en = Squash(Read("CableGenerator_Manual.en.md"));
            var missing = new List<string>();
            var seen = new HashSet<string>();
            int checkedCount = 0;
            foreach (Match m in Regex.Matches(ja, "「([^「」\n]{1,40})」"))
            {
                string label = m.Groups[1].Value;
                if (!english.TryGetValue(label, out string translated)) continue;
                checkedCount++;
                // 英語のマニュアルでも日本語のまま書いた名前（古い版の名前など）は、そのままでよい
                if (en.Contains(Squash(translated)) || en.Contains(label)) continue;
                if (seen.Add(label)) missing.Add($"「{label}」→ \"{translated}\"");
            }
            Assert.Greater(checkedCount, 100, "画面の名前が拾えていない");
            Assert.IsEmpty(missing, "英語のマニュアルに、画面の英語の名前がありません:\n" + string.Join("\n", missing));
        }

        // 空白の続きを 1 つにする（「3　置き方」の訳「3  Lay style」と、マニュアルの「3 Lay style」を同じに見る）
        private static string Squash(string text) => Regex.Replace(text, "[ \u3000]+", " ");
    }
}

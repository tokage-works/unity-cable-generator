using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace TokageWorks.Tests
{
    /// <summary>
    /// 「AI 連携」をインストール・アンインストールする（CableAiGuide）。本当のプロジェクトには書かず、一時フォルダをプロジェクトのフォルダの代わりにして確かめる
    /// </summary>
    public class CableAiGuideInstallTests
    {
        private string root;

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Application.temporaryCachePath, "CableAiGuideTest_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            CableAiGuide.SetRootForTests(root);
        }

        [TearDown]
        public void TearDown()
        {
            CableAiGuide.SetRootForTests(null);
            L.SetOverride(null);
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }

        private string FileOf(string folder) { return Path.Combine(root, CableAiGuide.FileIn(folder)); }

        [Test]
        public void Targets_AreTheFoldersTheAgentsRead()
        {
            Assert.AreEqual(".claude/skills", CableAiGuide.TARGETS[0].folder);
            Assert.AreEqual(".agents/skills", CableAiGuide.TARGETS[1].folder);
            Assert.AreEqual(".claude/skills/procedural-cable-generator/SKILL.md", CableAiGuide.FileIn(".claude/skills"));
        }

        [Test]
        public void Install_WritesAShortFileThatPointsToTheGuide()
        {
            Assert.IsFalse(CableAiGuide.IsInstalled(".claude/skills"));
            Assert.AreEqual(CableAiGuide.Result.Installed, CableAiGuide.Install(".claude/skills"));
            Assert.IsTrue(CableAiGuide.IsInstalled(".claude/skills"));
            Assert.IsFalse(CableAiGuide.IsInstalled(".agents/skills"), "選んだ所にだけ入る");

            string text = File.ReadAllText(FileOf(".claude/skills"));
            StringAssert.StartsWith("---\nname: procedural-cable-generator\ndescription: ", text);
            StringAssert.Contains(CableAiGuide.MARK, text);
            // 本文の場所は、プロジェクトのフォルダからの場所で書く（PC のフォルダの名前を入れない）
            string guide = CableAiGuide.GuidePath();
            StringAssert.EndsWith("/AI/SKILL.md", guide);
            Assert.IsFalse(Path.IsPathRooted(guide), guide);
            StringAssert.Contains("`" + guide + "`", text);
            Assert.Less(text.Split('\n').Length, 20, "場所を指すだけの短いファイル");

            // 先頭の説明は、ガイドの本文と同じ
            string full = Path.Combine(Path.GetDirectoryName(Application.dataPath), guide);
            string description = System.Array.Find(File.ReadAllLines(full), line => line.StartsWith("description:"));
            StringAssert.Contains("\n" + description + "\n", text);
        }

        [Test]
        public void Install_InEnglish_PointsToTheEnglishGuide()
        {
            L.SetOverride("en");
            Assert.AreEqual(CableAiGuide.Result.Installed, CableAiGuide.Install(".agents/skills"));
            string text = File.ReadAllText(FileOf(".agents/skills"));
            StringAssert.Contains("/AI/SKILL.en.md`", text);
            StringAssert.Contains("description: Make cable meshes", text);
            StringAssert.Contains("/AI/SKILL.en.md", CableAiGuide.Prompt());
        }

        [Test]
        public void Uninstall_RemovesOnlyWhatThisToolMade()
        {
            CableAiGuide.Install(".claude/skills");
            // 利用者のほかのスキルは残る
            string mine = Path.Combine(root, ".claude/skills/my-skill");
            Directory.CreateDirectory(mine);
            File.WriteAllText(Path.Combine(mine, "SKILL.md"), "mine");

            Assert.AreEqual(CableAiGuide.Result.Removed, CableAiGuide.Uninstall(".claude/skills"));
            Assert.IsFalse(Directory.Exists(Path.Combine(root, ".claude/skills/" + CableAiGuide.FOLDER)));
            Assert.IsTrue(File.Exists(Path.Combine(mine, "SKILL.md")));

            // 何も残らないときは、作ったフォルダも消える
            CableAiGuide.Install(".agents/skills");
            Assert.AreEqual(CableAiGuide.Result.Removed, CableAiGuide.Uninstall(".agents/skills"));
            Assert.IsFalse(Directory.Exists(Path.Combine(root, ".agents")));
        }

        [Test]
        public void FileThatIsNotOurs_IsNeitherOverwrittenNorDeleted()
        {
            string path = FileOf(".claude/skills");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "利用者が自分で書いたファイル");

            Assert.IsFalse(CableAiGuide.IsInstalled(".claude/skills"));
            Assert.AreEqual(CableAiGuide.Result.NotOurs, CableAiGuide.Install(".claude/skills"));
            Assert.AreEqual(CableAiGuide.Result.NotOurs, CableAiGuide.Uninstall(".claude/skills"));
            Assert.AreEqual("利用者が自分で書いたファイル", File.ReadAllText(path));
        }

        [Test]
        public void OtherFolder_IsRememberedAndStaysInsideTheProject()
        {
            string picked = Path.Combine(root, "tools", "skills");
            Directory.CreateDirectory(picked);
            Assert.AreEqual(CableAiGuide.Result.Installed, CableAiGuide.InstallOther(picked, out string folder));
            Assert.AreEqual("tools/skills", folder);
            CollectionAssert.AreEqual(new[] { "tools/skills" }, CableAiGuide.Others());
            CollectionAssert.AreEqual(new[] { "tools/skills" }, CableAiGuide.InstalledFolders());

            // 外すと一覧からも消える。自分で選んだフォルダそのものは、空になっても消さない
            Assert.AreEqual(CableAiGuide.Result.Removed, CableAiGuide.Uninstall("tools/skills"));
            CollectionAssert.IsEmpty(CableAiGuide.Others());
            Assert.IsTrue(Directory.Exists(picked));

            // プロジェクトの外には入れない
            string outside = Path.GetDirectoryName(root);
            Assert.AreEqual(CableAiGuide.Result.OutsideProject, CableAiGuide.InstallOther(outside, out folder));
            Assert.AreEqual(CableAiGuide.Result.OutsideProject, CableAiGuide.Install("../elsewhere"));
            Assert.IsFalse(Directory.Exists(Path.Combine(outside, CableAiGuide.FOLDER)));
        }

        [Test]
        public void Refresh_RewritesInstalledFilesForTheCurrentLanguage()
        {
            CableAiGuide.Install(".claude/skills");
            Assert.AreEqual(0, CableAiGuide.RefreshInstalled(), "同じなら書かない");
            L.SetOverride("en");
            Assert.AreEqual(1, CableAiGuide.RefreshInstalled());
            StringAssert.Contains("/AI/SKILL.en.md`", File.ReadAllText(FileOf(".claude/skills")));
        }

        [Test]
        public void Summary_SaysWhereItIsInstalled()
        {
            Assert.AreEqual("未インストール", CableEditSession.AiIntegrationSummary(CableAiGuide.InstalledFolders()));
            Assert.AreEqual("インストール…", CableEditSession.AiIntegrationOpenButton(CableAiGuide.InstalledFolders()));
            CableAiGuide.Install(".claude/skills");
            Assert.AreEqual("Claude Code にインストール済み", CableEditSession.AiIntegrationSummary(CableAiGuide.InstalledFolders()));
            Assert.AreEqual("変更・アンインストール…", CableEditSession.AiIntegrationOpenButton(CableAiGuide.InstalledFolders()));
            CableAiGuide.Install(".agents/skills");
            Assert.AreEqual("2 か所にインストール済み", CableEditSession.AiIntegrationSummary(CableAiGuide.InstalledFolders()));
        }

        [Test]
        public void DialogRows_ShowEachAiWithWhatTheButtonDoes()
        {
            var rows = CableEditSession.AiIntegrationRows();
            Assert.AreEqual(2, rows.Count, "決まった AI は 2 つ");
            Assert.AreEqual("Claude Code", rows[0].name);
            Assert.AreEqual(".claude/skills/procedural-cable-generator/SKILL.md", rows[0].file, "できるファイルを先に見せる");
            Assert.AreEqual("未インストール", rows[0].status);
            Assert.AreEqual("インストール", rows[0].button);

            CableAiGuide.Install(".claude/skills");
            Assert.AreEqual(CableAiGuide.Result.Installed, CableAiGuide.InstallOther(Path.Combine(root, ".github/skills"), out string other));
            rows = CableEditSession.AiIntegrationRows();
            Assert.AreEqual("インストール済み", rows[0].status);
            Assert.AreEqual("アンインストール", rows[0].button);
            Assert.AreEqual("未インストール", rows[1].status, "選んだ所にだけ入る");
            Assert.AreEqual(3, rows.Count, "そのほかの場所でインストールした所も、外せるよう行に出る");
            Assert.AreEqual(".github/skills", rows[2].folder);
            Assert.AreEqual("アンインストール", rows[2].button);
        }

        [Test]
        public void MainMenu_IsOneItemThatOpensTheDialog()
        {
            // サブメニューで、押すとすぐ入れる・外す形にはしない（何が起きるのか分からなかった）。マニュアルと README もこの名前で書いている
            var paths = new System.Collections.Generic.List<string>();
            foreach (var method in typeof(CableAiIntegrationWindow).GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
                foreach (UnityEditor.MenuItem item in method.GetCustomAttributes(typeof(UnityEditor.MenuItem), false)) paths.Add(item.menuItem);
            CollectionAssert.AreEqual(new[] { "Tools/TokageWorks/Install AI Integration (Claude Code, Codex, Cursor)..." }, paths);
            string manual = File.ReadAllText(Path.Combine(Path.GetDirectoryName(Application.dataPath), "Packages/works.tokage.cable-generator/Manual/CableGenerator_Manual.md"));
            StringAssert.Contains("`Tools > TokageWorks > Install AI Integration (Claude Code, Codex, Cursor)...`", manual);
        }

        [Test]
        public void Notes_SayWhatHappenedAndWhatToDoNext()
        {
            string file = CableAiGuide.FileIn(".claude/skills");
            StringAssert.Contains("このプロジェクトのケーブルを配線して", CableEditSession.AiIntegrationNote(CableAiGuide.Result.Installed, file, out UnityEditor.MessageType type));
            Assert.AreEqual(UnityEditor.MessageType.Info, type);
            StringAssert.Contains(file, CableEditSession.AiIntegrationNote(CableAiGuide.Result.Removed, file, out type));
            Assert.AreEqual(UnityEditor.MessageType.Info, type);
            // できなかったときも、ダイアログの中に理由を出す（別のダイアログを重ねない）
            foreach (CableAiGuide.Result result in new[] { CableAiGuide.Result.NotOurs, CableAiGuide.Result.OutsideProject, CableAiGuide.Result.NoGuide, CableAiGuide.Result.Failed })
            {
                Assert.IsNotEmpty(CableEditSession.AiIntegrationNote(result, file, out type), result.ToString());
                Assert.AreNotEqual(UnityEditor.MessageType.Info, type, result.ToString());
            }
        }
    }
}

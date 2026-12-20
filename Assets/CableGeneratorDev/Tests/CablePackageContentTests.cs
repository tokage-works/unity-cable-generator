using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor.Compilation;

namespace TokageWorks
{
    /// <summary>
    /// 配布するパッケージのファイルに、作った PC のフォルダのパス（「E:\…」「C:\Users\…」）が残っていないことを確かめる。
    /// fbx は書き出したときのテクスチャのパスを持つことがあり、作者のフォルダ名が配布物に入っていた（1.2.0-beta.1 まで）。
    /// </summary>
    public class CablePackageContentTests
    {
        // ドライブ名から始まり、フォルダが 1 つ以上続く絶対パス（「E:\フォルダ\」）。
        // 前が英字のもの（訳の「project:\n」など）と、画像の圧縮したバイトがたまたま「t:\h」に見えるものは拾わない
        private static readonly Regex DRIVE_PATH = new Regex(@"(?<![A-Za-z])[A-Za-z]:[\\/][A-Za-z0-9_ .-]{2,}[\\/]", RegexOptions.Compiled);
        private static readonly Regex USERS_FOLDER = new Regex(@"[\\/]Users[\\/]", RegexOptions.Compiled);

        [Test]
        public void PackageFiles_HaveNoLocalFolderPaths()
        {
            string asmdef = CompilationPipeline.GetAssemblyDefinitionFilePathFromAssemblyName("TokageWorks.CableGenerator.Editor");
            string root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(asmdef), ".."));
            Assert.IsTrue(File.Exists(Path.Combine(root, "package.json")), "パッケージの場所が分からない: " + root);

            string[] files = Directory.GetFiles(root, "*", SearchOption.AllDirectories);
            Assert.Greater(files.Length, 100, "ファイルを拾えていない");
            var found = new List<string>();
            foreach (string file in files)
            {
                // 1 バイトずつ文字にして探す（fbx などのバイナリの中の文字列も拾う）
                string text = Encoding.GetEncoding("ISO-8859-1").GetString(File.ReadAllBytes(file));
                foreach (Regex re in new[] { DRIVE_PATH, USERS_FOLDER })
                {
                    Match m = re.Match(text);
                    if (!m.Success) continue;
                    int start = Math.Max(0, m.Index - 10);
                    string around = text.Substring(start, Math.Min(60, text.Length - start)).Replace("\n", " ").Replace("\r", " ").Replace("\0", " ");
                    found.Add(file.Substring(root.Length + 1).Replace('\\', '/') + "：" + around);
                    break;
                }
            }
            Assert.IsEmpty(found, "配布するファイルに PC のフォルダのパスがある:\n" + string.Join("\n", found));
        }
    }
}

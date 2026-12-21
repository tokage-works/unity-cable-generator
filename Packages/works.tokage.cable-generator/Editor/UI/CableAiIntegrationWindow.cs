#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TokageWorks
{
    /// <summary>
    /// 「AI 連携」のダイアログ（メインメニューの Tools > TokageWorks > Install AI Integration と、ウィンドウの最初の画面の「AI 連携」の行から開く）。
    /// 何が起きるかを説明してから、使っている AI を選んでインストール・アンインストールする。
    /// 入れる・外す操作は CableAiGuide、出す文と状態は CableEditSession.Screen.cs にある
    /// </summary>
    internal sealed class CableAiIntegrationWindow : EditorWindow
    {
        private const string MENU_PATH = "Tools/TokageWorks/Install AI Integration...";

        private List<CableEditSession.AiIntegrationRow> rows;
        private double checkedAt;
        private int stamp = -1;
        // 知らせは文でなく結果で覚え、出すたびに文を作る（開いたまま言語を変えると、前の言語の文が残っていた）
        private System.Func<(string text, MessageType type)> note;
        private Vector2 scroll;
        private GUIStyle titleStyle;

        [MenuItem(MENU_PATH, false, 140)]
        public static void Open()
        {
            var window = GetWindow<CableAiIntegrationWindow>(true, "AI Integration", true);
            window.minSize = new Vector2(440f, 460f);
            window.note = null;
            window.rows = null;
            window.Show();
        }

        /// <summary>
        /// エディターを開いたとき、もう入れてあるファイルを、いまのパッケージの場所に合わせ直す
        /// （パッケージの入れ方を変えると、本文の場所が変わる）。入れていなければ何もしない
        /// </summary>
        [InitializeOnLoadMethod]
        private static void RefreshOnLoad()
        {
            EditorApplication.delayCall += () => CableAiGuide.RefreshInstalled();
        }

        private void OnFocus() { rows = null; }

        private void OnGUI()
        {
            // 外でファイルを消したときにも合うよう、1 秒ごとに見直す（ファイルを数個読むだけ）
            if (rows == null || Event.current.type == EventType.Layout
                && (stamp != L.Version || EditorApplication.timeSinceStartup - checkedAt > 1.0)) Refresh();

            // 横にはスクロールさせない（折り返す文が窓の幅に収まるよう、中身の幅を窓に合わせる）
            scroll = EditorGUILayout.BeginScrollView(scroll, false, false, GUIStyle.none, GUI.skin.verticalScrollbar, GUIStyle.none);
            EditorGUILayout.BeginVertical(GUILayout.Width(position.width - 20f));
            EditorGUILayout.Space(6f);
            if (titleStyle == null) titleStyle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 15 };
            EditorGUILayout.LabelField(Text(L.T("AI 連携のインストール")), titleStyle, GUILayout.Height(22f));
            EditorGUILayout.LabelField(Text(L.T("Claude Code などの AI に頼むだけで、ケーブルを配線できるようにします。AI は自分で用意したものを使います（このツールに AI は入っていません）。")), EditorStyles.wordWrappedLabel);
            EditorGUILayout.Space(2f);
            EditorGUILayout.LabelField(Text(L.T("インストールすると、このプロジェクトの中に、AI 向けの使い方の場所を書いた小さなファイルが 1 つできます。シーンやアセットは変わりません。アンインストールすると、そのファイルを消します。")), EditorStyles.wordWrappedMiniLabel);

            EditorGUILayout.Space(10f);
            EditorGUILayout.LabelField(Text(L.T("1  使っている AI を選ぶ")), EditorStyles.boldLabel);
            for (int i = 0; i < rows.Count; i++) DrawRow(rows[i], i);
            DrawOtherRow();

            EditorGUILayout.Space(10f);
            EditorGUILayout.LabelField(Text(L.T("2  AI に頼む")), EditorStyles.boldLabel);
            EditorGUILayout.LabelField(Text(L.T("インストールしたら、AI との新しい会話で「このプロジェクトのケーブルを配線して」のように頼みます。")), EditorStyles.wordWrappedLabel);
            EditorGUILayout.Space(2f);
            EditorGUILayout.LabelField(Text(L.T("フォルダを読み込まない AI（ブラウザのチャットなど）には、下のボタンでコピーした文を貼って頼みます。")), EditorStyles.wordWrappedMiniLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(L.T("AI に渡す文をコピー"), GUILayout.ExpandWidth(false))) CopyPrompt();
                CableGuiProbe.Mark("ai-copy");
                GUILayout.FlexibleSpace();
            }

            if (note != null)
            {
                (string text, MessageType type) = note();
                EditorGUILayout.Space(10f);
                EditorGUILayout.HelpBox(Text(text), type);
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                if (GUILayout.Button(L.T("閉じる"), L.Width(80f, L.T("閉じる")))) { Close(); GUIUtility.ExitGUI(); }
                CableGuiProbe.Mark("ai-close");
            }
            EditorGUILayout.Space(6f);
        }

        private void DrawRow(CableEditSession.AiIntegrationRow row, int index)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label(row.name, EditorStyles.boldLabel);
                    GUILayout.FlexibleSpace();
                    GUILayout.Label(row.status, row.installed ? EditorStyles.boldLabel : EditorStyles.label);
                    if (GUILayout.Button(row.button, L.Width(110f, row.button)))
                    {
                        string folder = row.folder;
                        ShowResult(row.installed ? CableAiGuide.Uninstall(folder) : CableAiGuide.Install(folder), folder);
                        GUIUtility.ExitGUI();
                    }
                    CableGuiProbe.Mark("ai-row-" + index);
                }
                EditorGUILayout.LabelField(row.installed ? L.F("ファイル：{0}", row.file) : L.F("できるファイル：{0}", row.file), EditorStyles.wordWrappedMiniLabel);
            }
        }

        private void DrawOtherRow()
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label(L.T("そのほかの AI"), EditorStyles.boldLabel);
                    GUILayout.FlexibleSpace();
                    string label = L.T("フォルダを選んでインストール…");
                    if (GUILayout.Button(label, L.Width(190f, label)))
                    {
                        PickOther();
                        GUIUtility.ExitGUI();
                    }
                    CableGuiProbe.Mark("ai-other");
                }
                EditorGUILayout.LabelField(Text(L.T("AI が読み込むフォルダを、プロジェクトの中から選びます。")), EditorStyles.wordWrappedMiniLabel);
            }
        }

        private void PickOther()
        {
            string picked = EditorUtility.OpenFolderPanel(L.T("AI が読み込むフォルダを選ぶ（プロジェクトの中）"), CableAiGuide.ProjectRoot, "");
            if (string.IsNullOrEmpty(picked)) return;
            CableAiGuide.Result result = CableAiGuide.InstallOther(picked, out string folder);
            ShowResult(result, folder);
        }

        private void CopyPrompt()
        {
            string prompt = CableAiGuide.Prompt();
            if (prompt == null) { ShowResult(CableAiGuide.Result.NoGuide, null); return; }
            EditorGUIUtility.systemCopyBuffer = prompt;
            note = () => (CableEditSession.AiCopyNote(prompt), MessageType.Info);
            Debug.Log(note().text);
        }

        /// <summary>結果をダイアログの下に出す。うまくいったときは Console にも書く</summary>
        private void ShowResult(CableAiGuide.Result result, string folder)
        {
            string file = folder != null ? CableAiGuide.FileIn(folder) : null;
            note = () => (CableEditSession.AiIntegrationNote(result, file, out MessageType kind), kind);
            (string text, MessageType type) = note();
            if (type == MessageType.Info) Debug.Log(text);
            else Debug.LogWarning(text);
            rows = null;
            Repaint();
        }

        /// <summary>
        /// 日本語の文は、半角スペースの所で折り返さないようにする（「AI」の後ろで切れて「AI／との新しい会話で」となっていた）。
        /// 改行しない空白に替えると、日本語の文字の間で折り返す
        /// </summary>
        private static string Text(string text)
        {
            return L.Current == L.JAPANESE && text != null ? text.Replace(' ', '\u00A0') : text;
        }

        private void Refresh()
        {
            rows = CableEditSession.AiIntegrationRows();
            stamp = L.Version;
            checkedAt = EditorApplication.timeSinceStartup;
        }
    }
}
#endif

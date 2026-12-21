#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TokageWorks
{
    /// <summary>
    /// 保存済みのケーブルの、端子・プリセットの替え直しと、メッシュだけの作り直し。
    /// 公開の入口は CableAutoRouter（ChangeReport・RemeshReport・RemeshUnderReport）にあり、ここへ転送する。
    /// 上書きはその場でディスクに保存するので、Undo ではなく控え（CableBackup）で戻す
    /// </summary>
    internal static class CableChanger
    {
        /// <summary>端子やプリセットを替える。中間点・留める点・巻きつけは残し、形をなじませ直す。色だけならメッシュだけ作り直す</summary>
        internal static CableAutoRouter.Result Change(GameObject cable, CableChange change)
        {
            string label = cable != null ? cable.name : "(null)";
            CableData asset;
            if (cable == null || !CableAssetBaker.TryFindAsset(cable, out asset)) return Failed(cable, label, L.T("Bake 済みのケーブルではありません。"));
            if (change == null || change.IsEmpty) return CableAutoRouter.Make(cable, CableAutoRouter.ResultKind.Unchanged, L.F("{0}: 変更なし", label));

            CableSettings settings = asset.settings.Clone();
            string error;
            if (!TryApply(change, settings, out error)) return Failed(cable, label, error);
            string before = JsonUtility.ToJson(asset.settings);
            if (JsonUtility.ToJson(settings) == before) return CableAutoRouter.Make(cable, CableAutoRouter.ResultKind.Unchanged, L.F("{0}: 変更なし", label));

            // スクリプトで作ったケーブルは、作ったときの記録（routeJson）も替える。あとで作り直しても、替えた設定のまま
            CableConnection record = null;
            if (CableRegenerator.HasScriptRecord(asset))
            {
                record = JsonUtility.FromJson<CableConnection>(asset.routeJson);
                if (record == null) return Failed(cable, label, L.T("記録を読めませんでした。"));
                UpdateRecord(record, change);
            }

            // 色だけなら、形は変えずにメッシュとマテリアルだけ直す
            CableSettings colorBack = settings.Clone();
            colorBack.color = asset.settings.color;
            colorBack.connectorColor = asset.settings.connectorColor;
            if (JsonUtility.ToJson(colorBack) == before)
            {
                CableBackup.Begin(L.F("端子・プリセットの変更: {0}", label));
                CableBackup.Add(asset);
                asset.settings = settings;
                if (record != null) asset.routeJson = JsonUtility.ToJson(record);
                if (!CableAssetBaker.Remesh(asset, cable)) return Failed(cable, label, L.T("BakeUpdate に失敗しました。"));
                return CableAutoRouter.Make(cable, CableAutoRouter.ResultKind.Remeshed, L.F("{0}: 色を替えた（形はそのまま）", label));
            }

            // つなぐ先は、作り直しと同じ探し方で探す（アセットとスクリプトの記録のパスが食い違っていても見つかる）
            CableAutoRouter.RegeneratePlan plan = null;
            if (CableRegenerator.CanRegenerate(asset))
            {
                plan = CableRegenerator.Plan(cable);
                if (plan.kind == CableAutoRouter.RegenerateKind.Fail || plan.kind == CableAutoRouter.RegenerateKind.Skip) return Failed(cable, label, plan.note);
            }
            bool handEdited = asset.shapeEdited;
            if (asset.userPinned != null)
            {
                foreach (bool pinned in asset.userPinned) handEdited |= pinned;
            }

            string message;
            CableData working = record != null
                ? CableAutoRouter.Solve(record, asset, out message, plan != null ? plan.from : null, plan != null ? plan.to : null, settings)
                : CableAutoRouter.SolveFromAsset(asset, cable, out message, settings);
            if (working == null) return Failed(cable, label, message);
            try
            {
                if (plan != null)
                {
                    CableRegenerator.SyncRecord(working, plan);
                    if (!CableRegenerator.MeasureEnd(working, true, plan.from).Matches || !CableRegenerator.MeasureEnd(working, false, plan.to).Matches)
                    {
                        return Failed(cable, label, L.T("端をつなぐ先に合わせられませんでした。"));
                    }
                }
                CableBackup.Begin(L.F("端子・プリセットの変更: {0}", label));
                CableBackup.Add(asset);
                if (!CableAssetBaker.BakeUpdate(working, asset, cable)) return Failed(cable, label, L.T("BakeUpdate に失敗しました。"));
                if (handEdited)
                {
                    string note = L.T("手で直した形と固定は消えました。");
                    message = string.IsNullOrEmpty(message) ? note : note + " " + message;
                }
                return CableAutoRouter.Make(cable, CableAutoRouter.ResultKind.Rebuilt,
                    L.F("{0}: 端子・プリセットを替えて、形をなじませ直した 全長 {1:0.00} m{2}", label, asset.settings.cableLength, string.IsNullOrEmpty(message) ? "" : " | " + message), message);
            }
            finally
            {
                Object.DestroyImmediate(working);
            }
        }

        private static CableAutoRouter.Result Failed(GameObject cable, string label, string message)
        {
            return CableAutoRouter.Make(cable, CableAutoRouter.ResultKind.Failed, L.F("{0}: 失敗 → {1}", label, message), message);
        }

        /// <summary>替え方を設定に当てる。読めない値があれば false（settings は途中まで書き換わるので、写しに当てる）</summary>
        internal static bool TryApply(CableChange change, CableSettings s, out string error)
        {
            error = null;
            if (!string.IsNullOrEmpty(change.preset))
            {
                CablePresets.Preset found = CablePresets.Find(change.preset);
                if (found == null)
                {
                    error = L.F("プリセットが見つかりません: {0}", change.preset);
                    return false;
                }
                found.Apply(s);
            }
            if (change.diameter > 0f) s.diameter = change.diameter;
            if (!string.IsNullOrEmpty(change.startConnector))
            {
                CableConnectorType type;
                if (!TryParseEnum(change.startConnector, out type)) { error = L.F("startConnector を読めません: {0}", change.startConnector); return false; }
                s.startConnector = type;
            }
            if (!string.IsNullOrEmpty(change.endConnector))
            {
                CableConnectorType type;
                if (!TryParseEnum(change.endConnector, out type)) { error = L.F("endConnector を読めません: {0}", change.endConnector); return false; }
                s.endConnector = type;
            }
            if (!string.IsNullOrEmpty(change.startCustomConnector))
            {
                CableConnectorDefinition definition = CableConnectorDefinition.Load(change.startCustomConnector);
                if (definition == null) { error = L.F("startCustomConnector が見つかりません: {0}", change.startCustomConnector); return false; }
                s.startConnector = CableConnectorType.Custom;
                s.startCustomConnector = definition;
            }
            if (!string.IsNullOrEmpty(change.endCustomConnector))
            {
                CableConnectorDefinition definition = CableConnectorDefinition.Load(change.endCustomConnector);
                if (definition == null) { error = L.F("endCustomConnector が見つかりません: {0}", change.endCustomConnector); return false; }
                s.endConnector = CableConnectorType.Custom;
                s.endCustomConnector = definition;
            }
            if (!string.IsNullOrEmpty(change.connectorColor))
            {
                CableConnectorColor color;
                if (!TryParseEnum(change.connectorColor, out color)) { error = L.F("connectorColor を読めません: {0}", change.connectorColor); return false; }
                s.connectorColor = color;
            }
            if (!string.IsNullOrEmpty(change.color))
            {
                CableColor color;
                if (!TryParseEnum(change.color, out color)) { error = L.F("color を読めません: {0}", change.color); return false; }
                s.color = color;
            }
            if (change.startPlugReversed.HasValue)
            {
                if (change.startPlugReversed.Value && !CableConnectorBuilder.CanInsertReversed(s.ResolvedConnector(true)))
                {
                    error = L.T("startPlugReversed は、始点が AC アダプターの本体（AcAdapter）のときだけ使えます。");
                    return false;
                }
                s.startPlugReversed = change.startPlugReversed.Value;
            }
            if (change.endPlugReversed.HasValue)
            {
                if (change.endPlugReversed.Value && !CableConnectorBuilder.CanInsertReversed(s.ResolvedConnector(false)))
                {
                    error = L.T("endPlugReversed は、終点が AC アダプターの本体（AcAdapter）のときだけ使えます。");
                    return false;
                }
                s.endPlugReversed = change.endPlugReversed.Value;
            }
            s.Validate();
            return true;
        }

        private static bool TryParseEnum<T>(string text, out T value) where T : struct
        {
            return Enum.TryParse(text.Trim(), true, out value) && Enum.IsDefined(typeof(T), value);
        }

        /// <summary>
        /// スクリプトの記録を、替え方に合わせて書き換える。プリセットを替えたら、前のプリセットへの上書き（端子・太さなど）は消す
        /// （ウィンドウでプリセットを選び直したときと同じ）。色は、プリセットが決めないので残す
        /// </summary>
        internal static void UpdateRecord(CableConnection record, CableChange change)
        {
            if (!string.IsNullOrEmpty(change.preset))
            {
                record.preset = change.preset;
                record.startConnector = null;
                record.endConnector = null;
                record.startCustomConnector = null;
                record.endCustomConnector = null;
                record.diameter = 0f;
                record.tripleCord = false;
                record.tripleJackPitch = 0f;
                record.startPlugReversed = false;
                record.endPlugReversed = false;
            }
            if (change.diameter > 0f) record.diameter = change.diameter;
            if (!string.IsNullOrEmpty(change.startConnector)) { record.startConnector = change.startConnector; record.startCustomConnector = null; }
            if (!string.IsNullOrEmpty(change.endConnector)) { record.endConnector = change.endConnector; record.endCustomConnector = null; }
            if (!string.IsNullOrEmpty(change.startCustomConnector)) record.startCustomConnector = change.startCustomConnector;
            if (!string.IsNullOrEmpty(change.endCustomConnector)) record.endCustomConnector = change.endCustomConnector;
            if (!string.IsNullOrEmpty(change.connectorColor)) record.connectorColor = change.connectorColor;
            if (!string.IsNullOrEmpty(change.color)) record.color = change.color;
            if (change.startPlugReversed.HasValue) record.startPlugReversed = change.startPlugReversed.Value;
            if (change.endPlugReversed.HasValue) record.endPlugReversed = change.endPlugReversed.Value;
        }

        /// <summary>1 本のメッシュだけを作り直す（保存したデータは変えない）</summary>
        internal static CableAutoRouter.Result Remesh(GameObject cable)
        {
            string label = cable != null ? cable.name : "(null)";
            CableData asset;
            if (cable == null || !CableAssetBaker.TryFindAsset(cable, out asset))
            {
                return CableAutoRouter.Make(cable, CableAutoRouter.ResultKind.Skipped, L.F("{0}: スキップ → Bake 済みのケーブルではありません。", label), L.T("Bake 済みのケーブルではありません。"));
            }
            CableBackup.Begin(L.F("メッシュの作り直し: {0}", label));
            return RemeshOne(cable, asset, label);
        }

        private static CableAutoRouter.Result RemeshOne(GameObject cable, CableData asset, string label)
        {
            CableBackup.Add(asset);
            if (!CableAssetBaker.Remesh(asset, cable)) return Failed(cable, label, L.T("形がありません。"));
            return CableAutoRouter.Make(cable, CableAutoRouter.ResultKind.Remeshed, L.F("{0}: メッシュを作り直した（形はそのまま）", label));
        }

        /// <summary>parent（とその子孫）にある保存済みのケーブルの、メッシュだけを作り直す。1 本 1 行で返す</summary>
        internal static CableAutoRouter.Report RemeshUnder(Transform parent)
        {
            var report = new CableAutoRouter.Report();
            if (parent == null)
            {
                report.text = L.T("parent が null です。");
                return report;
            }
            // メッシュを差し替えるので、先に対象を集めておく
            var targets = new List<KeyValuePair<GameObject, CableData>>();
            foreach (MeshFilter filter in parent.GetComponentsInChildren<MeshFilter>(true))
            {
                CableData asset;
                if (CableAssetBaker.TryFindAsset(filter.gameObject, out asset)) targets.Add(new KeyValuePair<GameObject, CableData>(filter.gameObject, asset));
            }
            if (targets.Count == 0)
            {
                report.text = L.F("{0}: 保存したケーブルがありません。", parent.name);
                return report;
            }
            var sb = new StringBuilder();
            CableBackup.Begin(L.F("メッシュの作り直し {0} 本", targets.Count));
            try
            {
                for (int i = 0; i < targets.Count; i++)
                {
                    GameObject cable = targets[i].Key;
                    EditorUtility.DisplayProgressBar(L.T("メッシュを作り直しています"), cable.name, (float)i / targets.Count);
                    CableAutoRouter.Result result = RemeshOne(cable, targets[i].Value, cable.name);
                    report.results.Add(result);
                    sb.AppendLine(result.line);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                report.text = sb.ToString();
            }
            return report;
        }
    }
}
#endif

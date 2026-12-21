#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TokageWorks
{
    /// <summary>保存済みのケーブル 1 本の、いまの中身。読むだけで、何も書き換えない（CableAutoRouter.Describe が返す）</summary>
    public class CableInfo
    {
        public GameObject cable;
        /// <summary>シーンのいちばん上からの階層パス</summary>
        public string path;
        /// <summary>保存先のアセットのパス</summary>
        public string assetPath;
        /// <summary>記録してあるつなぐ先のパス（無ければ空）</summary>
        public string fromPath = "";
        public string toPath = "";
        /// <summary>いま見つかるつなぐ先（記録が無いか、見つからなければ null）</summary>
        public Transform from;
        public Transform to;
        public CableConnectorType startConnector;
        public CableConnectorType endConnector;
        /// <summary>端子を、つなぐ先へ 180 度逆に挿してあるか（AC アダプターの本体だけ）</summary>
        public bool startPlugReversed;
        public bool endPlugReversed;
        /// <summary>ケーブルの色と、端子の帯の色</summary>
        public CableColor color;
        public CableConnectorColor connectorColor;
        /// <summary>今の設定に合うプリセットの英数字の名前（ウィンドウの「プリセット」に出るもの）。合わなければ空（カスタム）</summary>
        public string preset = "";
        /// <summary>全長 (m)</summary>
        public float length;
        /// <summary>太さ (m)</summary>
        public float diameter;
        /// <summary>両端の位置（ワールド座標）</summary>
        public Vector3 startWorld;
        public Vector3 endWorld;
        /// <summary>端と、つなぐ先のずれ (m)。つなぐ先が無いか、見つからなければ -1</summary>
        public float startGap = -1f;
        public float endGap = -1f;
        /// <summary>留めてある点の数（テープ・サドルなど）</summary>
        public int fasteners;
        /// <summary>棒への巻きつけの数</summary>
        public int wraps;
        /// <summary>両端を除いた中間点の位置（ワールド座標）</summary>
        public Vector3[] waypoints = new Vector3[0];
        /// <summary>スクリプト（Connect / ConnectAll）で作ったケーブルか。作り直しは、作ったときの記録から行う</summary>
        public bool scripted;
        /// <summary>1 行の文</summary>
        public string line;

        /// <summary>記録したつなぐ先が、どちらも見つかり、端がそこに合っている（記録の無い端は数えない）</summary>
        public bool EndsMatch => EndMatches(fromPath, startGap) && EndMatches(toPath, endGap);
        private static bool EndMatches(string path, float gap)
        {
            return string.IsNullOrEmpty(path) || (gap >= 0f && gap <= CableAutoRouter.END_TOLERANCE);
        }
        public override string ToString() => line;
    }

    /// <summary>シーンのつなぐ先 1 つ。読むだけ（CableAutoRouter.ListPorts が返す）</summary>
    public class CablePortInfo
    {
        public Transform port;
        /// <summary>シーンのいちばん上からの階層パス（fromPath・toPath にそのまま書ける）</summary>
        public string path;
        /// <summary>名前の [ ] の中（合う端子の印。無ければ空）</summary>
        public string tag = "";
        /// <summary>合う端子（印が無ければ空。何をつないでもよい）</summary>
        public CableConnectorType[] connectors = new CableConnectorType[0];
        /// <summary>位置と、外へ向く向き（ワールド座標）</summary>
        public Vector3 position;
        public Vector3 outward;
        /// <summary>ここにつないである保存済みのケーブル</summary>
        public List<GameObject> cables = new List<GameObject>();
        /// <summary>1 行の文</summary>
        public string line;

        public bool InUse => cables.Count > 0;
        public override string ToString() => line;
    }

    /// <summary>シーンのケーブルとつなぐ先を調べて返す。読むだけで、何も書き換えない</summary>
    internal static class CableSceneReport
    {
        internal static CableInfo Describe(GameObject cable)
        {
            CableData asset;
            if (cable == null || !CableAssetBaker.TryFindAsset(cable, out asset)) return null;
            var info = new CableInfo
            {
                cable = cable,
                path = CableAutoRouter.GetPath(cable.transform),
                assetPath = AssetDatabase.GetAssetPath(asset),
                fromPath = asset.fromPath ?? "",
                toPath = asset.toPath ?? "",
                startConnector = asset.settings.startConnector,
                endConnector = asset.settings.endConnector,
                startPlugReversed = asset.settings.PlugReversed(true),
                endPlugReversed = asset.settings.PlugReversed(false),
                color = asset.settings.color,
                connectorColor = asset.settings.connectorColor,
                length = asset.settings.cableLength,
                diameter = asset.settings.diameter,
                scripted = asset.autoRouted,
            };
            var middle = new List<Vector3>();
            int count = asset.controlPoints != null ? asset.controlPoints.Count : 0;
            for (int i = 0; i < count; i++)
            {
                CableControlPoint cp = asset.controlPoints[i];
                if (cp.fastener != CableFastenerType.None) info.fasteners++;
                if (cp.wrap) info.wraps++;
                if (i > 0 && i < count - 1) middle.Add(cable.transform.TransformPoint(cp.position));
            }
            info.waypoints = middle.ToArray();
            int type = CablePresets.FindMatchingType(asset.settings);
            if (type >= 0) info.preset = CablePresets.TYPES[type].id ?? "";
            Vector3? start = CableAutoRouter.EndWorld(asset, cable, true);
            Vector3? end = CableAutoRouter.EndWorld(asset, cable, false);
            if (start.HasValue) info.startWorld = start.Value;
            if (end.HasValue) info.endWorld = end.Value;
            if (!string.IsNullOrEmpty(asset.fromPath))
            {
                info.from = CableAutoRouter.FindTerminal(cable.transform, asset.fromPath, start);
                if (info.from != null && start.HasValue) info.startGap = Vector3.Distance(info.from.position, start.Value);
            }
            if (!string.IsNullOrEmpty(asset.toPath))
            {
                info.to = CableAutoRouter.FindTerminal(cable.transform, asset.toPath, end);
                if (info.to != null && end.HasValue) info.endGap = Vector3.Distance(info.to.position, end.Value);
            }
            info.line = L.F("{0}: 全長 {1:0.00} m、端子 {2} → {3}、中間点 {4}、留め具 {5}、巻きつけ {6}、端のずれ {7} / {8}",
                cable.name, info.length, info.startConnector, info.endConnector, info.waypoints.Length, info.fasteners, info.wraps,
                GapText(info.fromPath, info.startGap), GapText(info.toPath, info.endGap));
            if (info.startPlugReversed || info.endPlugReversed)
            {
                string reversed = info.startPlugReversed && info.endPlugReversed ? L.T("両端を逆向きに挿している")
                    : info.startPlugReversed ? L.T("始点を逆向きに挿している") : L.T("終点を逆向きに挿している");
                info.line = L.F("{0}、{1}", info.line, reversed);
            }
            return info;
        }

        private static string GapText(string path, float gap)
        {
            if (string.IsNullOrEmpty(path)) return L.T("つなぐ先なし");
            if (gap < 0f) return L.T("つなぐ先が見つからない");
            return L.F("{0:0.#} mm", gap * 1000f);
        }

        internal static List<CableInfo> DescribeUnder(Transform parent)
        {
            var found = new List<CableInfo>();
            var filters = new List<MeshFilter>();
            if (parent != null) filters.AddRange(parent.GetComponentsInChildren<MeshFilter>(true));
            else filters.AddRange(Object.FindObjectsOfType<MeshFilter>(true));
            foreach (MeshFilter filter in filters)
            {
                CableInfo info = Describe(filter.gameObject);
                if (info != null) found.Add(info);
            }
            found.Sort((a, b) => string.CompareOrdinal(a.path, b.path));
            return found;
        }

        internal static List<CablePortInfo> ListPorts(Transform root)
        {
            var found = new List<CablePortInfo>();
            List<CableInfo> cables = DescribeUnder(null);
            var types = new List<CableConnectorType>();
            foreach (Transform port in CablePort.FindInScene())
            {
                if (root != null && !port.IsChildOf(root)) continue;
                var info = new CablePortInfo
                {
                    port = port,
                    path = CableAutoRouter.GetPath(port),
                    tag = CablePort.TagText(port.name),
                    position = port.position,
                    outward = port.forward,
                };
                types.Clear();
                string label;
                if (CablePort.TryExpected(port, types, out label)) info.connectors = types.ToArray();
                foreach (CableInfo cable in cables)
                {
                    if (cable.from == port || cable.to == port) info.cables.Add(cable.cable);
                }
                info.line = L.F("{0}（合う端子: {1}、つないであるケーブル: {2}）", info.path,
                    info.connectors.Length > 0 ? label : L.T("決まっていない"), CablePort.DescribeUsers(info.cables));
                found.Add(info);
            }
            return found;
        }
    }
}
#endif

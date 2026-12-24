#if UNITY_EDITOR
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace TokageWorks
{
    /// <summary>
    /// 今あるケーブルを直す窓口：端子・プリセットの替え直し（ChangeReport）、メッシュだけの作り直し（RemeshReport）、
    /// つなぐ先を回しただけのときの合わせ直し、スクリプトの記録とアセットのパスの食い違い。
    /// </summary>
    public class CableExistingCableTests
    {
        [Test]
        public void DescribeAligned_TellsWhichCable_AndWhetherTheShapeIsKept()
        {
            var cable = new GameObject("Cable_Power");
            try
            {
                var report = new CableAutoRouter.Report();
                Assert.IsNull(CableSceneInventory.DescribeAligned(report), "何も変えていなければ、何も出さない");
                report.results.Add(new CableAutoRouter.Result { cable = cable, kind = CableAutoRouter.ResultKind.Unchanged });
                Assert.IsNull(CableSceneInventory.DescribeAligned(report), "変更なしだけなら、何も出さない");

                report.results.Add(new CableAutoRouter.Result { cable = cable, kind = CableAutoRouter.ResultKind.Nudged });
                Assert.AreEqual("「Cable_Power」の端をつなぐ先に合わせて、上書き保存しました。途中の形はそのままです。", CableSceneInventory.DescribeAligned(report));

                report.results.Add(new CableAutoRouter.Result { cable = cable, kind = CableAutoRouter.ResultKind.Rebuilt });
                Assert.AreEqual("2 本の端をつなぐ先に合わせて、上書き保存しました。1 本は、途中の形も作り直しました。", CableSceneInventory.DescribeAligned(report));

                report.results.RemoveAt(1);
                Assert.AreEqual("「Cable_Power」の端をつなぐ先に合わせて、上書き保存しました。途中の形は作り直しました。", CableSceneInventory.DescribeAligned(report));
            }
            finally
            {
                Object.DestroyImmediate(cable);
            }
        }

        private const string TEMP_FOLDER = "Assets/__CableExistingTestTemp";
        private const string BACKUP_FOLDER = "Temp/__CableExistingBackupTest";

        private GameObject root;

        [SetUp]
        public void SetUp()
        {
            CableBackup.RootFolder = BACKUP_FOLDER;
            root = new GameObject("__CableExistingRoot");
        }

        [TearDown]
        public void TearDown()
        {
            if (root != null) Object.DestroyImmediate(root);
            AssetDatabase.DeleteAsset(TEMP_FOLDER);
            if (System.IO.Directory.Exists(BACKUP_FOLDER)) System.IO.Directory.Delete(BACKUP_FOLDER, true);
            CableBackup.RootFolder = null;
        }

        private Transform AddPort(string name, Vector3 position, Vector3 outward)
        {
            Transform port = new GameObject(name).transform;
            port.SetParent(root.transform, false);
            port.position = position;
            port.rotation = Quaternion.LookRotation(outward, Vector3.up);
            return port;
        }

        /// <summary>ウィンドウで作って保存したのと同じケーブル（中間点を 1 つ置き、両端をつなぐ先につなぐ）</summary>
        private GameObject BakeWindowCable(string preset, out Transform from, out Transform to, out Vector3 waypoint)
        {
            from = AddPort("PortA", new Vector3(70f, 0.3f, 70f), Vector3.right);
            to = AddPort("PortB", new Vector3(71.4f, 0.3f, 70f), Vector3.left);
            waypoint = new Vector3(70.7f, 0.05f, 70.4f);
            CableData data = ScriptableObject.CreateInstance<CableData>();
            try
            {
                CablePresets.Find(preset).Apply(data.settings);
                data.settings.seed = 7;
                data.settings.maxSteps = 30;
                data.settings.environmentCollision = false;
                data.settings.useFloorPlane = true;
                data.settings.floorHeight = 0f;
                data.EnsureEndpoints(from.position, to.position);
                data.controlPoints.Insert(1, new CableControlPoint { position = waypoint, pinned = true });
                data.controlPoints[0].useDirection = true;
                data.controlPoints[data.controlPoints.Count - 1].useDirection = true;
                data.autoLength = true;
                data.fromPath = CableAutoRouter.GetPath(from);
                data.toPath = CableAutoRouter.GetPath(to);
                CableAutoRouter.ApplyTerminal(data, true, from);
                CableAutoRouter.ApplyTerminal(data, false, to);
                data.ApplyAutoLength();
                string message;
                Assert.IsTrue(CablePipeline.Generate(data, out message), message);
                CableData asset;
                GameObject go = CableAssetBaker.BakeNew(data, TEMP_FOLDER, "TestExisting", out asset);
                Assert.IsNotNull(go);
                go.transform.SetParent(root.transform, true);
                return go;
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }

        private GameObject ConnectScriptCable(string preset, out Transform from, out Transform to)
        {
            from = AddPort("Port_From", new Vector3(80f, 0.3f, 80f), Vector3.right);
            to = AddPort("Port_To", new Vector3(81.2f, 0.3f, 80.3f), Vector3.left);
            var c = new CableConnection
            {
                name = "TestExistingScript",
                fromPath = CableAutoRouter.GetPath(from),
                toPath = CableAutoRouter.GetPath(to),
                preset = preset,
                color = "Blue",
            };
            string message;
            GameObject go = CableAutoRouter.Connect(c, TEMP_FOLDER, root.transform, out message);
            Assert.IsNotNull(go, message);
            return go;
        }

        private static CableData Asset(GameObject go)
        {
            CableData asset;
            Assert.IsTrue(CableAssetBaker.TryFindAsset(go, out asset));
            return asset;
        }

        private static Vector3[] WorldPositions(GameObject go)
        {
            CableData asset = Asset(go);
            var world = new Vector3[asset.positions.Length];
            for (int i = 0; i < world.Length; i++) world[i] = go.transform.TransformPoint(asset.positions[i]);
            return world;
        }

        private static Vector3 MiddleWaypoint(GameObject go)
        {
            CableInfo info = CableAutoRouter.Describe(go);
            Assert.AreEqual(1, info.waypoints.Length);
            return info.waypoints[0];
        }

        // ---------- 端子・プリセットを替える ----------

        [Test]
        public void Change_WindowCable_SwapsTheConnectors_AndKeepsTheWaypoint()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject go = BakeWindowCable("power-2p-iec", out from, out to, out waypoint);
            Assert.AreEqual("power-2p-iec", CableAutoRouter.Describe(go).preset);

            CableAutoRouter.Result result = CableAutoRouter.ChangeReport(go, new CableChange { preset = "ac-adapter-wall", endConnector = "UsbC" });
            Assert.AreEqual(CableAutoRouter.ResultKind.Rebuilt, result.kind, result.line);
            Assert.IsTrue(result.Changed);
            CableData asset = Asset(go);
            Assert.AreEqual(CableConnectorType.AcAdapter, asset.settings.startConnector);
            Assert.AreEqual(CableConnectorType.UsbC, asset.settings.endConnector, "プリセットのあとに、個別の項目で上書きする");
            Assert.AreEqual(0.0035f, asset.settings.diameter, 1e-6f, "太さはプリセットの値");
            Assert.IsFalse(asset.autoRouted, "ウィンドウで作ったケーブルのまま");
            Assert.That(Vector3.Distance(waypoint, MiddleWaypoint(go)), Is.LessThan(1e-4f), "中間点は残る");

            CableInfo info = CableAutoRouter.Describe(go);
            Assert.IsTrue(info.EndsMatch, info.line);
            Assert.AreEqual("", info.preset, "終点を替えたので、プリセットのままではない");
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Unchanged, CableAutoRouter.Plan(go).kind, CableAutoRouter.Plan(go).Describe());

            // 控えから戻せる
            Assert.IsTrue(CableBackup.HasBackup);
            CableBackup.RestoreLast();
            Assert.AreEqual(CableConnectorType.AcPlug2P, Asset(go).settings.startConnector);
        }

        [Test]
        public void Change_ScriptCable_UpdatesTheRecord_AndARebuildKeepsTheNewConnectors()
        {
            Transform from, to;
            GameObject go = ConnectScriptCable("usb-a-b", out from, out to);
            Assert.IsTrue(CableAutoRouter.Describe(go).scripted);

            CableAutoRouter.Result result = CableAutoRouter.ChangeReport(go, new CableChange { preset = "usb-c" });
            Assert.AreEqual(CableAutoRouter.ResultKind.Rebuilt, result.kind, result.line);
            CableData asset = Asset(go);
            CableConnection record = JsonUtility.FromJson<CableConnection>(asset.routeJson);
            Assert.AreEqual("usb-c", record.preset);
            Assert.IsTrue(string.IsNullOrEmpty(record.startConnector));
            Assert.AreEqual("Blue", record.color, "色はプリセットが決めないので残す");
            CableInfo info = CableAutoRouter.Describe(go);
            Assert.AreEqual("usb-c", info.preset);
            Assert.AreEqual(CableColor.Blue, info.color);
            Assert.IsTrue(info.EndsMatch, info.line);

            // 機材を動かして作り直しても、替えた端子のまま
            to.position += new Vector3(0.2f, 0f, 0.2f);
            CableAutoRouter.Result rebuilt = CableAutoRouter.RegenerateReport(go, true);
            Assert.AreEqual(CableAutoRouter.ResultKind.Rebuilt, rebuilt.kind, rebuilt.line);
            asset = Asset(go);
            Assert.AreEqual(CableConnectorType.UsbC, asset.settings.startConnector);
            Assert.AreEqual(CableConnectorType.UsbC, asset.settings.endConnector);
            Assert.AreEqual("usb-c", CableAutoRouter.Describe(go).preset);
        }

        [Test]
        public void Change_ColorOnly_KeepsTheShape()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject go = BakeWindowCable("usb-a-b", out from, out to, out waypoint);
            Vector3[] before = WorldPositions(go);
            Material materialBefore = go.GetComponent<MeshRenderer>().sharedMaterial;
            CableAutoRouter.Result result = CableAutoRouter.ChangeReport(go, new CableChange { color = "red", connectorColor = "Yellow" });
            Assert.AreEqual(CableAutoRouter.ResultKind.Remeshed, result.kind, result.line);
            Assert.IsTrue(result.Changed);
            CableInfo info = CableAutoRouter.Describe(go);
            Assert.AreEqual(CableColor.Red, info.color);
            Assert.AreEqual(CableConnectorColor.Yellow, info.connectorColor);
            CollectionAssert.AreEqual(before, WorldPositions(go), "形の点は 1 つも動かない");
            Assert.AreNotSame(materialBefore, go.GetComponent<MeshRenderer>().sharedMaterial, "ケーブルのマテリアルが新しい色のものになる");
        }

        [Test]
        public void Change_UnreadableValuesOrNothingToChange_ChangesNothing()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject go = BakeWindowCable("usb-a-b", out from, out to, out waypoint);
            string path = AssetDatabase.GetAssetPath(Asset(go));
            byte[] before = System.IO.File.ReadAllBytes(path);

            var cases = new[]
            {
                new CableChange { preset = "no-such-preset" },
                new CableChange { startConnector = "NoSuchConnector" },
                new CableChange { color = "Purple" },
                new CableChange { startPlugReversed = true },
                new CableChange { endCustomConnector = "Assets/no/such/connector.asset" },
            };
            foreach (CableChange change in cases)
            {
                CableAutoRouter.Result result = CableAutoRouter.ChangeReport(go, change);
                Assert.AreEqual(CableAutoRouter.ResultKind.Failed, result.kind, result.line);
                Assert.IsFalse(string.IsNullOrEmpty(result.message));
            }
            Assert.AreEqual(CableAutoRouter.ResultKind.Unchanged, CableAutoRouter.ChangeReport(go, new CableChange()).kind);
            Assert.AreEqual(CableAutoRouter.ResultKind.Unchanged, CableAutoRouter.ChangeReport(go, new CableChange { preset = "usb-a-b" }).kind, "同じプリセットなら変わらない");
            Assert.AreEqual(CableAutoRouter.ResultKind.Failed, CableAutoRouter.ChangeReport(root, new CableChange { color = "Red" }).kind, "保存済みのケーブルでない");
            CollectionAssert.AreEqual(before, System.IO.File.ReadAllBytes(path), "アセットは変わらない");
        }

        [Test]
        public void Change_PortNotFound_ChangesNothing()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject go = BakeWindowCable("usb-a-b", out from, out to, out waypoint);
            string path = AssetDatabase.GetAssetPath(Asset(go));
            byte[] before = System.IO.File.ReadAllBytes(path);
            Object.DestroyImmediate(to.gameObject);
            CableAutoRouter.Result result = CableAutoRouter.ChangeReport(go, new CableChange { preset = "usb-c" });
            Assert.AreEqual(CableAutoRouter.ResultKind.Failed, result.kind, result.line);
            CollectionAssert.AreEqual(before, System.IO.File.ReadAllBytes(path));
        }

        // ---------- メッシュだけ作り直す ----------

        [Test]
        public void Remesh_KeepsTheSavedData()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject go = BakeWindowCable("usb-a-b", out from, out to, out waypoint);
            CableData asset = Asset(go);
            string before = EditorJsonUtility.ToJson(asset);
            int vertices = asset.bakedMesh.vertexCount;
            asset.bakedMesh.Clear();

            CableAutoRouter.Result result = CableAutoRouter.RemeshReport(go);
            Assert.AreEqual(CableAutoRouter.ResultKind.Remeshed, result.kind, result.line);
            asset = Asset(go);
            Assert.AreEqual(before, EditorJsonUtility.ToJson(asset), "点・形・設定は変えない");
            Assert.AreEqual(vertices, asset.bakedMesh.vertexCount, "同じメッシュができる");
            Assert.IsTrue(CableBackup.HasBackup);

            CableAutoRouter.Report report = CableAutoRouter.RemeshUnderReport(root.transform);
            Assert.AreEqual(1, report.Count(CableAutoRouter.ResultKind.Remeshed), report.text);
            Assert.IsTrue(report.Ok);
            Assert.AreEqual(CableAutoRouter.ResultKind.Skipped, CableAutoRouter.RemeshReport(root).kind);
            Assert.AreEqual(0, CableAutoRouter.RemeshUnderReport(null).results.Count);
        }

        // ---------- つなぐ先を回しただけ ----------

        [Test]
        public void PortTurnedAroundItsAxis_IsNotUnchanged_AndTheConnectorTurnsWithoutMovingTheShape()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject go = BakeWindowCable("usb-a-b", out from, out to, out waypoint);
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Unchanged, CableAutoRouter.Plan(go).kind);
            float rollBefore = Asset(go).settings.endConnectorRoll;
            Vector3[] before = WorldPositions(go);

            // 位置も +Z（ケーブルの出る向き）も変えずに、+Z の軸で 180 度回す
            to.rotation = to.rotation * Quaternion.AngleAxis(180f, Vector3.forward);
            CableAutoRouter.RegeneratePlan plan = CableAutoRouter.Plan(go);
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Nudge, plan.kind, plan.Describe());
            Assert.AreEqual(180f, plan.end.roll, 0.5f);
            Assert.IsFalse(plan.end.Matches);
            Assert.IsTrue(plan.NeedsConfirm, "端子が回るので、先に確かめる");
            StringAssert.Contains(L.F("{0}の端子が {1:0} 度回ります", L.F("{0}（{1}）", L.T("終点"), to.name), 180f), plan.Describe());
            Assert.AreEqual(CableAutoRouter.ResultKind.Held, CableAutoRouter.RegenerateReport(go, false).kind);
            CableSceneInventory.Row row = CableSceneInventory.Scan().Find(r => r.cable == go);
            Assert.AreEqual(L.F("端子の回転が {0:0} 度ずれている", 180f), row.note, "最初の画面の一覧にも出る");
            Assert.IsTrue(row.canAlign);
            Assert.AreEqual(1, CableAutoRouter.RegenerateUnderReport(root.transform, null).cancelled ? 1 : 0, "確認が取れなければ何も変えない");

            CableAutoRouter.Result result = CableAutoRouter.RegenerateReport(go, true);
            Assert.AreEqual(CableAutoRouter.ResultKind.Nudged, result.kind, result.line);
            Assert.AreEqual(180f, Mathf.Abs(Mathf.DeltaAngle(rollBefore, Asset(go).settings.endConnectorRoll)), 0.5f);
            Vector3[] after = WorldPositions(go);
            for (int i = 0; i < before.Length; i++) Assert.That(Vector3.Distance(before[i], after[i]), Is.LessThan(1e-4f), "形の点は動かない: " + i);
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Unchanged, CableAutoRouter.Plan(go).kind);
        }

        [Test]
        public void AdapterPortTurned_RebuildsTheShape_RoundLPlugPortTurned_IsUnchanged()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject adapter = BakeWindowCable("ac-adapter-wall", out from, out to, out waypoint);
            from.rotation = from.rotation * Quaternion.AngleAxis(180f, Vector3.forward);
            CableAutoRouter.RegeneratePlan plan = CableAutoRouter.Plan(adapter);
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Rebuild, plan.kind, "コードの出る所が動くので、形を作り直す: " + plan.Describe());
            StringAssert.Contains(L.T("コードの出る向きが変わるので、形を作り直します"), plan.Describe(), "形が残らない理由を、確認の文に書く");
            Assert.AreEqual(0f, plan.end.roll, 0.5f, "終点は回していない");

            Object.DestroyImmediate(root);
            root = new GameObject("__CableExistingRoot");
            GameObject round = BakeWindowCable("dc-adapter-angled", out from, out to, out waypoint);
            to.rotation = to.rotation * Quaternion.AngleAxis(90f, Vector3.forward);
            plan = CableAutoRouter.Plan(round);
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Unchanged, plan.kind, "丸い L字のプラグは、回す向きを使う人が決める: " + plan.Describe());
        }

        [Test]
        public void ListRowTooltip_ShowsThePresetAndConnectors()
        {
            Transform from, to;
            Vector3 waypoint;
            GameObject go = BakeWindowCable("mini-plug", out from, out to, out waypoint);
            string tip = CableSceneInventory.Scan().Find(r => r.cable == go).tooltip;
            string plug = CableConnectorBuilder.ShortName(CableConnectorType.MiniPhone, null);
            StringAssert.StartsWith(L.F("プリセット：{0}", L.T(CablePresets.Find("mini-plug").name)) + "\n", tip);
            StringAssert.Contains(L.F("端子：{0} → {1}", plug, plug), tip);

            // プリセットの値から外れたケーブルも、端子で見分けられる
            CableData asset = Asset(go);
            asset.settings.endConnector = CableConnectorType.UsbC;
            tip = CableSceneInventory.Scan().Find(r => r.cable == go).tooltip;
            StringAssert.StartsWith(L.F("プリセット：{0}", L.T("カスタム")) + "\n", tip);
            StringAssert.Contains(L.F("端子：{0} → {1}", plug, CableConnectorBuilder.ShortName(CableConnectorType.UsbC, null)), tip);
        }

        // ---------- スクリプトの記録とアセットのパスの食い違い ----------

        [Test]
        public void ScriptRecordWithAnOldPortName_StillFindsThePort_AndRebuildOrRenameAlignsTheRecords()
        {
            Transform from, to;
            GameObject go = ConnectScriptCable("usb-a-b", out from, out to);
            CableData asset = Asset(go);
            // つなぐ先の名前が変わり、アセットのパスだけが新しい名前になったケーブル（記録は古い名前のまま）
            from.name = "Port_From_Renamed";
            asset.fromPath = CableAutoRouter.GetPath(from);
            EditorUtility.SetDirty(asset);
            StringAssert.Contains("Port_From\"", asset.routeJson);

            CableAutoRouter.RegeneratePlan plan = CableAutoRouter.Plan(go);
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Unchanged, plan.kind, plan.Describe());
            Assert.AreSame(from, plan.from);

            // 機材を動かして作り直すと、2 つの記録がそろう
            from.position += new Vector3(0f, 0f, 0.2f);
            CableAutoRouter.Result result = CableAutoRouter.RegenerateReport(go, true);
            Assert.AreEqual(CableAutoRouter.ResultKind.Rebuilt, result.kind, result.line);
            asset = Asset(go);
            Assert.AreEqual(asset.fromPath, JsonUtility.FromJson<CableConnection>(asset.routeJson).fromPath);

            // もう一度食い違わせてから、つなぐ先の名前を変えると、記録もそろう
            CableConnection record = JsonUtility.FromJson<CableConnection>(asset.routeJson);
            record.fromPath = "Somewhere/Old_Name";
            asset.routeJson = JsonUtility.ToJson(record);
            Assert.AreEqual(1, CablePort.Rename(from, "Port_From_Again"));
            asset = Asset(go);
            Assert.AreEqual(CableAutoRouter.GetPath(from), asset.fromPath);
            Assert.AreEqual(asset.fromPath, JsonUtility.FromJson<CableConnection>(asset.routeJson).fromPath);
            Assert.AreEqual(CableAutoRouter.RegenerateKind.Unchanged, CableAutoRouter.Plan(go).kind);
        }
    }
}
#endif

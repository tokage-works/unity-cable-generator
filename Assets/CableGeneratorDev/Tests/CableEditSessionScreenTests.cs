#if UNITY_EDITOR
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace TokageWorks
{
    /// <summary>
    /// 画面が聞くこと（押せるか・出す文）と、欄からの書き換え（CableEditSession.Screen.cs）を、ウィンドウを開かずに直接呼ぶテスト。
    /// </summary>
    public class CableEditSessionScreenTests
    {
        private const string TEMP_FOLDER = "Assets/__CableSessionScreenTestTemp";
        private const string BACKUP_FOLDER = "Temp/__CableSessionScreenBackupTest";
        private const string NO_RECORD = "(記録なし)";

        private static readonly Vector3 START = new Vector3(70f, 0.3f, 70f);
        private static readonly Vector3 END = new Vector3(71.5f, 0.3f, 70f);

        private CableEditSession session;
        private GameObject root;
        private GameObject marker;
        private Transform portB;

        [SetUp]
        public void SetUp()
        {
            CableBackup.RootFolder = BACKUP_FOLDER;
            root = new GameObject("__CableSessionScreenTestRoot");
            portB = new GameObject("PortB [HDMI]").transform;
            portB.SetParent(root.transform);
            portB.position = END;
            marker = new GameObject("__CableSessionScreenTestMarker");

            session = ScriptableObject.CreateInstance<CableEditSession>();
            session.hideFlags = HideFlags.DontSave;
            session.EnsureWorking();
            // Scene ビューは無いので、何もしない既定のままつなぐ
            session.Attach(session.scene);
            session.bakeFolder = TEMP_FOLDER;
            session.confirm = (title, text, ok, cancel) => true;
        }

        [TearDown]
        public void TearDown()
        {
            if (session != null)
            {
                session.ExitToIdle();
                session.Detach();
                if (session.working != null) Object.DestroyImmediate(session.working);
                Object.DestroyImmediate(session);
            }
            if (root != null) Object.DestroyImmediate(root);
            if (marker != null) Object.DestroyImmediate(marker);
            if (AssetDatabase.IsValidFolder(TEMP_FOLDER)) AssetDatabase.DeleteAsset(TEMP_FOLDER);
            if (System.IO.Directory.Exists(BACKUP_FOLDER)) System.IO.Directory.Delete(BACKUP_FOLDER, true);
            CableBackup.RootFolder = null;
        }

        private void PlaceEnds()
        {
            session.StartNew();
            session.working.controlPoints.Add(new CableControlPoint { position = START, pinned = true });
            session.working.controlPoints.Add(new CableControlPoint { position = END, pinned = true });
            session.OnControlPointsChanged();
            Assert.IsTrue(session.working.HasShape, "場面の前提：形ができている");
        }

        private void PlaceMiddle()
        {
            session.StartNew();
            session.working.controlPoints.Add(new CableControlPoint { position = START, pinned = true });
            session.working.controlPoints.Add(new CableControlPoint { position = (START + END) * 0.5f + Vector3.forward * 0.2f, pinned = true });
            session.working.controlPoints.Add(new CableControlPoint { position = END, pinned = true });
            session.OnControlPointsChanged();
            Assert.IsTrue(session.working.HasShape, "場面の前提：形ができている");
        }

        /// <summary>act の記録が 1 回の Undo で戻ることを確かめるために、直前の記録を区切って、act の記録の名前を返す</summary>
        private string RecordedName(System.Action act)
        {
            Undo.RecordObject(marker, NO_RECORD);
            marker.name += "_";
            Undo.FlushUndoRecordObjects();
            Undo.IncrementCurrentGroup();
            act();
            Undo.FlushUndoRecordObjects();
            return Undo.GetCurrentGroupName();
        }

        [Test]
        public void LengthSummary_IsADash_UntilBothEndsAreThere()
        {
            session.StartNew();
            Assert.AreEqual("—", session.LengthSummary(0.2f), "点が無いとき");
            session.working.controlPoints.Add(new CableControlPoint { position = START, pinned = true });
            Assert.AreEqual("—", session.LengthSummary(0.2f), "点が 1 つのとき");
            PlaceEnds();
            StringAssert.IsMatch(@"^\d+[.,]\d\d m", session.LengthSummary(session.working.lengthSlack), "2 点なら、全長が「0.00 m」の形で入る");
        }

        [Test]
        public void EndNeedsOpen_IsTrue_ForAPathLeftOver_OrACustomConnector()
        {
            PlaceEnds();
            Assert.IsFalse(session.EndNeedsOpen(true), "何も無ければ、たたんでよい");
            Assert.IsFalse(session.EndNeedsOpen(false));

            session.working.fromPath = "Missing/Port";
            Assert.IsTrue(session.EndNeedsOpen(true), "つないでいない端に、記録したパスが残っている");
            Assert.IsFalse(session.EndNeedsOpen(false), "反対の端は関係ない");
            session.working.fromPath = null;

            session.working.settings.endConnector = CableConnectorType.Custom;
            Assert.IsTrue(session.EndNeedsOpen(false), "登録した端子は開いておく");
            Assert.IsFalse(session.EndNeedsOpen(true));
        }

        [Test]
        public void PortMismatch_Tells_WhenTheConnectorDiffersFromThePort()
        {
            PlaceEnds();
            session.endTerminal = portB;
            session.working.settings.endConnector = CableConnectorType.Rca;
            string text;
            CableConnectorType expected;
            bool swap;
            Assert.IsTrue(session.PortMismatch(false, out text, out expected, out swap), "[HDMI] の差し込み口に RCA は合わない");
            Assert.AreEqual(CableConnectorType.Hdmi, expected);
            Assert.IsFalse(swap, "端子の付いている端なので、入れ替えではなく端子を変える");
            StringAssert.Contains(CableConnectorBuilder.DisplayName(CableConnectorType.Hdmi), text, "文に、合う端子の名前が入る");

            session.working.settings.endConnector = CableConnectorType.Hdmi;
            Assert.IsFalse(session.PortMismatch(false, out text, out expected, out swap), "合っていれば知らせない");
        }

        [Test]
        public void NextStepHint_PointsAtTheSimulation_BeforeTheShapeSettles()
        {
            session.StartNew();
            Assert.IsTrue(string.IsNullOrEmpty(session.NextStepHint()), "形が無いうちは、何も書かない");
            PlaceEnds();
            StringAssert.Contains("重力でなじませる", session.NextStepHint());
        }

        [Test]
        public void BakeNameNote_IsNull_UnlessTheNameIsTaken()
        {
            AssetDatabase.CreateFolder("Assets", "__CableSessionScreenTestTemp");
            session.bakeName = "ScreenFresh";
            Assert.IsNull(session.BakeNameNote(), "同じ名前のアセットが無ければ、出さない");

            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<CableData>(), TEMP_FOLDER + "/ScreenTaken.asset");
            session.bakeName = "ScreenTaken";
            string note = session.BakeNameNote();
            Assert.IsNotNull(note, "同じ名前があれば、付く名前を知らせる");
            StringAssert.Contains("ScreenTaken 1", note, "名前の空白は、折り返さない空白にする");
        }

        [Test]
        public void CanSave_AndCanSimulate_FollowTheShape()
        {
            session.StartNew();
            Assert.IsFalse(session.CanSave, "点が無いとき");
            Assert.IsFalse(session.CanSimulate);
            Assert.IsFalse(session.CanGrab);
            PlaceEnds();
            Assert.IsTrue(session.CanSave, "形ができたら");
            Assert.IsTrue(session.CanSimulate);
            Assert.IsTrue(session.CanGrab);
            Assert.IsTrue(session.CanRebuild);
        }

        [Test]
        public void SetConnector_IsOneUndo()
        {
            PlaceEnds();
            CableConnectorType before = session.working.settings.endConnector;
            string name = RecordedName(() => session.SetConnector(false, CableConnectorType.Hdmi));
            Assert.AreEqual("Set Cable Connector", name);
            Assert.AreEqual(CableConnectorType.Hdmi, session.working.settings.endConnector);
            Assert.AreEqual(0, session.typeIndex, "端子を変えたら、プリセットはカスタムになる");
            Undo.PerformUndo();
            Assert.AreEqual(before, session.working.settings.endConnector, "1 回の Undo で、端子が戻る");
        }

        [Test]
        public void TypeNote_SaysWhichPresetWasLeft()
        {
            session.typeIndex = 1;
            PlaceEnds();
            Assert.IsNull(session.TypeNote(), "プリセットのままなら、何も出さない");
            session.SetConnector(false, CableConnectorType.Hdmi);
            string note = session.TypeNote();
            Assert.IsNotNull(note, "値を変えて「カスタム」になったら、理由を出す");
            StringAssert.Contains(CablePresets.TYPES[0].name, note, "どのプリセットから外れたかが分かる");
            StringAssert.Contains("カスタム", note);

            session.ApplyType(1);
            Assert.IsNull(session.TypeNote(), "プリセットを選び直したら消える");
        }

        [Test]
        public void TypeNote_IsNotShown_WhenCustomWasChosenOrCarriedOver()
        {
            session.typeIndex = 1;
            PlaceEnds();
            Assert.IsNull(session.TypeNote());
            session.ApplyType(0);
            Assert.IsNull(session.TypeNote(), "自分で「カスタム」を選んだときは出さない");

            session.ApplyType(1);
            Assert.IsNull(session.TypeNote());
            session.SetConnector(false, CableConnectorType.Hdmi);
            Assert.IsNotNull(session.TypeNote());
            // 次の新しいケーブルは「カスタム」のまま始まる。前のケーブルの理由は持ち越さない
            session.StartNew();
            Assert.AreEqual(0, session.typeIndex, "場面の前提：カスタムのまま始まる");
            Assert.IsNull(session.TypeNote(), "新しいケーブルには出さない");
        }

        [Test]
        public void StandEndOnSurface_SaysSo_WhenAlreadyStanding()
        {
            PlaceEnds();
            CableControlPoint end = session.working.controlPoints[1];
            end.surfaceNormal = Vector3.up;
            end.surfacePoint = END;
            session.ShowMessage(null, MessageType.None);
            session.StandEndOnSurface(false);
            Assert.IsTrue(end.useDirection, "1 回目は立つ");
            Assert.IsTrue(string.IsNullOrEmpty(session.message) || !session.message.Contains("もう面に垂直"), "変わったときは、この知らせを出さない: " + session.message);

            session.ShowMessage(null, MessageType.None);
            Vector3 position = end.position;
            session.StandEndOnSurface(false);
            Assert.AreEqual(position, end.position, "2 回目は何も変わらない");
            Assert.AreEqual("終点は、もう面に垂直です。", session.message, "変わらなかったときは、そう知らせる");
        }

        [Test]
        public void RemovePoints_IsOneUndo()
        {
            PlaceMiddle();
            Assert.AreEqual(3, session.working.controlPoints.Count);
            string name = RecordedName(() => session.RemovePoints(1, 1));
            Assert.AreEqual("Remove Cable Point", name);
            Assert.AreEqual(2, session.working.controlPoints.Count);
            Undo.PerformUndo();
            Assert.AreEqual(3, session.working.controlPoints.Count, "1 回の Undo で、点が戻る");
        }

        [Test]
        public void TogglePin_IsOneUndo()
        {
            PlaceEnds();
            int g = session.working.positions.Length / 2;
            Assert.IsTrue(session.CanPinParticle(g), "場面の前提：真ん中の粒子は固定できる");
            Assert.IsFalse(session.IsParticlePinned(g));
            string name = RecordedName(() => session.TogglePin(g));
            Assert.AreEqual("Pin Cable Particle", name);
            Assert.IsTrue(session.IsParticlePinned(g));
            Undo.PerformUndo();
            Assert.IsFalse(session.IsParticlePinned(g), "1 回の Undo で、固定が戻る");
        }

        /// <summary>高さ 0 の床に、x 方向へ 50 cm ごとに 5 か所（2 m）留めたケーブル</summary>
        private void PlaceFastened()
        {
            session.StartNew();
            CableSettings s = session.working.settings;
            s.useFloorPlane = true;
            s.floorHeight = 0f;
            float r = s.Radius;
            var cps = session.working.controlPoints;
            cps.Add(new CableControlPoint { position = new Vector3(69.7f, r, 70f), pinned = true });
            for (int i = 0; i <= 4; i++)
            {
                cps.Add(new CableControlPoint
                {
                    position = new Vector3(70f + i * 0.5f, r, 70f), pinned = true, fastener = CableFastenerType.Tape,
                    surfaceNormal = Vector3.up, surfacePoint = new Vector3(70f + i * 0.5f, 0f, 70f)
                });
            }
            cps.Add(new CableControlPoint { position = new Vector3(72.3f, r, 70f), pinned = true });
            session.OnControlPointsChanged();
            Assert.AreEqual(5, session.FastenCount, "場面の前提：留める点が 5 か所");
        }

        [Test]
        public void FastenCount_SaysThatTheIntervalChanged()
        {
            PlaceFastened();
            float interval = session.IntervalForCount(3, 0.5f);
            Assert.AreEqual(0.9f, interval, 0.001f, "2 m を 3 か所で留める間隔（同じ数になる間隔のうち、狭いほう）");
            session.ApplyFastenSettings(false, true, CableFastenerType.Tape, interval, 3, 0.5f);
            Assert.AreEqual(3, session.FastenCount);
            StringAssert.Contains("3 か所にするため", session.message);
            StringAssert.Contains("「間隔」を 50 cm から 90 cm に変えました", session.message, "数を入れて間隔の欄が変わった理由を出す");
        }

        [Test]
        public void FastenCount_SaysSo_WhenTheCountCannotBeReached()
        {
            PlaceFastened();
            float interval = session.IntervalForCount(1, 0.5f);
            session.ApplyFastenSettings(false, true, CableFastenerType.Tape, interval, 1, 0.5f);
            Assert.AreEqual(2, session.FastenCount, "列の両端は残る");
            StringAssert.Contains("1 か所にはできないので、いちばん近い 2 か所にしました", session.message);
        }

        [Test]
        public void FastenInterval_SaysThatTheCountChanged()
        {
            PlaceFastened();
            session.ApplyFastenSettings(false, true, CableFastenerType.Tape, 1f);
            StringAssert.Contains("「間隔」を変えたので、留める点は 5 か所から 3 か所になりました", session.message);
        }

        [Test]
        public void Scroll_StartsAtTheTop_AndTheListComesBackWhereItWas()
        {
            session.scroll = new Vector2(0f, 300f);
            session.StartNew();
            Assert.AreEqual(Vector2.zero, session.scroll, "編集の画面は、いちばん上から始まる");
            session.scroll = new Vector2(0f, 120f);
            session.StartNew();
            Assert.AreEqual(Vector2.zero, session.scroll, "続けて次のケーブルを作るときも、上から");
            session.ExitToIdle();
            Assert.AreEqual(new Vector2(0f, 300f), session.scroll, "最初の画面は、離れたときの位置に戻る");
        }

        [Test]
        public void NeedsResimulate_IsTrue_OnlyWhileTheSettledShapeWasReset()
        {
            PlaceEnds();
            Assert.IsFalse(session.NeedsResimulate, "なじませる前は、ふつうの案内");
            session.shapeSettled = true;
            session.Generate(false);
            Assert.IsTrue(session.NeedsResimulate, "なじませた形が作り直されたら、なじませ直しを待つ");
            StringAssert.Contains("「重力でなじませる」を押すと、自然な形に落ち着きます", session.NextStepHint());
            session.StartNew();
            Assert.IsFalse(session.NeedsResimulate, "新しく作り始めたら消える");
        }

        [Test]
        public void PortsFacing_LeavesOutPortsThatFaceAway()
        {
            Transform front = new GameObject("Port_Front").transform;
            Transform back = new GameObject("Port_Back").transform;
            Transform off = new GameObject("Port_Off").transform;
            front.SetParent(root.transform);
            back.SetParent(root.transform);
            off.SetParent(root.transform);
            front.SetPositionAndRotation(new Vector3(80f, 1f, 80f), Quaternion.LookRotation(Vector3.back));
            back.SetPositionAndRotation(new Vector3(80f, 1f, 80.3f), Quaternion.LookRotation(Vector3.forward));
            off.SetPositionAndRotation(new Vector3(80.2f, 1f, 80f), Quaternion.LookRotation(Vector3.back));
            off.gameObject.SetActive(false);
            var all = new System.Collections.Generic.List<Transform> { front, back, off, null };
            var shown = new System.Collections.Generic.List<Transform>();
            CableSceneQueries.PortsFacing(all, new Vector3(80f, 1.5f, 78f), Vector3.forward, false, shown);
            CollectionAssert.AreEqual(new[] { front }, shown, "手前を向いた口だけ（裏側の口と、非アクティブの口は出さない）");
            CableSceneQueries.PortsFacing(all, new Vector3(80f, 1.5f, 78f), Vector3.back, true, shown);
            CollectionAssert.AreEqual(new[] { back }, shown, "平行投影では、カメラの向きで見る");
        }

        [Test]
        public void Prop_IsPlacedOnTheSurfaceBelow_AndTheNoteSaysWhatToConnect()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.SetParent(root.transform);
            floor.transform.position = new Vector3(120f, -0.5f, 120f);
            floor.transform.localScale = new Vector3(4f, 1f, 4f);
            Physics.SyncTransforms();
            Assert.AreEqual(0f, CableProps.SurfaceBelow(new Vector3(120f, 0.45f, 120f)).y, 1e-4f, "見ている所の中心（宙）ではなく、真下の面に置く");
            Assert.AreEqual(0.45f, CableProps.SurfaceBelow(new Vector3(300f, 0.45f, 300f)).y, 1e-4f, "下に面が無ければ、そのまま");

            CableProps.Entry brick = System.Array.Find(CableProps.ENTRIES, e => e.prefab == "AcAdapterBrick");
            string note = CableEditSession.PropPlacedNote(brick);
            StringAssert.Contains("Port_AC", note);
            StringAssert.Contains("Port_DC", note);
            StringAssert.Contains(L.T(CablePresets.FindById("power-standard").name), note);
            StringAssert.Contains(L.T(CablePresets.FindById("dc-adapter").name), note);
            Assert.IsNotEmpty(CableEditSession.PropPlacedNote(CableProps.ENTRIES[0]));
        }

        [Test]
        public void PropButtons_WrapToNextLineInsteadOfGoingOffTheWindow()
        {
            // 収まるなら 1 行
            CollectionAssert.AreEqual(new[] { 4 }, CableEditSession.WrapButtons(new[] { 60f, 70f, 70f, 80f }, 300f, 4f));
            // 収まらない分は次の行へ（英語で「AC adapter」が窓の外に出て見えなかった）
            CollectionAssert.AreEqual(new[] { 2, 2 }, CableEditSession.WrapButtons(new[] { 80f, 140f, 80f, 90f }, 230f, 4f));
            // 1 つでも幅を超えるボタンは、その行に 1 つだけ置く（消さない）
            CollectionAssert.AreEqual(new[] { 1, 1 }, CableEditSession.WrapButtons(new[] { 400f, 50f }, 300f, 4f));
            CollectionAssert.IsEmpty(CableEditSession.WrapButtons(new float[0], 300f, 4f));
        }

        [Test]
        public void FacingPort_SnapsEvenWhenTheMouseHitsTheFloorBehind()
        {
            // 小物の箱の側面の口は、丸が箱の外にはみ出して見える。そこを押すと光線は奥の床に当たるが、丸の上ならつながる
            Transform port = new GameObject("Port_DC").transform;
            port.SetParent(root.transform);
            port.position = new Vector3(80f, 0.5f, 80f);
            var facing = new System.Collections.Generic.List<Transform> { port, null };
            var ray = new Ray(new Vector3(80.01f, 1.5f, 79f), new Vector3(0f, -1f, 1f));
            Vector3 floor = new Vector3(80.01f, 0f, 80.5f);
            Assert.AreSame(port, CableSceneQueries.NearestTerminalOnRay(facing, ray, floor, CableSceneHandles.TERMINAL_SNAP_DISTANCE), "丸の中を通る光線なら、奥の床に当たっていてもつなぐ先になる");
            Vector3 lid = new Vector3(80.01f, 1f, 79.5f);
            Assert.IsNull(CableSceneQueries.NearestTerminalOnRay(facing, ray, lid, CableSceneHandles.TERMINAL_SNAP_DISTANCE), "マウスの下の面より奥にある口へは、つながない");
            var beside = new Ray(new Vector3(80.2f, 1.5f, 79f), new Vector3(0f, -1f, 1f));
            Assert.IsNull(CableSceneQueries.NearestTerminalOnRay(facing, beside, floor, CableSceneHandles.TERMINAL_SNAP_DISTANCE), "丸の外では、つながない");
        }

        [Test]
        public void Hold_ThreeSteps()
        {
            PlaceMiddle();
            CableControlPoint cp = session.working.controlPoints[1];
            Assert.AreEqual(CableEditSession.PointHold.Fixed, CableEditSession.HoldOf(cp));

            session.SetPointHold(1, CableEditSession.PointHold.Pull);
            Assert.IsFalse(cp.pinned);
            Assert.AreEqual(CableControlPoint.DEFAULT_PULL, cp.pull, "引き寄せるの初めの強さ");
            Assert.AreEqual(CableEditSession.PointHold.Pull, CableEditSession.HoldOf(cp));

            session.SetPointPullPercent(1, 80f);
            Assert.AreEqual(0.8f, cp.pull, 1e-5f);
            session.SetPointPullPercent(1, 0f);
            Assert.AreEqual(0.01f, cp.pull, 1e-5f, "強さの欄では 0 にならない（0 はガイド）");
            session.SetPointPullPercent(1, 80f);

            session.SetPointHold(1, CableEditSession.PointHold.Fixed);
            Assert.IsTrue(cp.pinned);
            Assert.AreEqual(CableEditSession.PointHold.Fixed, CableEditSession.HoldOf(cp));
            session.SetPointHold(1, CableEditSession.PointHold.Pull);
            Assert.AreEqual(0.8f, cp.pull, 1e-5f, "固定から戻すと、前の強さで始まる");

            session.SetPointHold(1, CableEditSession.PointHold.Guide);
            Assert.IsFalse(cp.pinned);
            Assert.AreEqual(0f, cp.pull);
            Assert.AreEqual(CableEditSession.PointHold.Guide, CableEditSession.HoldOf(cp));
            foreach (CableEditSession.PointHold hold in System.Enum.GetValues(typeof(CableEditSession.PointHold)))
            {
                Assert.IsNotEmpty(CableEditSession.HoldNote(hold));
            }
            // 引き寄せる強さは「かんたん」に欄が無いので、いまの値・標準の値・変える場所を説明に書く
            StringAssert.Contains("25", CableEditSession.PullNote(0.25f, false));
            StringAssert.Contains("50", CableEditSession.PullNote(0.25f, false));
            StringAssert.Contains(L.T("詳細"), CableEditSession.PullNote(0.25f, false));
            StringAssert.Contains("50", CableEditSession.PullNote(0.25f, true));
            StringAssert.Contains(L.T("重力でなじませる"), CableEditSession.PullNote(0.25f, true));
            // AC アダプターのプリセットは、箱（小物）との関係を出す。ほかのプリセットでは出さない
            StringAssert.Contains("Port_DC", CableEditSession.PresetGuide("dc-adapter"));
            StringAssert.Contains(L.T("小物を置く"), CableEditSession.PresetGuide("dc-adapter-angled"));
            StringAssert.Contains(L.T("小物を置く"), CableEditSession.PresetGuide("ac-adapter-wall"));
            Assert.IsNull(CableEditSession.PresetGuide("power-standard"));
            Assert.IsNotEmpty(CableEditSession.HoldLegend());
        }

        [Test]
        public void ReversePlug_OnlyAtALinkedAdapterEnd_AndOneUndoTurnsItBack()
        {
            Transform outlet = new GameObject("Port_Outlet [電源プラグ]").transform;
            outlet.SetParent(root.transform);
            outlet.position = START;
            outlet.rotation = Quaternion.LookRotation(Vector3.back, Vector3.up);
            PlaceEnds();
            CablePresets.Find("ac-adapter-wall").Apply(session.working.settings);
            Assert.IsFalse(session.CanReversePlug(true), "つないでいない端は、「ケーブルの出る向き」で回せるので出さない");

            session.startTerminal = outlet;
            session.SyncTerminals();
            Assert.IsTrue(session.CanReversePlug(true), "つないだ AC アダプターの端に出す");
            Assert.IsFalse(session.CanReversePlug(false), "DC プラグの端には出さない");
            Assert.IsFalse(session.PlugReversed(true));
            float normal = session.working.settings.startConnectorRoll;

            Assert.AreEqual("Reverse Cable Plug", RecordedName(() => session.SetPlugReversed(true, true)));
            Assert.IsTrue(session.PlugReversed(true));
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(normal, session.working.settings.startConnectorRoll)), Is.EqualTo(180f).Within(0.01f), "すぐに回転が変わる");
            Assert.IsTrue(session.working.HasShape, "形を作り直す");
            Assert.AreEqual(Quaternion.LookRotation(Vector3.back, Vector3.up), outlet.rotation, "つなぐ先は回さない");
            session.SyncTerminals();
            Assert.IsTrue(session.PlugReversed(true), "合わせ直しても、逆向きのまま");

            Undo.PerformUndo();
            Assert.IsFalse(session.PlugReversed(true), "1 回の Undo で戻る");
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(normal, session.working.settings.startConnectorRoll)), Is.LessThan(0.01f));

            // ほかの端子では出さない
            session.working.settings.startConnector = CableConnectorType.AcPlug2P;
            Assert.IsFalse(session.CanReversePlug(true), "平行 2P のプラグは、逆にしても形が同じ");

            // 新しいケーブルは、ふつうの向きから
            session.working.settings.startConnector = CableConnectorType.AcAdapter;
            session.working.settings.startPlugReversed = true;
            session.StartNew();
            Assert.IsFalse(session.working.settings.startPlugReversed);
        }

        [Test]
        public void AcAdapter_RollFieldOnlyWhenItMatters()
        {
            session.working.settings.startConnector = CableConnectorType.AcAdapter;
            session.working.settings.endConnector = CableConnectorType.DcPlugL;
            Assert.IsFalse(session.LRollMatters(true, false), "寝かせた AC アダプターは刃が上と決まっているので、向きの欄は出さない");
            Assert.IsTrue(session.LRollMatters(true, true));
            Assert.IsTrue(session.LRollMatters(false, false), "丸い L 字のプラグは、寝かせても頭の向きを回せる");
            Assert.AreNotEqual(session.LyingLNote(true), session.LyingLNote(false));
        }
    }
}
#endif

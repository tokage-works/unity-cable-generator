---
name: procedural-cable-generator
description: Unity のエディター拡張「Procedural Cable Generator」（TokageWorks）で、ケーブルのメッシュを C# のスクリプトから作る。VRChat のワールドなどで「機材をケーブルでつないで」「電源を床に這わせて」「マイクスタンドに巻いて」と頼まれたとき、CableAutoRouter や CableConnection を使うコードを書くとき、作ったケーブルを機材の移動に合わせて作り直すとき、今あるケーブルの端子やプリセットを替えるとき、ツールを更新したあとにメッシュを作り直すときに使う。
---

# Procedural Cable Generator をスクリプトから使う

床や机に乗ったケーブルのメッシュを作る、Unity のエディター拡張です（Unity 2022.3、エディターでだけ動く）。人はウィンドウ（`Tools > TokageWorks > Cable Generator`）で作りますが、同じことを C# から頼めます。窓口は `TokageWorks.CableAutoRouter` と `TokageWorks.CableConnection` の 2 つです。

1 本のケーブルは、「どこから」「どこへ」「どのプリセットで」を書いた `CableConnection` 1 つです。渡すと、形を作り、重力でなじませ、メッシュをアセットに保存し、シーンに置くところまで行います。返ったときには、なじませまで済んでいます（あとから別に呼ぶものはありません）。

## 進め方

新しく作るときは、この節から読みます。今あるケーブルを直すときは「今あるケーブルを直す」の節を、ツールを更新したあとは「ツールを更新したら」の節を読みます。

1. シーンを調べる。機材と、つなぐ先（差し込み口の目印）の階層パスを集める（`CableAutoRouter.ListPorts()` で一覧にできる）。
2. `CableConnection` の配列を書き、`CableAutoRouter.ConnectAllReport` に渡す。
3. 返った `Report` を見る。失敗と知らせを読み、直して、もう一度渡す。できたケーブルの中身は `CableAutoRouter.Describe(ケーブル)` で確かめられる。
4. シーンを保存する。

## Unity でコードを動かす

スクリプトは `Editor` という名前のフォルダに置きます（例：`Assets/Editor/WireBooth.cs`）。エディター専用のコードなので、ほかの場所に置くとビルドで失敗します。

| 状況 | 動かし方 |
|---|---|
| 人がそのプロジェクトを Unity で開いている | `[MenuItem("Tools/Wire Booth")]` を付けた static メソッドにして、人にメニューを押してもらう。Unity でコードを実行できる道具（MCP など）があれば、それで呼ぶ |
| 開いていない | `Unity.exe -batchmode -quit -projectPath <プロジェクト> -executeMethod WireBooth.Run -logFile <ログ>`。メソッドの中でシーンを開き、最後に保存する（下の例）。結果は `Debug.Log` でログに出す |

同じプロジェクトを Unity で開いているあいだは、バッチモードでは動かせません。人が開いている Unity を、断りなく閉じてはいけません。

## つなぐ先と階層パス

つなぐ先は、機材の差し込み口に置いた空のオブジェクト（Transform だけで、子が無い）です。位置は差し込み口の穴の中心で機材の表面の高さ、+Z はケーブルが機材から出ていく向き、+Y は端子の上です。

- `fromPath`・`toPath` には、シーンのいちばん上からの階層パスを書きます（`Booth/Mixer/Port_Power`）。同じ名前の兄弟があるときは、`名前[1]` のように 0 始まりの番号を付けます。手で書かずに、`CableAutoRouter.GetPath(transform)` で作ると間違えません。
- つなぐ先の名前に `[rca]` のような合う端子が付いていれば、パスにもその名前のまま書きます（`Booth/Mixer/Port_In1 [rca]`。空白と `[rca]` も名前の一部で、同じ名前の兄弟を選ぶ番号 `[1]` とは別のもの）。
- つなぐ先が無い機材には、先に作ります。`new GameObject("Port_Power")` を機材の子にして、位置と向きを上のとおりに合わせます（下に例があります）。名前を `Port` で始めると、ウィンドウの一覧にも出ます。
- 名前に `[hdmi]` のように合う端子を書くと、違う端子のケーブルをつないだときに人に知らせが出ます（`Port_Out [hdmi]`）。壁のコンセントや電源タップの口は `ac-plug` で、平行 2P・接地 2P のプラグにも、AC アダプターの本体にも合います。書ける名前：`rca`、`usb-a`、`usb-b`、`usb-c`、`xlr-male`、`xlr-female`、`phone`、`mini-plug`、`ac-plug`、`iec-c13`、`iec-c14`、`c-type-30a`、`dc-plug`、`hdmi`、`lan`、`speakon`、`dmx-male`、`dmx-female`、`bnc`、`vga`、`dvi`、`dsub25`、`centronics`。
- ケーブルは、つなぐ先を階層パスで覚えます。作ったあとに名前や親を変えると、作り直せなくなります（変えたときは `CableAutoRouter.RewritePathsReport` でパスを書き換える）。

### 合う端子の印が無い口

名前に `[rca]` のような印が無い口は、何をつないでもよい口です。機材の種類から、ふつうの端子を選びます。推測で選んだときは、報告にそう書きます。

| 口 | ふつうのケーブル | プリセットと向き |
|---|---|---|
| マイク → ミキサーのマイク入力 | XLR | `xlr`。from がマイク |
| ミキサーのメイン出力 → 電源の要るスピーカー（パワード）やアンプ | XLR（フォーンのこともある） | `xlr`。from がミキサー |
| アンプ → 電源の要らないスピーカー（パッシブ） | スピコン | `speakon` |
| プレーヤー・CDJ・ターンテーブル → DJ ミキサー | RCA の左右 2 本 | `rca` を 2 本（右は `Red`、左は `White`） |
| ギター・キーボード → アンプやミキサー | フォーン | `phone`、`guitar-curl` |
| ヘッドホン | ミニプラグかフォーン | `headphone-curl` |
| 照明の卓 → 灯体、灯体 → 次の灯体 | DMX | `dmx`。from が受ける側（灯体の入力） |
| PC・再生機 → モニターやプロジェクター | HDMI | `hdmi` |
| PC → オーディオインターフェースやコントローラー | USB | `usb-a-b`。from が PC |
| PC・機材 → ハブやルーター | LAN | `lan` |
| コンセント・タップ → 大きめの機材の電源 | 電源ケーブル | `power-standard`。from がコンセント |
| コンセント・タップ → 小さい機材やノートパソコンの電源 | AC アダプター | `ac-adapter-wall`。from がコンセント |

XLR は、信号を出す側（マイク、ミキサーの出力）にメスを挿します。`xlr` は始点がメスなので、from を出す側にします。DMX は逆で、受ける側にメスを挿します。スピーカーは、電源の口（や電源ケーブル）があればパワード、無ければパッシブと見ます。分からなければ、人に聞くか、選んだほうを報告に書きます。

## いちばん小さい例：機材どうしをつなぐ

```csharp
using TokageWorks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WireBooth
{
    [MenuItem("Tools/Wire Booth")]
    public static void ConnectDevices()
    {
        var list = new[]
        {
            new CableConnection
            {
                name = "Rca_Player_Mixer",
                fromPath = "Booth/Player/Port_Out",
                toPath = "Booth/Mixer/Port_In1",
                preset = "rca",
                slack = 0.2f,
            },
            new CableConnection
            {
                name = "Pwr_Mixer",
                fromPath = "Booth/PowerStrip/Port_Outlet1",
                toPath = "Booth/Mixer/Port_Power",
                preset = "power-2p-iec",
            },
        };
        // 作ったケーブルを入れる親（null ならシーンのいちばん上）
        GameObject parent = GameObject.Find("Booth/Cables");
        CableAutoRouter.Report report = CableAutoRouter.ConnectAllReport(
            list, "Assets/CableGenerator/Cables", parent != null ? parent.transform : null, true);
        Log(report);
    }

    // うまくいったかは、文の中の言葉ではなく型で見分ける
    static bool Log(CableAutoRouter.Report report)
    {
        foreach (CableAutoRouter.Result r in report.results)
        {
            if (r.Failed) Debug.LogError(r.line);                               // 何も作っていない
            else if (r.kind == CableAutoRouter.ResultKind.Unchanged) Debug.Log(r.line); // 動いていないので、変えていない
            else if (!string.IsNullOrEmpty(r.message)) Debug.LogWarning(r.line); // 作ったが、知らせがある
            else Debug.Log(r.line);
        }
        return report.Ok;
    }
}
```

保存先のフォルダは、無ければ作られます。`ConnectAllReport` の最後の引数が `true` なら、先に作ったケーブルの上に、次のケーブルが乗ります。プリセットの始点側の端子が `fromPath` に、終点側の端子が `toPath` に付きます（`power-2p-iec` なら、`fromPath` がコンセント、`toPath` が機材）。

バッチモードで動かすときは、シーンを開いてから呼び、最後に保存します。

```csharp
    public static void RunInBatch()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Booth.unity");
        ConnectDevices();
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
    }
```

## CableConnection の項目

| 項目 | 内容 |
|---|---|
| `name` | ケーブルの名前（オブジェクトとアセットの名前になる） |
| `fromPath`・`toPath` | 始点・終点のつなぐ先の階層パス |
| `preset` | プリセットの英数字の名前（下の表）。空なら直径 8 mm の端子なしのケーブル |
| `slack` | たるみ。0.2 で経路より 20 % 長い（書かなければ 0.2） |
| `length` | 全長 (m)。入れると `slack` より優先する。足りなければ引き上げて、知らせを返す |
| `waypoints` | 通したい所（ワールド座標）。`fromPath` の側から `toPath` の側へ、通る順に書く。机から床へ下りる所のように、物の角を回る所には書かなくてよい（なじませると、角に沿って下りる） |
| `waypointPinned` | `true` の点は必ず通る（固定）。書かなければ、はじめの形を寄せるだけ（ガイド） |
| `waypointPull` | 0〜1。0 より大きい点は、なじませるあいだもその点へ引き寄せる（重さや机に負ければ離れる） |
| `waypointFastener`・`waypointNormal` | `"Tape"` か `"Clip"` を入れた点は、面に留める。その点の `waypoints` には面の上の点を入れる。`waypointNormal` は面の法線で、書かなければ上向きの面（床や机） |
| `fastenInterval` | 0 より大きければ、まっすぐ並んだ留める点のあいだを、この間隔 (m) で留める |
| `fastenTapeColor` | テープの色。`White`、`Black`、`Silver` |
| `wraps` | 棒への巻きつけ（`CableWrapSpec` の配列）。`axisStart`・`axisEnd`（棒の軸の上の 2 点。ワールド座標。どちらを先に書いても、ケーブルが来る側から巻き始める。棒の全体でなく、巻きたい区間の両端でよい）、`rodRadius`（棒の半径）、`turns`（巻き数。0 なら長さから決める。負なら逆回り）、`jitter`（不ぞろい 0〜1。書かなければ 0.3） |
| `bundleWithPath` | 束ねる相手の、保存したケーブルの階層パス。相手の留める点の横に並べて留める。入れると `waypoints` は使わない |
| `startConnector`・`endConnector` | 端子の上書き（下の一覧） |
| `startPlugReversed`・`endPlugReversed` | `true` で、AC アダプターの本体（`AcAdapter`）をコンセントへ 180 度逆に挿す。コードが本体の上から出る（書かなければ下から）。ほかの端子では使えない |
| `connectorColor` | 端子の帯の色。`Red`、`White`、`Yellow`、`Black` |
| `color` | ケーブルの色。`Black`、`White`、`Gray`、`Red`、`Blue`、`Yellow`、`Green` |
| `tripleCord` | `true` で 3 本並び（黄・白・赤の AV ケーブル） |
| `useFromDirection`・`useToDirection` | つなぐ先の向き（+Z）へまっすぐ出すか（書かなければ true） |
| `diameter`・`seed` | 直径 (m) の上書きと、乱数の種（同じ種なら同じ形） |

### プリセット

矢印（→）のあるプリセットは、矢印の左の端子が始点（つなぐ先の from の側）に、右の端子が終点（to の側）に付きます。機材の電源は、機材の側が IEC C13 の入口なら電源ケーブル（接地 2P か平行 2P）、DC の入口なら AC アダプターです。

| 名前 | 中身 |
|---|---|
| `power-standard`・`power-heavy` | 電源ケーブル（接地 2P プラグ → IEC C13。標準／太くて硬い） |
| `power-2p-iec` | 機材の電源ケーブル（平行 2P → IEC C13） |
| `iec-extension` | 電源の延長（IEC C14 → C13） |
| `extension-reel` | 延長コード（接地 2P プラグ） |
| `mains-c30` | 幹線（C 型 30A、太い） |
| `dc-adapter`・`dc-adapter-angled` | AC アダプターのコード（片側だけ DC プラグ。まっすぐ／L字） |
| `ac-adapter-wall` | AC アダプター（コンセントに挿す本体 → DC プラグ） |
| `rca`・`av-rca` | RCA（1 本／3 色の 3 本並び） |
| `xlr`・`mic-xlr-phone` | XLR（メス → オス）／マイク用（XLR → フォーン） |
| `phone`・`mini-plug`・`speakon` | フォーン 6.3 mm／ミニプラグ 3.5 mm／スピコン（両端） |
| `headphone-curl`・`guitar-curl` | カールコード（ミニプラグ／フォーン） |
| `dmx`・`bnc` | DMX（5 ピン）／BNC（同軸） |
| `hdmi`・`vga`・`dvi` | 映像のケーブル（両端） |
| `usb-a-b`・`usb-c`・`thin-usb-a-c`・`lan`・`printer` | USB、LAN、プリンター |
| `multicore` | 太い多芯ケーブル（両端スピコン） |
| `neat`・`casual`・`gathered` | 置き方だけのプリセット（きれいめ／無造作／余りを束ねて置いた） |

### 端子

`Rca`、`UsbA`、`UsbB`、`UsbC`、`XlrMale`、`XlrFemale`、`Xlr5Male`、`Xlr5Female`、`Phone`、`MiniPhone`、`MiniPhoneL`、`Speakon`、`Bnc`、`Hdmi`、`Vga`、`Dvi`、`DSub25`、`Centronics36`、`Rj45`、`AcPlug2P`、`AcPlug2PE`、`AcAdapter`、`IecC13`、`IecC14`、`CType30A`、`DcPlug`、`DcPlugL`、`None`

## 例：電源を床に這わせて留める

留める点には、面の上の点を入れます。床の高さは、`Physics.Raycast` で上から下へ調べると確かです。

```csharp
    [MenuItem("Tools/Wire Floor Power")]
    public static void FloorPower()
    {
        var c = new CableConnection
        {
            name = "Pwr_Floor",
            fromPath = "Room/WallOutlet/Port_Outlet1",
            toPath = "Booth/PowerStrip/Port_Cord",
            preset = "extension-reel",
            // 壁ぎわに下ろしてから、床の上をまっすぐ進む
            waypoints = new[] { OnFloor(0.2f, 3.0f), OnFloor(2.6f, 3.0f), OnFloor(2.6f, 1.2f) },
            waypointFastener = new[] { "Tape", "Tape", "Tape" },
            fastenInterval = 0.6f,
            fastenTapeColor = "Black",
        };
        Log(CableAutoRouter.ConnectAllReport(new[] { c }, "Assets/CableGenerator/Cables", null, true));
    }

    // (x, z) の真下にある床の上の点
    static Vector3 OnFloor(float x, float z)
    {
        RaycastHit hit;
        if (Physics.Raycast(new Vector3(x, 3f, z), Vector3.down, out hit, 10f)) return hit.point;
        return new Vector3(x, 0f, z);
    }
```

## 例：マイクスタンドに巻く

```csharp
    [MenuItem("Tools/Wire Mic Stand")]
    public static void MicStand()
    {
        Transform stand = GameObject.Find("Stage/MicStand/Pole").transform;
        var c = new CableConnection
        {
            name = "Mic_1",
            // xlr はメス → オス。メス（始点）をマイクに、オス（終点）をミキサーの入力に挿す
            fromPath = "Stage/MicStand/Port_Mic",
            toPath = "Stage/Mixer/Port_Mic1",
            preset = "xlr",
            wraps = new[]
            {
                new CableWrapSpec
                {
                    // 棒の軸の上の 2 点（表面ではなく、棒の中心）
                    axisStart = stand.position + Vector3.up * 0.2f,
                    axisEnd = stand.position + Vector3.up * 1.3f,
                    rodRadius = 0.012f,
                },
            },
        };
        Log(CableAutoRouter.ConnectAllReport(new[] { c }, "Assets/CableGenerator/Cables", null, true));
    }
```

## 例：つなぐ先の無い機材に、つなぐ先を作ってつなぐ

機材の見た目の箱（`Renderer.bounds`）から、面の中心を求めます。機材が斜めを向いているときは、位置がずれるので、作ったあとで合わせます。

```csharp
    [MenuItem("Tools/Wire Speaker")]
    public static void Speaker()
    {
        Transform speaker = GameObject.Find("Stage/Speaker").transform;
        // 背面（スピーカーの -Z の面）の中心に作る
        Transform port = AddPort(speaker, "Port_In [speakon]", -speaker.forward);
        var c = new CableConnection
        {
            name = "Spk_1",
            fromPath = "Stage/Mixer/Port_Main_Out",
            toPath = CableAutoRouter.GetPath(port),
            preset = "speakon",
        };
        Log(CableAutoRouter.ConnectAllReport(new[] { c }, "Assets/CableGenerator/Cables", null, true));
    }

    // 機材の、outward の向き（ワールド）の面の中心に、つなぐ先を作る。+Z が機材から外へ向く
    static Transform AddPort(Transform device, string name, Vector3 outward)
    {
        outward = outward.normalized;
        Renderer[] renderers = device.GetComponentsInChildren<Renderer>();
        Bounds b = renderers[0].bounds;
        foreach (Renderer r in renderers) b.Encapsulate(r.bounds);
        float half = Mathf.Abs(outward.x) * b.extents.x + Mathf.Abs(outward.y) * b.extents.y + Mathf.Abs(outward.z) * b.extents.z;
        var port = new GameObject(name).transform;
        port.SetParent(device, true);
        port.position = b.center + outward * half;
        port.rotation = Quaternion.LookRotation(outward, Mathf.Abs(outward.y) > 0.9f ? Vector3.forward : Vector3.up);
        return port;
    }
```

## 例：シーンを調べる・できたケーブルを確かめる

どちらも読むだけで、何も書き換えません。配線の前につなぐ先を集めるときと、作ったあと・作り直したあとに確かめるときに使います。

```csharp
    [MenuItem("Tools/Inspect Cables")]
    public static void Inspect()
    {
        // つなぐ先：階層パス、合う端子の印、位置と外への向き、つないであるケーブル
        foreach (CablePortInfo p in CableAutoRouter.ListPorts())
        {
            Debug.Log(p.path + " tag=" + p.tag + " position=" + p.position + " outward=" + p.outward + " inUse=" + p.InUse);
        }
        // ケーブル：端子、全長、留め具と巻きつけの数、端がつなぐ先に合っているか
        GameObject parent = GameObject.Find("Booth/Cables");
        foreach (CableInfo c in CableAutoRouter.DescribeUnder(parent != null ? parent.transform : null))
        {
            if (c.EndsMatch) Debug.Log(c.line);
            else Debug.LogWarning(c.line); // 端がつなぐ先からずれている（機材を動かしたあとなど）
        }
    }
```

| `CablePortInfo` | 内容 |
|---|---|
| `path` | 階層パス。`fromPath`・`toPath` にそのまま書ける |
| `tag`・`connectors` | 名前の [ ] の中と、それに合う端子（印が無ければ空） |
| `position`・`outward` | 位置と、外への向き（ワールド座標） |
| `cables`・`InUse` | つないであるケーブルと、1 本でもつないであるか |

`ListPorts(機材.transform)` のように渡すと、その下だけを返します。つなぐ先として数えるのは、名前が `Port` で始まる、子の無い空のオブジェクトです。

| `CableInfo` | 内容 |
|---|---|
| `fromPath`・`toPath`、`from`・`to` | 記録してあるつなぐ先と、いま見つかる Transform（見つからなければ null） |
| `startConnector`・`endConnector` | 両端の端子 |
| `startPlugReversed`・`endPlugReversed` | 端子を 180 度逆に挿してあるか（AC アダプターの本体だけ） |
| `preset` | 今の設定に合うプリセットの英数字の名前。合わなければ空（ウィンドウでは「カスタム」） |
| `color`・`connectorColor` | ケーブルの色と、端子の帯の色 |
| `scripted` | スクリプトで作ったケーブルか。作り直しは、作ったときの記録から行う（人がウィンドウで開いて保存すると false になる） |
| `length`・`diameter` | 全長と太さ (m) |
| `fasteners`・`wraps` | 留めてある点の数と、棒への巻きつけの数 |
| `waypoints` | 両端を除いた中間点（ワールド座標） |
| `startWorld`・`endWorld` | 両端の位置（ワールド座標） |
| `startGap`・`endGap`、`EndsMatch` | 端とつなぐ先のずれ (m。見つからなければ -1)と、両端とも合っているか |

`CableAutoRouter.Describe(ケーブル)` は 1 本ぶんを返します（保存済みのケーブルでなければ null）。

## 今あるケーブルを直す

作ってあるケーブルは、消して作り直す前に、下の関数で直します。消すと、人がウィンドウで整えた形や留め具も消えます。

1. `CableAutoRouter.DescribeUnder(親)` で一覧にする（読むだけ）。`preset`・`scripted`・`color`・`connectorColor` も見られる（上の表）。
2. 端子を替える前に、機材の実物の端子と、プロジェクトの README などの記録を確かめる。端子が口に合わないケーブルは、わざと付けた変換ケーブルかもしれない。「合う端子の印が無い口」の表は、新しく作るときの目安で、今あるケーブルの端子を替える理由にはならない。分からなければ人に聞く。
3. 下の表から関数を選ぶ。

| したいこと | 呼ぶもの |
|---|---|
| 端子・プリセット・太さ・色を替える | `CableAutoRouter.ChangeReport(ケーブル, new CableChange { ... })`。書いた項目だけを替える。中間点・留める点・巻きつけは残し、形をなじませ直す（手で直した形と固定は消える）。色だけなら形はそのまま |
| 機材を動かした・つなぐ先を回した | `CableAutoRouter.RegenerateUnderReport(親, 確認の関数)`（「作ったあと」の節） |
| つなぐ先の名前や親を変えた | `CableAutoRouter.RewritePathsReport(ケーブル, 古いパスの先頭, 新しいパスの先頭)` |
| 通る所を変える | そのケーブルを消して、新しい中間点で作り直す |

`CableChange` の項目は `preset`、`startConnector`・`endConnector`、`startCustomConnector`・`endCustomConnector`、`connectorColor`、`color`、`diameter`、`startPlugReversed`・`endPlugReversed` で、書き方は `CableConnection` と同じです。プリセットを当ててから、ほかの項目で上書きします（ウィンドウでプリセットを選び直すのと同じ）。読めない値や、つなぐ先が見つからない端があれば、何も変えずに `Failed` が返ります。スクリプトで作ったケーブルは作ったときの記録も替わるので、あとで作り直しても替えた端子のままです。上書きの前に控えを取るので、人はウィンドウの「元に戻す」で戻せます。

```csharp
    [MenuItem("Tools/Fix Cables")]
    public static void FixExistingCables()
    {
        GameObject parent = GameObject.Find("Booth/Cables");
        if (parent == null) return;
        // 今あるケーブルを一覧にする（読むだけ）
        foreach (CableInfo c in CableAutoRouter.DescribeUnder(parent.transform))
        {
            Debug.Log(c.line + " preset=" + c.preset + " scripted=" + c.scripted + " color=" + c.color);
        }
        // 1 本の端子を替える（機材の実物の端子を確かめてから）
        GameObject laptop = GameObject.Find("Booth/Cables/Pwr_Laptop");
        if (laptop != null)
        {
            CableAutoRouter.Result r = CableAutoRouter.ChangeReport(laptop,
                new CableChange { preset = "ac-adapter-wall", endConnector = "UsbC" });
            if (r.Failed) Debug.LogError(r.line);
            else Debug.Log(r.line);
        }
    }
```

`internal` の関数をリフレクションで呼ばないでください。ここに無いことをしたいときは、人に伝えます。

なじませ直しは、1 本で 10〜20 秒ほどかかることがあり、そのあいだ Unity は止まります（`ChangeReport` と、形を作り直す `RegenerateUnderReport`）。MCP などから呼ぶときは、何本かずつに分けるか、結果を待つ時間を長くとります。

## ツールを更新したら

保存したケーブルは、ツールを更新しても形も見た目も変わりません。何もしなくてかまいません。新しい版の端子の形にしたいときだけ、`CableAutoRouter.RemeshUnderReport(親)` を呼びます。点・形・設定はそのままで、メッシュだけを今の版で作り直します（結果は `Remeshed`）。

## 結果の読み方

| 見る所 | 内容 |
|---|---|
| `report.Ok` | 失敗が無く、止めてもいない |
| `report.cancelled` | 確認が取れなかったので、何も変えていない（理由は `report.text`）。作り直しで、確認の関数に null を渡したときなど |
| `report.text` | 全部のケーブルの行（`result.line`）を改行でつないだ文。人に見せる用 |
| `report.Count(kind)` | その種類の結果の本数（`report.Count(CableAutoRouter.ResultKind.Rebuilt)` など） |
| `report.results[i]` | 渡した順の、1 本ごとの結果 |
| `result.kind` | `Made`（作った）、`Rebuilt`（作り直した）、`Nudged`（端だけ寄せた）、`Rewritten`、`Unchanged`、`Skipped`、`Failed`、`Held`（確認が要るので止めた）、`Remeshed`（形はそのままで、メッシュと色だけ作り直した） |
| `result.cable` | 作ったケーブルの GameObject。失敗なら null |
| `result.line`・`result.message` | 1 行の文と、理由や知らせ |
| `result.startMoved`・`result.endMoved` | 作り直しで、端がつなぐ先までどれだけ離れていたか (m)。作り直し以外は 0 |

## よくある失敗

| 起きること | わけと直し方 |
|---|---|
| 「つなぐ先が見つかりません」 | 階層パスが違う（どの段まで見つかったかが、知らせに出る）。`CableAutoRouter.GetPath(transform)` で作り直す。非アクティブな親の下にないかも見る |
| 「つなぐ先が見つかりません」で、最後の段が無いと出る | つなぐ先の名前の `[rca]` などを書き落としている。名前は `Port_In1 [rca]` のように、空白と [ ] まで含めて書く |
| 「プリセットが見つかりません」 | 上の表の名前を使う |
| ケーブルが机や機材を突き抜けて落ちる（知らせに物の名前が出る） | その物に Collider が無い。`CableProxyCollider.Add(物の GameObject, new CableSettings().collisionMask)` で、ケーブル用の Collider（ビルドに入らない）を付けてから作り直す。Collider が無いと先に分かっている物には、作る前に付けておいてよい |
| 留める点が増えない | `fastenInterval` は、同じ面でまっすぐ並んだ留める点のあいだにだけ足す。面に Collider が要る |
| 端子が逆を向く・機材に埋まる | つなぐ先の +Z が、機材から外へ出ていない |
| 全長が引き上げられた、と知らせが出る | `length` が経路より短い。`length` を外して `slack` に任せる |
| 「束ねる相手のケーブルが見つかりません」 | `bundleWithPath` には、保存したケーブル（このツールで作ったもの）の階層パスを入れる |

## 作ったあと

- 機材を動かしたら、`CableAutoRouter.RegenerateUnderReport(親, text => { Debug.Log(text); return true; })` で、親の下のケーブルをつなぐ先に合わせて作り直せます。太さ・端子・色は作ったときのまま、経路と長さだけ決め直します。動いていないケーブルは `Unchanged` で返ります。中間点（`waypoints`）と巻きつけの軸は、作ったときに書いたワールド座標のまま残り、機材といっしょには動きません。通る所も変えたいときは、そのケーブルを消して、新しい中間点で作り直します。端子やプリセットだけを替えるときは、消さずに `ChangeReport` を使います（「今あるケーブルを直す」の節）。
- 2 つ目の引数は確認の関数です。端が 1 cm 以上動くケーブルや、端子が回るケーブル（つなぐ先を +Z の軸で回したとき）があると、どのケーブルがどれだけ動くかの文を渡して 1 回だけ呼ばれ（全部のケーブルの分が、改行でつながっています）、true を返すと作り直します。null を渡すと、確認が取れないので何も変えずに `report.cancelled` が true で返ります（`results` は空）。人に頼まれた作り直しなら、文をログに出して true を返します。
- 同じ `name` でもう一度作ると、別のケーブルがもう 1 本でき、アセットは `名前 1.asset` のように番号が付きます（前のアセットは上書きしない）。やり直すときは、前のオブジェクトとアセットを消してから作ります。
- シーンに残るのは `MeshFilter` と `MeshRenderer` だけです。つなぐ先のパスや中間点は、保存先のアセット（`CableData`）が覚えています。中身は `CableAutoRouter.Describe(ケーブル)` で確かめられます（上の例）。もっと細かく見るときは、`CableAssetBaker.TryFindAsset(ケーブル, out CableData data)` で取り、`data.controlPoints`（留める点は `fastener` が `CableFastenerType.None` でない。棒に巻く点は `wrap` が true。`position` はケーブルの GameObject から見た位置で、ワールド座標は `ケーブル.transform.TransformPoint` で出す）や、`data.settings.cableLength`（全長）、`data.settings.startConnector`・`endConnector`（端子）を見ます。
- RCA の左右のように口が 2 つずつあるときは、1 本ずつ 2 本作ります（`av-rca` は、3 つの端子が 1 本にまとまったケーブル）。端子の帯の色は `connectorColor` で分けます（右は `Red`、左は `White`）。
- 人がウィンドウで開いて保存したケーブルは、以後、ウィンドウで保存した形から作り直されます。
- くわしい説明は、パッケージの `Manual/CableGenerator_Manual.md` の付録 D にあります。

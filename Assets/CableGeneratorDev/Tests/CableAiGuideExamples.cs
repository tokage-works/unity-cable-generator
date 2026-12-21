#if UNITY_EDITOR
// AI/SKILL.md の例を写したもの（CableAiGuideTests が作る。手で直さない）
using TokageWorks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

internal static class CableAiGuideExamples
{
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
    public static void RunInBatch()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Booth.unity");
        ConnectDevices();
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
    }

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
}
#endif

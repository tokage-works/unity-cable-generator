using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace TokageWorks
{
    /// <summary>
    /// 名前がデータになっているもの（プリセット、差し込み口のタグ）に付けた、英数字の id のテスト。
    /// 日本語の名前は保存したケーブルとシーンに入っているので、並びも名前も変えない
    /// </summary>
    public class CableIdTests
    {
        // id | 正式な名前 | 分類。1.1.0 のときの並びと名前（新しいプリセットは最後に足す）
        private static readonly string[] PRESETS =
        {
            "power-standard|電源ケーブル（標準）|電源",
            "power-heavy|電源ケーブル（太・硬い）|電源",
            "mic-xlr-phone|マイク・音響ケーブル (XLR)|音響",
            "thin-usb-a-c|細いケーブル (USB・RCA)|映像・PC",
            "rca|RCA ケーブル（両端に端子）|音響",
            "usb-a-b|USB ケーブル（Type-A → Type-B）|映像・PC",
            "xlr|XLR ケーブル（メス → オス）|音響",
            "phone|フォーンケーブル（両端 6.3mm）|音響",
            "power-2p-iec|機材の電源ケーブル（平行 2P → IEC C13）|電源",
            "extension-reel|延長コード・リール（接地 2P プラグ）|電源",
            "mains-c30|幹線（C 型 30A、太い）|電源",
            "multicore|太い多芯ケーブル|音響",
            "hdmi|HDMI ケーブル（両端に端子）|映像・PC",
            "usb-c|USB Type-C ケーブル（両端に端子）|映像・PC",
            "lan|LAN ケーブル（両端 RJ45）|映像・PC",
            "mini-plug|ミニプラグ ケーブル（両端 3.5mm）|音響",
            "speakon|スピーカーケーブル（両端 スピコン）|音響",
            "dmx|DMX ケーブル（5 ピン メス → オス）|その他",
            "bnc|BNC ケーブル（同軸、両端に端子）|映像・PC",
            "iec-extension|電源の延長ケーブル（IEC C14 → C13）|電源",
            "dc-adapter|AC アダプターのコード（DC プラグ）|電源",
            "vga|VGA ケーブル（両端 D-sub 15 ピン）|映像・PC",
            "dvi|DVI ケーブル（両端 DVI-D）|映像・PC",
            "printer|プリンターのケーブル（D-sub 25 → セントロニクス 36）|映像・PC",
            "headphone-curl|ヘッドホンのカールコード（ミニプラグ）|音響",
            "guitar-curl|ギターのカールシールド（フォーン）|音響",
            "dc-adapter-angled|AC アダプターのコード（DC プラグ L字）|電源",
            "av-rca|AV ケーブル（3 色の RCA）|映像・PC",
            "neat|置き方: きれいめ（ゆるい蛇行）|",
            "casual|置き方: 無造作|",
            "gathered|置き方: 余りを束ねて置いた|",
            "ac-adapter-wall|AC アダプター（本体をコンセントに挿す）|電源",
        };

        [Test]
        public void Presets_KeepOrderNameAndCategory()
        {
            Assert.GreaterOrEqual(CablePresets.ALL.Length, PRESETS.Length);
            for (int i = 0; i < PRESETS.Length; i++)
            {
                string[] cells = PRESETS[i].Split('|');
                CablePresets.Preset p = CablePresets.ALL[i];
                Assert.AreEqual(cells[0], p.id, "id が変わった: " + i);
                Assert.AreEqual(cells[1], p.name, "名前が変わった: " + i);
                Assert.AreEqual(cells[2], p.category ?? "", "分類が変わった: " + p.name);
                Assert.AreEqual(cells[2].Length == 0, p.isStyle, p.name);
            }
        }

        [Test]
        public void Presets_HaveUniqueAsciiIds_AndAreFoundByIdOrName()
        {
            var seen = new HashSet<string>();
            foreach (CablePresets.Preset p in CablePresets.ALL)
            {
                Assert.That(p.id, Does.Match("^[a-z0-9]+(-[a-z0-9]+)*$"), p.name);
                Assert.IsTrue(seen.Add(p.id), "id が重なっている: " + p.id);
                Assert.AreSame(p, CablePresets.FindById(p.id));
                Assert.AreSame(p, CablePresets.Find(p.id), "id でも呼べる");
                Assert.AreSame(p, CablePresets.Find(p.name), "これまでどおり、名前で呼べる");
                foreach (CablePresets.Preset other in CablePresets.ALL)
                {
                    Assert.IsFalse(other.name.StartsWith(p.id, System.StringComparison.Ordinal), "id が、ほかの名前の先頭と同じ: " + p.id);
                }
            }
            Assert.AreSame(CablePresets.Find("XLR ケーブル（メス → オス）"), CablePresets.Find("XLR"), "名前の先頭で呼ぶ動きは変わらない");
            Assert.IsNull(CablePresets.FindById("XLR"));
            Assert.IsNull(CablePresets.Find("no-such-preset"));
        }

        // プリセットの英語の名前（Editor/Text/en.tsv の訳）。上の PRESETS と同じ並び。
        // スクリプトの CableConnection.preset は英語の名前でも呼ぶので、訳を変えるとスクリプトが動かなくなる
        private static readonly string[] ENGLISH_NAMES =
        {
            "Power cable (standard)",
            "Power cable (thick, stiff)",
            "Mic and audio cable (XLR)",
            "Thin cable (USB, RCA)",
            "RCA cable (connectors on both ends)",
            "USB cable (Type-A → Type-B)",
            "XLR cable (female → male)",
            "Phone cable (6.3mm both ends)",
            "Equipment power cable (2-pin Type A → IEC C13)",
            "Extension cord or reel (grounded 3-pin plug)",
            "Mains feeder (C-type 30A, thick)",
            "Thick multicore cable",
            "HDMI cable (connectors on both ends)",
            "USB Type-C cable (connectors on both ends)",
            "LAN cable (RJ45 both ends)",
            "Mini plug cable (3.5mm both ends)",
            "Speaker cable (speakON both ends)",
            "DMX cable (5-pin female → male)",
            "BNC cable (coaxial, connectors on both ends)",
            "Power extension cable (IEC C14 → C13)",
            "AC adapter cord (DC plug)",
            "VGA cable (D-sub 15-pin both ends)",
            "DVI cable (DVI-D both ends)",
            "Printer cable (D-sub 25 → Centronics 36)",
            "Headphone coiled cord (mini plug)",
            "Guitar coiled cord (phone)",
            "AC adapter cord (right-angle DC plug)",
            "AV cable (3-color RCA)",
            "Lay style: Neat (gentle meander)",
            "Lay style: Casual",
            "Lay style: Excess bundled up",
            "AC adapter (body plugs into the outlet)",
        };

        [Test]
        public void Presets_AreFoundByTheirEnglishNames()
        {
            Assert.AreEqual(PRESETS.Length, ENGLISH_NAMES.Length);
            for (int i = 0; i < ENGLISH_NAMES.Length; i++)
            {
                CablePresets.Preset p = CablePresets.ALL[i];
                Assert.AreEqual(ENGLISH_NAMES[i], L.TranslationIn("en", p.name), "英語の名前が変わった（スクリプトで呼べなくなる）: " + p.id);
                Assert.AreSame(p, CablePresets.Find(ENGLISH_NAMES[i]), "英語の名前で呼べる: " + p.id);
                Assert.AreSame(p, CablePresets.Find(ENGLISH_NAMES[i].ToLowerInvariant()), "大文字と小文字は区別しない: " + p.id);
            }
            // 画面の言語が日本語でも、英語の名前で呼べる（テストは日本語で回っている）
            Assert.AreEqual(L.JAPANESE, L.Current);
            Assert.AreSame(CablePresets.FindById("power-standard"), CablePresets.Find("Power cable (s"), "英語の名前も先頭だけでよい");
            Assert.AreSame(CablePresets.FindById("dc-adapter"), CablePresets.Find("AC adapter cord (DC plug)"), "全体が同じ名前を、続きのある名前より先に選ぶ");
            Assert.AreSame(CablePresets.FindById("hdmi"), CablePresets.Find("hdmi cable"));
            Assert.AreSame(CablePresets.FindById("xlr"), CablePresets.Find("XLR"), "日本語の名前を先に探す動きは変わらない");
            Assert.IsNull(CablePresets.Find("Power cable (no such size)"));
        }

        [Test]
        public void PortTags_HaveUniqueAsciiIds_AndTheIdWorksInTheName()
        {
            var idOfTag = new Dictionary<string, string>();
            var seen = new HashSet<string>();
            foreach (CableConnectorType type in System.Enum.GetValues(typeof(CableConnectorType)))
            {
                string tag = CablePort.TagOf(type);
                string id = CablePort.TagIdOf(type);
                Assert.AreEqual(tag == null, id == null, type.ToString());
                if (tag == null) continue;
                Assert.That(id, Does.Match("^[a-z0-9]+(-[a-z0-9]+)*$"), tag);
                string known;
                if (idOfTag.TryGetValue(tag, out known)) Assert.AreEqual(known, id, tag);
                else
                {
                    idOfTag[tag] = id;
                    Assert.IsTrue(seen.Add(id), "id が重なっている: " + id);
                }

                // [ ] の中に id を書いても、日本語の名前を書いたときと同じ端子になる
                var byName = new GameObject("Port [" + tag + "]");
                var byId = new GameObject("Port [" + id + "]");
                try
                {
                    var a = new List<CableConnectorType>();
                    var b = new List<CableConnectorType>();
                    string labelA, labelB;
                    Assert.IsTrue(CablePort.TryExpected(byName.transform, a, out labelA), tag);
                    Assert.IsTrue(CablePort.TryExpected(byId.transform, b, out labelB), id);
                    CollectionAssert.AreEqual(a, b, id);
                    Assert.AreEqual(labelA, labelB);
                    CollectionAssert.Contains(a, type);
                }
                finally
                {
                    Object.DestroyImmediate(byName);
                    Object.DestroyImmediate(byId);
                }
            }
            Assert.AreEqual(23, idOfTag.Count);
        }

        [Test]
        public void PortTag_WrittenByTheTool_IsStillTheJapaneseName()
        {
            // 書く側は変えない（シーンのオブジェクトの名前と、ケーブルの記録に入っている）
            Assert.AreEqual("Port [フォーン]", CablePort.NameFor(CableConnectorType.Phone));
            Assert.AreEqual("Port [電源プラグ]", CablePort.NameFor(CableConnectorType.AcPlug2PE));
            Assert.AreEqual("Port", CablePort.NameFor(CableConnectorType.None));
        }
    }
}

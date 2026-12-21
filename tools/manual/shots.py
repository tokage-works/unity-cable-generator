"""マニュアルのウィンドウの写真を、UxProbe で撮った画面から切り出す。

使い方:
    python tools/manual/shots.py <撮った画像のフォルダ> [en]

撮った画像は、tools/ux-probe.ps1 が返す「Scene ビュー＋ウィンドウ」を 1 枚に並べた PNG（1872×921）。
下の RAW の名前でフォルダに置く（どの場面で撮るかは、各行の説明）。
切り出した画像は Packages/works.tokage.cable-generator/Manual/Images~ に入る。
en を付けると、英語版の画像として Images~/en に入る（英語の写真は、Unity の表示も英語にして撮る）。

- 撮るときは `ux-probe.ps1 admin nomark` で、赤い十字の無い画面にする。
- ウィンドウの写真は、縮めずに画面の画素のまま切り出す（幅 440）。
- オレンジの枠は、次に押す所を示す。色と太さは ORANGE と FRAME_W。
- 日本語と英語で行の高さとボタンの幅が違うので、切り出す位置と枠は言語ごとに持つ（LAYOUT）。
- RAW に無い画像（stack など）は飛ばし、今ある画像をそのまま使う。
"""
import os
import sys

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(
    HERE, "..", "..", "Packages", "works.tokage.cable-generator", "Manual", "Images~"))

ORANGE = (255, 140, 0)
FRAME_W = 3

# ケーブル生成ウィンドウの左端と幅（Scene ビューを広く出す場面＝課題 1〜11）
GEN_X, GEN_W = 1432, 440
# カスタマイズのウィンドウの左端と幅（課題 12〜）
CUS_X, CUS_W = 1440, 440

# 撮った画像の名前と、撮る場面（課題の番号は UxProbe の admin reset の番号）
RAW = {
    "q1_start": "課題 1。新しいケーブル、プリセットを RCA ケーブル（両端に端子）にした所",
    "q2_end": "同じ。床に始点を置いた所（終点がクリック待ち）",
    "q3_settle": "同じ。終点も置いた所",
    "q4_bake": "同じ。「重力でなじませる」を押したあと",
    "d1": "同じ。「詳細」にした所",
    "d2": "同じ。下まで回した所",
    "h1": "同じ。「保存」を押して最初の画面に戻った所",
    "w1": "課題 8。機材の電源ケーブルで、タップとミキサーの電源入口をつないだ所",
    "e1": "課題 10。Cable の「編集」を押した所",
    "p3": "課題 2。床に両端を置き、棒を 2 か所クリックして巻きを足した所",
    "p4": "同じ。「詳細」にして巻きの行まで回した所",
    "f2": "課題 11。両端を置き、「テープで留める」で床を 2 か所クリックした所",
    "c3_hover": "課題 12。「Scene でクリックして作る」を押し、寄って、スピーカーの面にマウスを乗せた所",
    "c4_sel": "同じ。クリックして作り、作るモードを終えた所",
    "n0": "課題 14。「登録した端子」のタブ",
    "s_settled": "（英語だけ）課題 8 の w1 のあと「重力でなじませる」を押した所",
    "s_handles": "（英語だけ）課題 1 で両端を置き、詳細で終点の「向きを指定」を入れ、終点を選んで寄った所",
    "stack": "ケーブルが別のケーブルの上に乗っている Scene の写真（1920×1080）",
}

# 切り出す範囲（ウィンドウの中の y0, y1）と、枠（切り出した画像の中の x0, y0, x1, y1）
LAYOUT = {
    "ja": {
        "quick_type": ((50, 122), (133, 18, 438, 39)),
        "quick_start": ((222, 312), (261, 24, 435, 46)),
        "quick_end": ((190, 346), (261, 93, 435, 115)),
        "quick_settle": ((476, 548), (2, 20, 304, 49)),
        "quick_bake": ((476, 628), (2, 116, 438, 147)),
        "home": ((0, 120), (778, 921)),
        "edit": (0, 600),
        "wrap": (334, 404),
        "wrap_detail": (536, 706),
        "fasten": (286, 450),
        "custom_ports": (0, 606),
        "custom_connectors": (0, 822),
    },
    "en": {
        "quick_type": ((50, 122), (133, 18, 438, 39)),
        "quick_start": ((222, 312), (239, 24, 435, 46)),
        "quick_end": ((190, 346), (239, 93, 435, 115)),
        "quick_settle": ((476, 548), (2, 20, 300, 49)),
        "quick_bake": ((476, 628), (2, 116, 438, 147)),
        "home": ((0, 120), (758, 921)),
        "edit": (0, 604),
        "wrap": (328, 392),
        "wrap_detail": (528, 694),
        "fasten": (286, 461),
        "custom_ports": (0, 640),
        "custom_connectors": (0, 846),
    },
}


def path_of(raw_dir, name):
    return os.path.join(raw_dir, name + ".png")


def load(raw_dir, name):
    path = path_of(raw_dir, name)
    if not os.path.exists(path):
        sys.exit("画像がありません: %s.png（%s）" % (name, RAW[name]))
    return Image.open(path).convert("RGB")


def window(im, y0, y1, x0=GEN_X, w=GEN_W):
    return im.crop((x0, y0, x0 + w, y1))


def frame(im, box):
    """box（切り出した画像の座標）の外側に、オレンジの枠を描く。"""
    d = ImageDraw.Draw(im)
    x0, y0, x1, y1 = box
    d.rectangle((x0, y0, x1, y1), outline=ORANGE, width=FRAME_W)
    return im


def save(im, name, quality=90):
    path = os.path.join(OUT, name)
    if name.endswith(".jpg"):
        im.save(path, quality=quality, optimize=True)
    else:
        im.save(path, optimize=True)
    print("%-24s %d×%d" % (name, im.width, im.height))


def main():
    global OUT
    if len(sys.argv) not in (2, 3) or (len(sys.argv) == 3 and sys.argv[2] != "en"):
        sys.exit(__doc__)
    raw = sys.argv[1]
    lang = "ja"
    if len(sys.argv) == 3:
        lang = "en"
        OUT = os.path.join(OUT, "en")
        os.makedirs(OUT, exist_ok=True)
    lay = LAYOUT[lang]

    # 1 章「最初の 1 本」。枠は、その手順で押す所
    for raw_name, out in (("q1_start", "quick_type"), ("q1_start", "quick_start"), ("q2_end", "quick_end"),
                          ("q3_settle", "quick_settle"), ("q4_bake", "quick_bake")):
        (y0, y1), box = lay[out]
        save(frame(window(load(raw, raw_name), y0, y1), box), out + ".png")

    # 2 章「ウィンドウの見方」。figures.html の fragment:window が、この画像に注釈を重ねる
    save(window(load(raw, "w1"), 0, 921), "win_simple.png")

    # 2 章「最初の画面と編集中の画面」
    h = load(raw, "h1")
    (t0, t1), (b0, b1) = lay["home"]
    top, bottom = window(h, t0, t1), window(h, b0, b1)
    home = Image.new("RGB", (GEN_W, top.height + bottom.height))
    home.paste(top, (0, 0))
    home.paste(bottom, (0, top.height))  # 一覧の下の空きを詰める（低いウィンドウと同じ見え方）
    save(home, "win_home.png")
    save(window(load(raw, "e1"), *lay["edit"]), "win_edit.png")

    # 2 章「かんたんと詳細」
    save(window(load(raw, "d1"), 0, 921), "win_detail_1.png")
    save(window(load(raw, "d2"), 0, 921), "win_detail_2.png")

    # 3 章「棒に巻きつける」「床や壁に這わせる」
    save(window(load(raw, "p3"), *lay["wrap"]), "win_wrap.png")
    save(window(load(raw, "p4"), *lay["wrap_detail"]), "win_wrap_detail.png")
    save(window(load(raw, "f2"), *lay["fasten"]), "win_fasten.png")

    # 3 章「Scene ビューのハンドル」、9 章「なじませる前とあと」。日本語は前の版の写真をそのまま使う
    if lang == "en":
        save(window(load(raw, "w1"), 190, 670, 300, 720), "scene_overview.jpg")
        save(window(load(raw, "s_settled"), 190, 670, 300, 720), "scene_settled.jpg")
        save(window(load(raw, "s_handles"), 246, 846, 430, 900), "scene_handles.jpg")

    # 4 章「ほかのケーブルの上に乗る」
    if os.path.exists(path_of(raw, "stack")):
        save(load(raw, "stack").resize((960, 540), Image.LANCZOS), "stack_example.jpg", 88)

    # 9 章「カスタマイズのウィンドウ」
    sel = load(raw, "c4_sel")
    save(window(sel, *lay["custom_ports"], CUS_X, CUS_W), "custom_ports.png")
    save(load(raw, "c3_hover").crop((40, 44, 760, 560)), "custom_placing.jpg")
    save(sel.crop((330, 190, 830, 560)), "custom_port_scene.jpg")
    save(window(load(raw, "n0"), *lay["custom_connectors"], CUS_X, CUS_W), "custom_connectors.png")


if __name__ == "__main__":
    main()

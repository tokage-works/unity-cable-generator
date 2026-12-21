#if UNITY_EDITOR

namespace TokageWorks
{
    /// <summary>
    /// 保存済みのケーブル 1 本の、端子やプリセットの替え方（CableAutoRouter.ChangeReport に渡す）。
    /// 書いた項目だけを替え、書かない項目（null・空・0）は今のまま。読み方は CableConnection と同じ。
    /// 順番は、ウィンドウでプリセットを選び直すのと同じ：プリセットを当てる → 個別の項目で上書きする
    /// </summary>
    public class CableChange
    {
        // プリセット（英数字の名前・日本語の名前の先頭・英語の名前）。当てると、端子・太さ・硬さなどがプリセットの値になる
        public string preset;
        // 端子（CableConnectorType の名前。例 "UsbC"）
        public string startConnector;
        public string endConnector;
        // 登録した端子（CableConnectorDefinition）の、アセットの GUID かパス。入れると、その端は「登録した端子」になる
        public string startCustomConnector;
        public string endCustomConnector;
        // 端子の帯の色（CableConnectorColor の名前）
        public string connectorColor;
        // ケーブルの色（CableColor の名前）
        public string color;
        // 直径 (m)。0 以下なら今のまま
        public float diameter;
        // 端子を 180 度逆に挿すか（AC アダプターの本体だけ）。null なら今のまま
        public bool? startPlugReversed;
        public bool? endPlugReversed;

        /// <summary>何も書いていない</summary>
        public bool IsEmpty =>
            string.IsNullOrEmpty(preset) && string.IsNullOrEmpty(startConnector) && string.IsNullOrEmpty(endConnector)
            && string.IsNullOrEmpty(startCustomConnector) && string.IsNullOrEmpty(endCustomConnector)
            && string.IsNullOrEmpty(connectorColor) && string.IsNullOrEmpty(color) && diameter <= 0f
            && !startPlugReversed.HasValue && !endPlugReversed.HasValue;
    }
}
#endif

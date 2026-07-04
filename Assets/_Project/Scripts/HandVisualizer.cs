using UnityEngine;
using NNCam2;
using BodyPix;

public class HandVisualizer : MonoBehaviour
{
    [Header("Settings")]
    public BodyPixInput bodyPixInput; // BodyPixのデータをここでもらう
    public GameObject handPrefab;     // 手として表示するプレハブ（光る球体など）

    [Header("Adjustment")]
    [Range(0, 10)] public float smoothSpeed = 15f; // 動きの滑らかさ
    public float depth = 2.0f; // 手を表示する奥行き(Z)

    // 内部変数
    private Keypoint[] _keypoints;
    private GameObject _leftHandObj;
    private GameObject _rightHandObj;

    void Start()
    {
        // データの受け皿確保
        _keypoints = new Keypoint[Body.KeypointCount];

        // 左右の手のオブジェクトを生成
        if (handPrefab != null)
        {
            _leftHandObj = Instantiate(handPrefab, transform);
            _rightHandObj = Instantiate(handPrefab, transform);

            // 最初は非表示にしておく
            _leftHandObj.SetActive(false);
            _rightHandObj.SetActive(false);

            // わかりやすいように名前を変えておく
            _leftHandObj.name = "LeftHandVisual";
            _rightHandObj.name = "RightHandVisual";
        }
    }

    void Update()
    {
        if (bodyPixInput == null || bodyPixInput.KeypointBuffer == null) return;

        // BodyPixから最新データを取得（StarGeneratorとは独立して動きます）
        bodyPixInput.KeypointBuffer.GetData(_keypoints);

        // 左手と右手の位置を更新
        UpdateHand(_leftHandObj, _keypoints[(int)Body.KeypointID.LeftWrist]);
        UpdateHand(_rightHandObj, _keypoints[(int)Body.KeypointID.RightWrist]);
    }

    void UpdateHand(GameObject handObj, Keypoint keypoint)
    {
        if (handObj == null) return;

        // 信頼度が低い（画面外や隠れている）時は非表示にする
        if (keypoint.Score < 0.5f)
        {
            if (handObj.activeSelf) handObj.SetActive(false);
            return;
        }

        // 表示オン
        if (!handObj.activeSelf) handObj.SetActive(true);

        // 座標変換 (2D -> 3D)
        Vector3 worldPos = Camera.main.ViewportToWorldPoint(
            new Vector3(keypoint.Position.x, keypoint.Position.y, depth)
        );

        // 位置を適用（Lerpで少し滑らかに追従させる）
        handObj.transform.position = Vector3.Lerp(handObj.transform.position, worldPos, Time.deltaTime * smoothSpeed);
    }
}
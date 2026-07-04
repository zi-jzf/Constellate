using UnityEngine;
using NNCam2;
using BodyPix;
using UnityEngine.VFX;

public class StarGenerator : MonoBehaviour
{
    [Header("Settings")]
    public BodyPixInput bodyPixInput;
    public GameObject starPrefab;

    [Header("Charge Logic")]
    [Range(0, 1)] public float spawnThreshold = 0.2f;
    public float requiredChargeTime = 2.0f;

    [Header("Audio")]
    public AudioSource audioSource; // 生成音用 (SE)
    public AudioClip spawnSound;    // 生成音のファイル
    [Range(0, 1)] public float soundVolume = 0.8f;

    public Oscillator oscillator; // ★追加: チャージ音生成スクリプトへの参照

    [Header("References")]
    public ConstellationManager constellationManager;

    [Header("Spawn Effect")]
    public VisualEffect spawnEffect;

    [Header("Visual Debug")]
    public bool showDebugLog = true;

    // 内部変数
    private Keypoint[] _keypoints;
    private float _currentCharge = 0f;
    private bool _isCharged = false;

    void Start()
    {
        _keypoints = new Keypoint[Body.KeypointCount];
    }

    void Update()
    {
        if (bodyPixInput == null || bodyPixInput.KeypointBuffer == null) return;

        // データを取得
        bodyPixInput.KeypointBuffer.GetData(_keypoints);

        var leftWrist = _keypoints[(int)Body.KeypointID.LeftWrist];
        var rightWrist = _keypoints[(int)Body.KeypointID.RightWrist];

        // 手が検出されているかチェック
        if (leftWrist.Score > 0.5f && rightWrist.Score > 0.5f)
        {
            // ここで distance を計算・定義
            float distance = Vector2.Distance(leftWrist.Position, rightWrist.Position);
            if (showDebugLog) Debug.Log($"Hand Distance: {distance}");


            // 判定ロジック
            if (distance < spawnThreshold)
            {
                
                // チャージ進行
                _currentCharge += Time.deltaTime;

                //「まだ星が生まれていない時」だけ音を鳴らす
                if (!_isCharged)
                {
                    float progress = Mathf.Clamp01(_currentCharge / requiredChargeTime);
                    if (oscillator != null)
                    {
                        oscillator.SetStatus(progress, 1.0f + progress * 2.0f);
                    }
                }
                else
                {
                    // 星が生まれた後は、手が近くても音を止める
                    if (oscillator != null) oscillator.SetStatus(0f, 1.0f);
                }

                // 星の生成
                if (_currentCharge >= requiredChargeTime && !_isCharged)
                {
                    SpawnStar(leftWrist.Position, rightWrist.Position);
                    _isCharged = true;
                }
            }
            else
            {
                // ■ 手が離れた ■
                ResetCharge();
            }
        }
        else
        {
            // ■ 手が見失われた ■
            ResetCharge();

        }
    }

    // チャージリセット処理（共通化）
    void ResetCharge()
    {
        _currentCharge = 0f;
        _isCharged = false;

        // 音を止める
        if (oscillator != null)
        {
            oscillator.SetStatus(0f, 1.0f);
        }
    }

    void SpawnStar(Vector2 leftPos, Vector2 rightPos)
    {
        if (starPrefab == null) return;

        Vector2 center2D = (leftPos + rightPos) / 2f;

        // 座標変換 (Z=2.0f の位置に出す)
        Vector3 spawnPos = Camera.main.ViewportToWorldPoint(new Vector3(center2D.x, center2D.y, 2.0f));

        // 生成
        GameObject newStar = Instantiate(starPrefab, spawnPos, Quaternion.identity);

        // 星座マネージャーに登録
        if (constellationManager != null)
        {
            constellationManager.AddStar(newStar);
        }

        // 生成音 (SE) を鳴らす
        if (audioSource != null && spawnSound != null)
        {
            audioSource.PlayOneShot(spawnSound, soundVolume);
        }

        if (spawnEffect != null)
        {
            spawnEffect.transform.position = spawnPos;
            spawnEffect.Reinit();
            spawnEffect.Play();
        }

        Debug.Log("<color=yellow>★ STAR CREATED! ★</color>");
    }
}